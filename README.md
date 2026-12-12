# GraphiteUi

Blazor UI component library for .NET 11 with static SSR and interactive rendering support.

- [docs/API.md](docs/API.md) - API reference for consumers: components, parameters, services, theme tokens, known gaps.
- [AGENTS.md](AGENTS.md) - contributor guide and conventions.

## Build

```bash
dotnet build GraphiteUi.slnx
```

GitHub Actions restores and builds the solution in Release on every branch push and pull request update.

## Releases

Two feeds:

- **GitHub Packages (development):** a push to `master` or `develop` publishes `<major.minor.patch>-dev.<GITHUB_RUN_NUMBER>`. The version parts come from the evaluated `Version` in `GraphiteUi/GraphiteUi.csproj`, with any prerelease or build metadata removed (for example, `1.2.3-preview.1` publishes as `1.2.3-dev.42`). A direct push to `master` publishes only this package.
- **NuGet.org (release):** pushing a tag matching `v*` publishes only if the tagged commit belongs to `master` (its tip or an ancestor). The package keeps the project `Version`, including any prerelease suffix, so the tag should match it (for example, tag `v1.2.3-preview.1` for project version `1.2.3-preview.1`). Merging a pull request alone does not publish to NuGet.org.

Install from NuGet.org with `dotnet add package GraphiteUi --prerelease`. Install development builds with `--source "https://nuget.pkg.github.com/IvanDmitriev1/index.json" --prerelease`; the feed needs a GitHub token with `read:packages`.

## Publishing setup

- NuGet.org: create a trusted publishing policy for GitHub Actions with owner `IvanDmitriev1`, repository `GraphiteUi`, workflow file `publish-nuget.yml`, an empty environment and package scope `GraphiteUi`. The job authenticates with OIDC through `NuGet/login@v1`; no long-lived API key is needed.
- GitHub repository settings, **Secrets and variables > Actions**:
  - `NUGET_USER`: the NuGet.org profile username (not the email address) of the person who created the policy.
  - `GH_PACKAGES_TOKEN`: a GitHub personal access token with `write:packages` (and `repo` if package visibility requires it).
