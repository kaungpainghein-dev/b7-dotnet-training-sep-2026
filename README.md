# September 2026 .NET training

- [Student projects](StudentProjects/README.md): one folder per system, with student ownership and original PR attribution.
- [Homework exercises](Homework/README.md): standalone HTTP client and JavaScript exercises.
- [Folder organization and project path map](docs/project-organization.md).
- `tests/`: existing regression projects; their project references follow the reorganized systems.
- `docs/`: repository documentation and audit history.

Student projects and homework are indexed by the creation date of the earliest student PR. Maintainer fixes and repair PRs do not replace the original student's attribution.

Training samples (`Sep2026.ConsoleApp*`, `Sep2026.AtmConsoleApp`, `Sep2026.WebApi`, `Sep2026.WinFormsApp`, `Sep2026.HttpClientSample`, `Sep2026.ProjectIdea*`, and `Html`) retain their existing locations and names. They are kept separate from student submissions. `Sep2026.slnx` remains available with updated references; each student system also has its own solution where applicable.

## Existing training notes

ADO.NET 
Dapper (Micro ORM)
EFCore (ORM)
	- Model First
	- Code First
	- Database First - split project 
Console App
Windows Forms (Read)
ASP.NET Core Web API (RESTful API) + Postman + Swagger
HttpClient, RestSharp, Refit
Async Await
Dependency Injection



dotnet ef dbcontext scaffold "Server=.;Database=Sep2026Db;Integrated Security=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer --output-dir AppDbContextModels --context AppDbContext --no-onconfiguring --force
Database samples use Windows integrated authentication by default. Set `ConnectionStrings__DefaultConnection` for ConsoleApp3, ConsoleApp4, and ProjectIdea1, or `ConnectionStrings__Sep2026Db` for RecipeAndPantryFinder, to supply an external connection string. The recipe API also requires `Spoonacular__ApiKey`; keep this in the environment or a secret store, not tracked configuration. Previously published credentials must be rotated by their owners.

The StudentProjects/SupermarketPos/Original/WebApi also requires `ConnectionStrings__DefaultConnection`. Supply it through the environment or a secret store with a least-privileged SQL login; do not put credentials in tracked configuration.

## Local training security boundary

These unauthenticated APIs are local training samples. Bind them only to localhost, use disposable training data and a least-privileged SQL login, and do not expose their ports through a public host, tunnel, reverse proxy, or container port mapping. Authentication and authorization are required before any public deployment. Development exception pages and the clinic database diagnostic endpoint are for local development only.

SQL values must be bound as parameters rather than interpolated into command text. The JSON answer importer accepts an optional input-file argument for testing: `dotnet run --project Sep2026.ProjectIdea1 -- path/to/answers.json`.

Run `dotnet run --project tests/SecurityRegression` to check SQL injection payloads against a newly created temporary SQL database and recipe credential/error handling against a mock HTTP handler. The SQL identity must be allowed to create/drop test databases; the test removes its database afterward. Run `dotnet list Sep2026.slnx package --vulnerable --include-transitive` for the root solution's dependency audit. The additional ReaderClub, Battleship, and Clinic projects should also be audited when changed because they have separate project/solution files.

Recipe requests send the external API key in the redacted `x-api-key` header, require an HTTPS upstream, and do not follow redirects. See the [Spoonacular authentication documentation](https://spoonacular.com/food-api/docs#Authentication). The SQL client patch also updates the vulnerable transitive cryptography dependency; see [Microsoft's advisory](https://github.com/advisories/GHSA-2fmv-rv2c-59x7).

## Spoonacular and local recipes

Local recipe and ingredient CRUD remains at `/api/Recipe` and `/api/Ingredient`. The separate `/api/spoonacular` routes provide upstream recipe search (`?query=pasta&number=1`), recipe details (`/{id}`), ingredients (`/{id}/ingredients`), and pantry matching (`/pantry`). Search counts must be between 1 and 100. These routes require an externally supplied key and use HTTPS with a redacted `x-api-key` header.

For local Development, save the key with .NET User Secrets for `StudentProjects/RecipeAndPantryFinder/Original/WebApi`; its UserSecretsId identifies the store but contains no credential. Outside Development, configure `Spoonacular__ApiKey` through the environment or a secret provider. The base URL defaults to `https://api.spoonacular.com`. Mock coverage is included in `dotnet run --project tests/SecurityRegression`; that test does not call Spoonacular.

The PersonalityTest context defaults to Windows authentication for local `Sept2026Db`; override it with `ConnectionStrings__PersonalityTestDb` rather than embedding database credentials.

The security regression also starts a temporary Kestrel server bound to loopback on an automatically assigned port, exercises `/api/spoonacular` over HTTP with a mocked upstream handler, and checks that `/api/Recipe` still uses local data. It checks validation, recipe and ingredient mapping, pantry matching, upstream 404/error responses, and credential/detail redaction. It does not use a real Spoonacular key or send upstream network requests.

The same route smoke checks also run over local HTTPS with normal certificate validation enabled, using a trusted .NET development certificate (`dotnet dev-certs https --check --trust`). The test checks HTTP-to-HTTPS redirection before exercising the mocked-upstream routes. It does not install certificates or bypass validation.

Recipe, pantry, and ingredient requests validate required names, schema length limits, nonnegative quantities/durations, and positive servings. Missing ingredient parent recipes return 404; rejected ingredient moves leave existing data unchanged. Personality tests reject duplicate question answers with 409 and serialize answer/submission operations per test; legacy duplicate rows cannot satisfy the completion check. These cases are covered by the SQL and local HTTP/HTTPS security regression.

The deeper local audit and its remaining scope limits are recorded in [the audit report](docs/local-audit-2026-11-15.md). Additional isolated regressions can be run with `dotnet run --project tests/Supermarket.Regression` and `dotnet run --project tests/OtherApis.Regression`. Like the existing SQL regressions, they create and delete only uniquely named temporary databases.
