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
