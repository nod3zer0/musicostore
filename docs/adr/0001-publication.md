# ADR 0001: Public publication of MusicoStore

- Status: Accepted
- Date: 2026-12-18
- Deciders: René Češka (owner), with consent of all team contributors

## Context

MusicoStore was developed as a team project for PV179 (Masaryk University) in a
private university GitLab instance (`gitlab.fi.muni.cz`). The team has decided
to publish the project publicly on GitHub as a portfolio artifact.

The repository was reviewed before publication and the following findings
required action:

1. **No project license existed.** Only vendored client libraries (Bootstrap,
   jQuery and plugins) carried their own MIT license files.
2. **Default credentials were committed** in `appsettings*.json`: the seeded
   admin user, the WebAPI client user, and the WebAPI bearer token
   (`ApiKeyAuth:ValidToken`). These were development conveniences, but the
   published values could be mistaken for real secrets and would invite
   running deployments with well-known credentials.
3. **Graylog (GELF) log shipping was always on.** Every local run attempted to
   send logs to `localhost:12201`, which fails or produces noise without the
   optional Docker logging stack.
4. **Three loose PNG files at the repository root** (`image.png`,
   `image-1.png`, `image-2.png`) were Graylog UI screenshots referenced only by
   the old README, duplicating documentation images without a home.
5. **History contained personal data and internal references**: private email
   addresses of contributors, a personal local path
   (`/Users/karasek/...`) in configuration, university GitLab URLs, and the
   credentials listed above across historical revisions.
6. **CI was bound to university infrastructure** (`.gitlab-ci.yml` with
   `shared-fi` runner tags and `/builds/xceska3/` paths).

## Decision

1. **License: GNU AGPL-3.0-only** for the whole project. MusicoStore is a
   server-rendered web application (ASP.NET Core MVC plus WebAPI); AGPL closes
   the SaaS loophole for a network service and keeps all derivative work open.
   All team contributors approved the license and public migration. The vendored
   MIT libraries keep their own license files unchanged (`NOTICE.md` lists them).
2. **Development-only credentials made explicit.** Seeded users
   (`SeedUsers:Admin`, `SeedUsers:WebApiClient`) and the API token now live in
   configuration with obvious placeholder-style values, are documented as
   strictly for local development, and are environment-overridable via standard
   `ASPNETCORE_`/dotnet configuration (e.g.
   `SeedUsers__Admin__Password`). Production deployments are expected to supply
   their own values before first start.
3. **Graylog shipping became opt-in** (`Graylog:Enabled`, default `false`) in
   both `MusicoStore.Web/Program.cs` and `WebAPI/Program.cs`. The application
   always logs to console; enabling `Graylog:Enabled` plus the optional
   `docker-compose.yml` stack reproduces the centralized-logging demo.
4. **History was sanitized with `git filter-repo`**:
   - replaced committed credentials (`REDACTED`, `REDACTED`,
     `REDACTED`, Graylog example passwords) with `REDACTED` markers;
   - removed the three root `image*.png` files from every revision;
   - replaced university GitLab URLs and CI paths with neutral placeholders;
   - replaced a personal local path with a generic one;
   - normalized author identities to three contributors: Filip Karásek,
     Ondřej Kříž, and René Češka (`nod3zer0 <game1men@gmail.com>`, the public
     GitHub identity of René Češka, who also committed as `xceska3@fi.muni.cz`
     and `xceska06@stud.fit.vutbr.cz`).
   Historical revisions no longer contain the secrets or the stray images.
5. **CI moved to GitHub Actions** (`.github/workflows/dotnet.yml`): restore,
   build and test the solution on .NET 8. The GitLab CI file was removed.
6. **Documentation rewritten**: a professional English `README.md` replaced the
   milestone-log style README; the MVC sub-project README and admin guide were
   removed (their accurate content was folded into the main README).

## Consequences

- The repository can be published without leaking credentials, personal
  addresses, or internal infrastructure references.
- Anyone running the app locally gets working seeded logins from documented
  development-only values; overriding them is a configuration change, not a
  code change.
- Graylog no longer starts logging traffic by default; the feature is
  documented as opt-in.
- Publishing to GitHub (repository creation, push) is performed by the owner
  after final review; this repository retains full sanitized history.

## Verification

- `dotnet build MusicoStore.sln -c Release` completed with zero warnings and zero errors.
- `dotnet test Tests` passed all 164 service tests.
- `CI= npx playwright test MusicoStoreE2ETests.spec.js --workers=1` passed all 40 tests across Chromium and Firefox in 35 seconds. The local server command now resolves the MVC project independently of the caller’s working directory, and the E2E npm lockfile is tracked.
- MVC and WebAPI smoke checks passed against SQLite and deterministic local seed data; README screenshots were captured from those running applications.
