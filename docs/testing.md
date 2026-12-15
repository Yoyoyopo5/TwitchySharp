## Testing

TwitchySharp uses [xUnit.net v3](https://xunit.net/). Tests are split into three layers under `tests/`, each with a different cost and a different promise.

| Layer | Location | Talks to | Runs without secrets |
| --- | --- | --- | --- |
| Unit | `tests/Unit` | nothing | yes |
| Integration | `tests/Integration` | an in-process test server standing in for Twitch (or for your app) | yes |
| E2E | `tests/E2E` | the real Twitch API | no |

### Unit Tests

Unit tests mirror the source layout (e.g. `src/Api/TwitchySharp.Api.Helix` is covered by `tests/Unit/Api/TwitchySharp.Api.Helix.Tests.Unit`). Test classes are named `Test_<TypeOrFeature>` and test methods use descriptive underscore-separated names (e.g. `SingleGameIdQuery_QueryString_ContainsId`). Unit test projects can see the internals of the project they test.

Typical Helix request tests build a request, then assert on `RequestUri`, `ContentObject`, or the deserialization of a JSON response body written inline in the test. Examples: `Test_GetGamesRequest`, `Test_UpdateUserExtensionsRequest`.

`TwitchySharp.Tests.Unit.Toolkit` contains shared helpers, such as `JsonConverterTest` for round-tripping a `JsonConverter` against a dataset of valid and invalid JSON.

### Integration Tests

Integration tests exercise real pipelines against an in-process server, so they cover behavior that unit tests cannot (HTTP semantics, headers, websocket framing) without needing Twitch.

- `TwitchySharp.Api.Tests.Integration` runs a `KestrelTwitchApiTestServer` and points a `TwitchClient` at it. This covers the default `HttpClient` behavior, `UseAppAccessTokens`, `UseUserAccessTokens`, `UseExtensionJwts` and pagination.
- `TwitchySharp.EventSub.Webhooks.Tests.Integration` simulates Twitch webhook requests against the ASP.NET Core handler (hash validation, idempotency, the handler itself).
- `TwitchySharp.EventSub.Websocket.Tests.Integration` runs a websocket server that plays Twitch's role (reconnects, idempotency, message handling).

The integration projects reference `Microsoft.AspNetCore.TestHost` 11.x and target `net11.0`, so they need the .NET 11 SDK.

### E2E Tests

E2E tests send real requests to Twitch using your own developer application, users, and (for extension endpoints) test extension. They are the only layer that proves the library matches what Twitch actually does, which is why they exist, and they are also the slowest and least deterministic layer.

There are two projects: `TwitchySharp.Api.Tests.E2E` and `TwitchySharp.EventSub.Tests.E2E` (the latter connects a real websocket to Twitch). Both build on `TwitchySharp.Tests.E2E.Toolkit`.

#### Configuration

The toolkit's `TwitchTestApplication` reads configuration from `appsettings.json` (checked in, empty), **user secrets** (each E2E project has a `UserSecretsId`), and environment variables. Never commit credentials. Use `dotnet user-secrets` from the project directory, or environment variables with `__` as the section separator (e.g. `Clients__0__ClientId`).

Four configuration sections are required (`GetRequiredSection`): `Clients`, `Extensions`, `Users` and `Organizations`. Each is a list. The keys per entry are:

| Section | Keys |
| --- | --- |
| `Clients` | `ClientId`, `ClientSecret`, `Tests` |
| `Users` | `UserId`, `Tests`, and `Token`: `ClientId`, `AccessToken`, `RefreshToken`, `Scopes`, `ExpiresAt` |
| `Extensions` | `ExtensionId`, `ExtensionOwnerUserId`, `ApiSecret`, `Secret`, `Version`, `BitsProduct` (`Sku`), `Tests` |
| `Organizations` | `ClientId`, `ClientSecret`, `OrganizationId`, `Tests` |

`Tests` is a list of test names (e.g. `get-channel-information`). A test declares its name and asks the fixture for an identity that lists it (`GetAuthorizingConfigForTestOrSkip<T>`). If no identity in the configuration lists the test, the test is **skipped**, not failed. This is how you run only the endpoints your account can exercise.

To get a user access token to put in `Users`, use [`utils/AcquireUserAccessToken`](../utils/AcquireUserAccessToken/README.md). Treat the token details it outputs as a secret.

#### Running

```bash
dotnet run --project tests/E2E/TwitchySharp.Api.Tests.E2E
```

#### The ResponseRecorder

The Api E2E fixture registers a `ResponseRecorder` `DelegatingHandler` on the `HttpClient`. For every request it attaches the request (method, URL, headers, body) and the response (status, headers, body) to the xUnit test output as `http-<method>-<path>-<id>`. The `Authorization` request header is replaced with `REDACTED`. When a test fails on an unexpected response, check the attachments first. Request and response *bodies* are recorded as-is, so review them before sharing a test report.

The toolkit also attaches any `Error` returned by the client, through `ErrorLoggingMiddleware`.

#### Known Caveats

Some E2E tests are expected to fail or skip depending on the state of the Twitch account used (tracked in [#81](https://github.com/Yoyoyopo5/TwitchySharp/issues/81)):

- Endpoints that only work while the broadcaster is live.
- Endpoints that need an organization-owned client (Drops entitlements) or a released extension version.
- Responses that currently succeed but return empty arrays, so deserialization of populated data has not been exercised.

A red E2E test therefore does not always indicate a library bug. Compare the recorded response with the Twitch reference before changing code.

### Running Tests

See [Contributing](contributing.md#building-and-running-tests) for the commands.
