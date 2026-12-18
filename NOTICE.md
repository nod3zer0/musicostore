# Third-party components and licenses

MusicoStore builds on open-source software. The licenses below are preserved
verbatim in this repository; this notice only summarizes where each component
is used.

## Vendored client-side libraries (`MusicoStore.Web/wwwroot/lib/`)

| Component | Path | License |
| --- | --- | --- |
| Bootstrap | `wwwroot/lib/bootstrap/` | MIT (see `wwwroot/lib/bootstrap/LICENSE`) |
| jQuery | `wwwroot/lib/jquery/` | MIT (see `wwwroot/lib/jquery/LICENSE.txt`) |
| jQuery Validation | `wwwroot/lib/jquery-validation/` | MIT (see `wwwroot/lib/jquery-validation/LICENSE.md`) |
| jQuery Validation Unobtrusive | `wwwroot/lib/jquery-validation-unobtrusive/` | MIT (see `wwwroot/lib/jquery-validation-unobtrusive/LICENSE.txt`) |

## NuGet packages

| Package | Use | License |
| --- | --- | --- |
| ASP.NET Core 8 / EF Core 8 / Identity | Web frameworks and data access | MIT |
| Bogus | Realistic demo/test data generation | MIT |
| Swashbuckle.AspNetCore | Swagger/OpenAPI documentation for the WebAPI | MIT |
| Gelf.Extensions.Logging | Optional GELF/Graylog log shipping | MIT |
| xUnit, Moq, coverlet | Unit testing of the business layer | Apache-2.0 / MIT / MIT |
| Playwright for .NET-style browser tests via Node (`Tests/PlaywrightTests/`) | E2E browser testing | Apache-2.0 |

## Diagrams

`Diagrams/ERD.png` and `Diagrams/UCD.png` were created by the project team for
this coursework project and are distributed under the same license as the rest
of the repository.
