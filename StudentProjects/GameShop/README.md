# GameShop

First student contributor: **Kaung Paing Hein** ([kaungpainghein-dev](https://github.com/kaungpainghein-dev)).

First submission: [PR #8](https://github.com/sannlynnhtun-coding/b7-dotnet-training-sep-2026/pull/8), created **2026-11-14T08:50:13Z** (UTC). Attribution follows the earliest student PR creation date, including submissions later replaced by repair PRs; maintainer repair commits do not replace student authorship.

Open [GameShop.slnx](GameShop.slnx).

| Folder | Project file |
|---|---|
| `Database` | [Sep2026.GameShop.Database.csproj](Database/Sep2026.GameShop.Database.csproj) |
| `Domain` | [Sep2026.GameShop.Domain.csproj](Domain/Sep2026.GameShop.Domain.csproj) |
| `WebApi` | [Sep2026.GameShop.Api.csproj](WebApi/Sep2026.GameShop.Api.csproj) |

Project filenames, assemblies, namespaces, application source, configuration values, and database content retain their existing names and behavior. Only folder/solution organization, file references, and documentation are changed.

## Existing project documentation

# Game Shop configuration

Open `Sep2026.GameShop.Api/Sep2026.GameShop.slnx` for the standalone solution.

Database and loyalty credentials are supplied through ASP.NET Core configuration. From the `Sep2026.GameShop.Api` directory, set development secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your database connection string>"
dotnet user-secrets set "LoyaltyPointSystem:ApiKey" "<your rotated API key>"
dotnet user-secrets set "LoyaltyPointSystem:SystemId" "<your merchant system ID>"
dotnet user-secrets set "LoyaltyPointSystem:IsEnabled" "true"
```

For deployment use `ConnectionStrings__DefaultConnection`, `LoyaltyPointSystem__ApiKey`, `LoyaltyPointSystem__SystemId`, and `LoyaltyPointSystem__IsEnabled` environment variables or a secret store. Loyalty calls are disabled by default. Without a database override, the API uses local Windows integrated authentication.

Rotate the database password and loyalty API key exposed in the original pull request before enabling the integration. Removing credentials from source does not revoke them.

Run the SQL regression suite with `dotnet run --project tests/GameShop.Regression` from the repository root. It creates and removes a uniquely named test database; `GAMESHOP_TEST_SQL` overrides the default local Windows authentication connection.
