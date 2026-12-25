# Homework configuration

The Book API projects use ASP.NET Core configuration. Database credentials and loyalty API credentials must be configured locally, never committed.

From either homework variant's `WebApi` directory, configure development secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:DbConnection" "<your database connection string>"
dotnet user-secrets set "LoyaltyApi:ApiKey" "<your rotated API key>"
dotnet user-secrets set "LoyaltyApi:SystemId" "<your merchant system ID>"
```

For deployment, supply `ConnectionStrings__DbConnection`, `LoyaltyApi__ApiKey`, and `LoyaltyApi__SystemId` through environment variables or a secret store. Replace the previously exposed credentials at the database and loyalty service before running the integration.