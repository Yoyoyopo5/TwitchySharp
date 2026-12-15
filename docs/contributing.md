## Contributing

The short version is in the [README](../README.md#contributing). This page covers the practical details: building, running tests, the conventions the code follows, and a checklist for the most common contribution, bringing the library up to date with a Twitch API change.

Before you start, read the [design priorities](design-priorities.md) and [architecture](architecture.md), and create an issue for the work so it can be discussed before a PR is opened.

### Building and Running Tests

The solution file is `TwitchySharp.slnx`. The source projects target `net8.0;net10.0;net11.0` and the integration test projects target `net11.0`, so the **.NET 11 SDK** is needed to build everything:

```bash
dotnet build TwitchySharp.slnx
```

The unit tests need no configuration and no network access. They are xUnit.net v3 projects, which run on Microsoft.Testing.Platform, so they can be run as executables:

```bash
dotnet run --project tests/Unit/Api/TwitchySharp.Api.Helix.Tests.Unit
```

Everything after `--` goes to the xUnit runner, for example `dotnet run --project <project> -- -class "*Test_GetGamesRequest*"` to run one class (`-help` lists the options).

`dotnet test --project <project>` also works if your `global.json` sets the test runner to Microsoft.Testing.Platform (`{ "test": { "runner": "Microsoft.Testing.Platform" } }`). Without that opt-in, `dotnet test` on .NET 10 SDK and later refuses to run these projects.

Integration tests run the same way (`tests/Integration/...`). E2E tests need Twitch credentials and are not part of a normal check; see [Testing](testing.md).

The source projects set `GenerateDocumentationFile`, so a missing XML doc on a public member shows up as a build warning.

### Conventions

- `.editorconfig` is authoritative. Notably: file-scoped namespaces and pattern matching are warnings, and `EnforceCodeStyleInBuild` is on, so style violations appear in the build output. Do not add new warnings.
- Public members have XML documentation. Request types link to the matching Twitch reference page with `<see href="...">` and state the required scope in `<remarks>`.
- Immutable `record` types, wrapper types instead of raw primitives (`UserId`, not `string`), and `required` properties for anything the endpoint requires. See [design priorities](design-priorities.md).
- Concrete request records are meant to be `sealed` (tracked in [#85](https://github.com/Yoyoyopo5/TwitchySharp/issues/85)); leave the base types (`TwitchRequest`, `TwitchHelixRequest`, `TwitchAuthenticationRequest`) open.
- Avoid trimmer-unsafe reflection.
- Reuse existing infrastructure before adding new infrastructure.

### Commits and Pull Requests

- Create an issue first, then open a PR that references it with `Refs #N`.
- Keep a PR to one issue or one changelog entry. Small PRs are easier to review.
- Commit subjects are short, imperative, and end with the issue number when there is one, e.g. ``Make `DestinationSlotId` required in `UpdateGuestStarSlotRequest` #133``.
- Include tests with the change (see below). If something in the issue is deliberately left out, say so in the PR description.
- Describe how you verified the change. For API behavior that unit tests cannot prove, say whether you ran it against Twitch.

### Updating for a Twitch API Change

[#98](https://github.com/Yoyoyopo5/TwitchySharp/issues/98) tracks the Twitch Developers changelog. Each changelog entry gets its own issue with a checklist. For each item on the checklist:

1. **Find the type.** Endpoints live under `src/Api/TwitchySharp.Api.Helix/Endpoints/<Group>/<EndpointName>/` (and `TwitchySharp.Api.Authentication/Endpoints/` for oauth2). A request is `<Name>Request.cs` with a `<Name>ResponseContent.cs` next to it. EventSub notifications are under `src/EventSub/TwitchySharp.EventSub/Notifications/`.
2. **New endpoint?** Follow [Adding New Request Types](adding-new-request-types.md): derive from `TwitchHelixRequest<T>`, set `Path`, `Method` and `QueryParameters`, and expose the endpoint's parameters as `required` or optional `init` properties that make invalid combinations unrepresentable where possible.
3. **Scopes and tokens.** Implement `IAuthenticatedTwitchRequest<T>` with the context matching the endpoint's token type, and a `DefaultAuthenticationContext` that lists every scope Twitch accepts (`UserWithScopesAuthenticationContext.ValidScopes` is satisfied by *any* of them). A new scope goes in `Primitives/ScopeDefinitions.cs` in `TwitchySharp.Api`. If a changelog item adds a token type or scope to an existing endpoint, update its context. See [Authenticating Requests](authenticating-requests.md).
4. **New field or enum value?** Add the property to the response or event type; make it nullable if the documentation does not guarantee it. Enum-like values are wrapper structs with static definitions, so add a new static definition rather than a closed enum. For EventSub changes see [Adding new EventSub Notifications](adding-new-eventsub-notifications.md), including registering the type in the deserializer and, for subscriptions, `EventSubSubscriptionExtensions.DefaultSubscriptionTypeSpecificationRegistry`.
5. **XML docs.** Document every public member and link the reference page.
6. **Tests.** Add or update a unit test next to the existing ones in the matching `tests/Unit/...` project: assert on the request's `RequestUri` and content, and deserialize a representative JSON response for new response fields. If the change cannot be covered without Twitch, add or update an E2E test and say so in the PR.
7. **Seal** new concrete request records (see conventions).
8. **PR.** Reference the changelog issue with `Refs #N` and tick only the items the PR covers. Mention anything on the checklist you chose not to implement and why.

### Documentation

The guides in `docs/` are written to be read in this order: [design priorities](design-priorities.md), [architecture](architecture.md), then the how-to pages. If you change behavior that a guide describes, update the guide in the same PR.
