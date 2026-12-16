using System.Runtime.CompilerServices;
using TwitchySharp.EventSub.Websocket.Functional;
using TwitchySharp.Infrastructure.Functional;

namespace TwitchySharp.EventSub.Websocket.Clients;

public static class StartEventSubWebsocketClientExtensions
{
    /// <summary>
    /// Wraps an EventSub Websocket client to support seamless automatic reconnect message handling.
    /// </summary>
    /// <remarks>
    /// This may call <paramref name="startClient"/> and its resulting stop function multiple times
    /// over its lifecycle and expects an implementation that supports being called multiple times,
    /// each starting its own connection. Up to two clients may be active at one time to allow for
    /// seamless reconnect transitions.
    /// </remarks>
    /// <param name="startClient">
    /// The base client to use.
    /// </param>
    /// <returns>A <see cref="StartEventSubWebsocketClient"/> that automatically handles reconnect messages.</returns>
    public static StartEventSubWebsocketClient WithReconnects(
        this StartEventSubWebsocketClient startClient,
        Action<Exception>? onReconnectError = null
        )
    {
        return async (pipeline, url, ct) =>
        {
            SemaphoreSlim semaphore = new(1, 1);

            StopWebsocketClient? current = null;
            StopWebsocketClient? pending = null;

            // disposed during stop
            CancellationTokenSource wrapperCts = new();
            // Captured once: reading wrapperCts.Token after stop disposed it throws ObjectDisposedException,
            // and messages from a client can still be delivered after the wrapper has been stopped.
            CancellationToken wrapperToken = wrapperCts.Token;
            // register on the start cancellation token so if we cancel during startup (before we get the stop function),
            // the wrapper cts is still disposed (but it is not disposed if we successfully start).
            await using CancellationTokenRegistration disposeWrapperCts = ct.Register(() => wrapperCts.Dispose());

            async Task stop(CancellationToken ct)
            {
                // Cancels any ongoing handoff operation.
                await wrapperCts.CancelAsync();

                await semaphore.Concurrently(async () =>
                {
                    await (current?.Invoke(ct) ?? Task.CompletedTask);
                    await (pending?.Invoke(ct) ?? Task.CompletedTask);
                })(ct);

                wrapperCts.Dispose();
            }

            Task setPending(StopWebsocketClient reconnectClient, CancellationToken ct)
                => semaphore.Concurrently(async () =>
                {
                    if (pending is not null)
                        await pending(ct);
                    pending = reconnectClient;
                })(ct);

            async Task<StopWebsocketClient> startNewClient(EventSubWebsocketUrl url, CancellationToken ct)
            {
                // The welcome message can be delivered before the start function returns, so the
                // pipeline waits on this task (completed once the client is registered as pending)
                // instead of reading a possibly unset variable.
                StrongBox<bool> welcomed = new(false);
                TaskCompletionSource<StopWebsocketClient> registered = new(TaskCreationOptions.RunContinuationsAsynchronously);
                try
                {
                    StopWebsocketClient stopClient = await startClient(createReconnectPipelineFor(registered.Task, welcomed), url, ct);
                    await setPending(stopClient, ct);
                    registered.SetResult(stopClient);
                    // A welcome that arrived during start could not promote the client yet. Do it before returning,
                    // so a reconnect message right after start cannot see this client as a replaceable pending one.
                    if (Volatile.Read(ref welcomed.Value))
                        await promoteToCurrent(registered.Task, ct);
                    return stopClient;
                }
                catch (Exception ex)
                {
                    registered.TrySetException(ex);
                    throw;
                }
            }

            async Task startAndSetPending(EventSubWebsocketUrl url, CancellationToken ct)
                => await startNewClient(url, ct);

            async Task promoteToCurrent(Task<StopWebsocketClient> registeredClient, CancellationToken ct)
            {
                // Wait outside the semaphore: registering the client takes it too.
                StopWebsocketClient client = await registeredClient.WaitAsync(ct);
                await semaphore.Concurrently(async () =>
                {
                    if (!ReferenceEquals(pending, client))
                    {
                        // This client might be current, so:
                        if (!ReferenceEquals(current, client))
                        {
                            // Cleanup orphaned instance.
                            await client(ct);
                        }
                        return;
                    }
                    if (current is not null)
                    {
                        // Safe to stop the current instance.
                        await current(ct);
                    }
                    // Promote
                    current = pending;
                    pending = null;
                })(ct);
            }

            ProcessWebsocketMessage createReconnectPipelineFor(Task<StopWebsocketClient> registeredClient, StrongBox<bool> welcomed)
            {
                return pipeline
                    .MapReconnect((reconnectSession, ct) =>
                    {
                        _ = Task.Run(WithTry(
                                () => startAndSetPending(reconnectSession.ReconnectUrl, wrapperToken),
                                onReconnectError.IgnoreCancellationExceptions()
                                ), wrapperToken);
                        return ValueTask.CompletedTask;
                    })
                    .MapWelcome((session, ct) =>
                    {
                        Volatile.Write(ref welcomed.Value, true);
                        // Every connection's welcome promotes it. This includes the first one, which
                        // may arrive before the start function has returned.
                        // Not started on the thread pool: when the client is already registered and the semaphore is free,
                        // the promotion state change completes synchronously before the next message is processed, so it
                        // cannot be overtaken by a reconnect started from a later message. Only the (slow) stop of the
                        // previous client continues asynchronously.
                        _ = WithTry(
                            () => promoteToCurrent(registeredClient, wrapperToken),
                            onReconnectError.IgnoreCancellationExceptions()
                            )();
                        return ValueTask.CompletedTask;
                    });
            }

            await startAndSetPending(url, ct);
            return stop;
        };
    }

    // Helper extensions
    private static Func<Task> WithTry(this Func<Task> func, Action<Exception>? @catch)
    => async () =>
    {
        try
        {
            await func();
        }
        catch (Exception ex)
        {
            if (@catch is null)
                throw;
            @catch(ex);
        }
    };

    private static Action<Exception>? IgnoreCancellationExceptions(this Action<Exception>? @catch)
        => @catch is not null ? ex =>
        {
            switch (ex)
            {
                case OperationCanceledException or TaskCanceledException:
                    break;
                default:
                    @catch(ex);
                    break;
            }
        }
    : null;

    private static Func<CancellationToken, Task> Concurrently(this SemaphoreSlim semaphore, Func<Task> func)
        => async ct =>
        {
            await semaphore.WaitAsync(ct);
            try
            {
                await func();
            }
            finally
            {
                semaphore.Release();
            }
        };
}
