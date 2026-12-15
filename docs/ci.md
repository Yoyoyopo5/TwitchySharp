# CI and releases

## What runs on a pull request

`.github/workflows/ci.yml` runs on pull requests to `master`, pushes to `master`,
and on demand (`workflow_dispatch`). On `ubuntu-latest` it:

1. installs the .NET 8, 10 and 11 SDKs (the libraries multi-target
   `net8.0;net10.0;net11.0`),
2. restores and builds `TwitchySharp.slnx` in Release,
3. runs every unit test project (`tests/Unit`, `net10.0`) and the offline
   integration test projects (`tests/Integration`, `net11.0`; they use local
   Kestrel test servers and need no credentials),
4. writes a per-project result table to the job summary and uploads the TRX files
   as the `test-results` artifact,
5. runs `dotnet pack` and uploads the `.nupkg`/`.snupkg` files as the `packages`
   artifact.

Not run in CI: `tests/E2E` (they call the live Twitch API with real credentials;
they are built but never executed). `TwitchySharp.EventSub.Websocket.Tests.Integration`
runs as a non-blocking step because `Test_Reconnects` currently fails
intermittently; remove `continue-on-error` (and the exclusion in the main test step)
once it is stable. Tests run on Linux only; the `IanaTimeZoneJsonConverter` test
behaves differently on Windows.

The test projects use xunit v3 on Microsoft.Testing.Platform, so CI runs the
test executables with `dotnet run --project <proj> -- -result-trx <file>`. To
run the same locally: `dotnet run --project tests/Unit/<project> -c Release`.
No code coverage is collected: `coverlet.collector` is referenced but does not
work under Microsoft.Testing.Platform.

Dependabot (`.github/dependabot.yml`) opens weekly grouped updates for GitHub
Actions and NuGet. Actions are pinned by commit SHA.

## Cutting a release

1. Merge everything to `master`.
2. Push a tag `vMAJOR.MINOR.PATCH` or `vMAJOR.MINOR.PATCH-prerelease`, for
   example `git tag v2.0.0-beta.4 && git push origin v2.0.0-beta.4`.
3. `.github/workflows/release.yml` validates the tag as SemVer, reruns the CI
   workflow, packs with `-p:Version=<tag without v>` (this overrides `<Version>`
   in `Directory.Build.props`), publishes to nuget.org when enabled (below), and
   creates a GitHub Release with the packages attached (marked prerelease when
   the version has a suffix).

Packages are pushed in dependency order with `--skip-duplicate`, so re-running a
partly failed release is safe. The published packages are `TwitchySharp.Core`,
`.Api`, `.Api.Authentication`, `.Api.Helix`, `.EventSub`, `.EventSub.Webhooks`,
`.EventSub.Webhooks.AspNetCore` and `.EventSub.Websocket`; all of them already
exist on nuget.org (latest `2.0.0-beta.3`).

## One-time owner setup for nuget.org (Trusted Publishing)

Publishing uses [NuGet Trusted Publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing):
GitHub OIDC is exchanged for a short-lived API key, so no API key is stored in
the repository. Until step 3 is done the publish job is skipped and releases
only create the GitHub Release.

1. On nuget.org, open the account that owns the packages, then
   **Trusted Publishing**, and add a policy: repository owner `Yoyoyopo5`,
   repository `TwitchySharp`, workflow file `release.yml`, environment `nuget`.
   (Do this under the package-owning account or organization.)
2. In the GitHub repository, create the environment **`nuget`**
   (Settings, Environments). Optionally add required reviewers so every publish
   needs approval, and restrict it to tags `v*`.
3. Add the repository variable **`NUGET_USER`** (Settings, Secrets and variables,
   Actions, Variables) set to the nuget.org *username* (profile name, not email).
   This is a variable, not a secret.
