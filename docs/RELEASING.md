# Releasing

A release is a tag `vX.Y.Z` (or `vX.Y.Z-preview.N`) pushed to GitHub: the `Release` workflow builds, tests and packs
the library, publishes the package on nuget.org and creates the GitHub release with the packages.

## Once

1. **nuget.org**: sign in, then *Account* > *Trusted Publishing* > *Add policy*:
   - repository owner `m1ksoftware`, repository `Plugin.Maui.AdvancedPullToRefresh`;
   - workflow file `release.yml`;
   - environment `nuget`.

   No API key is created or stored: at every release the workflow gets a short-lived key from nuget.org.
2. **GitHub**, in the settings of the repository:
   - *Environments* > *New environment* `nuget` (optionally with required reviewers: every release then waits for an
     approval);
   - *Secrets and variables* > *Actions* > secret `NUGET_USER`: the user name on nuget.org (not the email).

## Every release

1. Check locally: `scripts/pack.sh X.Y.Z`, then try the package in an app (`dotnet nuget add source ./artifacts`).
2. Move the notes of `[Unreleased]` in `CHANGELOG.md` to a new section `[X.Y.Z]`, with the links at the bottom.
   If `README.md` changed, apply the same changes to `docs/README.nuget.md`, the README of the package: nuget.org
   renders Markdown only, so that copy has no HTML (`<img>`, `<div>`, `<br />`...).
3. Commit, then tag and push:

   ```shell
   git tag vX.Y.Z
   git push origin master vX.Y.Z
   ```

4. Follow the workflow in *Actions*. A version with a hyphen (`-preview.1`) is published as a prerelease, also on
   GitHub.

## Versions

[Semantic Versioning](https://semver.org/): since 1.0.0 the public API is stable. A fix is a patch (1.0.1), a new
feature that keeps the existing API is a minor version (1.1.0), a change that breaks the API is a major version (2.0.0).
After a release, package validation compares the public API with the last published version: once the package is on
nuget.org, set both `PackageValidationBaselineVersion` and `Version` in the project to the version just released. The
CI packs `<Version>-ci.<run>`, and validation fails if its assembly version is lower than the baseline.
