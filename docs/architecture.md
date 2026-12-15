## Architecture

This is a map of how the packages fit together and how a request or notification moves through them. It does not repeat the how-to guides; follow the links at the end of each section for those.

### Packages and Dependency Direction

```mermaid
graph TD
    Core[TwitchySharp.Core]
    Api[TwitchySharp.Api]
    Auth[TwitchySharp.Api.Authentication]
    Helix[TwitchySharp.Api.Helix]
    ES[TwitchySharp.EventSub]
    WS[TwitchySharp.EventSub.Websocket]
    WH[TwitchySharp.EventSub.Webhooks]
    AspNet[TwitchySharp.EventSub.Webhooks.AspNetCore]

    Api --> Core
    Auth --> Api
    Helix --> Api
    ES --> Core
    WS --> ES
    WH --> ES
    AspNet --> WH
```

An arrow means "references". The two halves of the library, the Api side and the EventSub side, only share `TwitchySharp.Core`.

- **TwitchySharp.Core** holds what both halves need: the `Result` monad and `Error` types (`TwitchySharp.Infrastructure.Functional`), `HttpQueryParameters`, JSON configuration (`JsonConfig`), and the source-generated primitive wrappers such as `UserId` and `ClientId`.
- **TwitchySharp.Api** is `ITwitchClient`, `TwitchClient`, `TwitchRequest<T>`, `TwitchResponse<T>`, the request dependency resolution types, and the identity types (`TwitchIdentity`, `IAuthenticatedTwitchRequest<T>`). It contains no endpoints.
- **TwitchySharp.Api.Authentication** adds the `oauth2` endpoints and the `UseAppAccessTokens`, `UseUserAccessTokens` and `UseExtensionJwts` client extensions.
- **TwitchySharp.Api.Helix** adds the Helix endpoints, grouped by folder under `Endpoints/` to follow the Twitch reference, plus pagination helpers. The EventSub *subscription* requests (`CreateEventSubSubscriptionRequest` and friends) live here, since they are Helix endpoints.
- **TwitchySharp.EventSub** holds the notification types and the polymorphic `DeserializeNotification`. It has no dependency on the Api packages.
- **TwitchySharp.EventSub.Websocket** and **TwitchySharp.EventSub.Webhooks** are the two transport pipelines. **TwitchySharp.EventSub.Webhooks.AspNetCore** wires the webhook pipeline into ASP.NET Core.

All source projects multi-target `net8.0;net10.0;net11.0`.

### Sending a Request

```mermaid
sequenceDiagram
    participant C as Caller
    participant M as Middleware (in configured order)
    participant S as Request dependency scope
    participant H as HttpClient
    C->>M: ITwitchClient.SendAsync(request)
    M->>S: send(scope, ct)
    S->>S: resolve HttpRequestMessage (content, identity, auth headers)
    S->>H: SendAsync(HttpRequestMessage)
    H-->>S: HttpResponseMessage
    S->>S: request.CreateResponse(response, ct)
    S-->>C: TwitchResponse (Content or Error)
```

1. A request is an immutable record deriving from `TwitchRequest<T>` (usually through `TwitchHelixRequest<T>` or `TwitchAuthenticationRequest<T>`). It only *describes* the HTTP call: `Method`, `RequestUri`, optional content, and how to turn the `HttpResponseMessage` into `TwitchResponse<T>` via `CreateResponse`. See [Adding New Request Types](adding-new-request-types.md).
2. `TwitchClient.SendAsync` creates a `MemoizingRequestDependencyScope` for the request and runs it through `ConfiguredMiddleware`, then through the innermost send, which resolves an `HttpResponseMessage` from the scope. See [Configuring the TwitchClient](configuring-twitch-client.md).
3. The scope resolves everything else lazily from the client's `Resolvers`. The defaults (set up in `TwitchClient.Resolvers`) build the `HttpContent` from `Content` or `ContentObject`, build the `HttpRequestMessage`, and, for requests implementing `IAuthenticatedTwitchRequest`, resolve the `TwitchIdentity`, `BearerTokenType` and `BearerToken` and set the `Client-Id` and `Authorization` headers.
4. The `HttpClient` sends the message. A failure to produce a response becomes an `Error`; otherwise the request's own `CreateResponse` maps the HTTP response to `TwitchResponse<T>`.
5. `TwitchResponse<T>` carries either `Content` or an `Error`. `TwitchClient` does not throw for failed requests. The `Result` struct is the same idea at the infrastructure level: a fail-fast value where the first `Error` propagates through `Map` and `Bind`.

### Authentication Token Resolution

Which token a request needs is declared by the request through its `AuthenticationContext` (see [Authenticating Requests](authenticating-requests.md)). Finding the actual token is a client configuration concern, which is why the Api package has no token logic.

The Api.Authentication extensions each register a resolver for one `BearerTokenType`. For example, `UseUserAccessTokens` reads the cached `AccessTokenDetails.User` for the request's `TwitchIdentity.User`, refreshes it with `AccessTokenRefreshRequest` if it has expired, writes it back to the `IRequestDependencyCache`, and serializes concurrent resolution per identity. Refresh is *proactive* (based on the expiry time); there is currently no handling that reacts to a `401` response.

### EventSub Transports

Notifications arrive over one of two transports. Both are pipelines of delegates that are configured with extension methods, in the same style as `TwitchClient` middleware.

| | Websocket | Webhooks |
| --- | --- | --- |
| Pipeline type | `ProcessWebsocketMessage` | `ProcessWebhookRequest` |
| Default entry point | `ProcessWebsocketMessage.ByJsonDeserialization()` | `ProcessWebhookRequest.ByJsonDeserialization()` |
| Input | `WebsocketMessageStream` | `EventSubWebhookRequest` (header and body) |
| Handler extensions | `MapWelcome`, `MapNotification<T>`, `MapReconnect`, `MapKeepalive`, `MapSubscriptionRevoked`, `MapError` | `MapNotification<T>`, `MapCallbackVerification`, `MapSubscriptionRevoked`, `MapError` |
| Dedupe | `WithIdempotentMessages` | `WithIdempotentRequests` |
| Transport specifics | `EventSubWebsocketClient.Create` wraps any websocket client; `WithReconnects` hands over connections | `WithHashValidation` verifies the signature; AspNetCore wraps header reading and challenge responses |

Both end in `DeserializeNotification` (in `TwitchySharp.EventSub.Serialization`), which parses the payload, reads its `EventSubSubscriptionType`, and looks up the matching deserializer. New notification types are registered there. See [Adding new EventSub Notifications](adding-new-eventsub-notifications.md).

The pipelines never talk to Twitch themselves. Creating the subscriptions that make notifications arrive is done through the Helix requests with a `TwitchClient`, which is the only link between the Api and EventSub sides.

### Tests

Tests mirror the source layout. How they are split and run is described in [Testing](testing.md).
