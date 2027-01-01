# Configuration and exposed credential remediation

The SQL connection string uses local Windows authentication. For another database or SQL authentication, set `ConnectionStrings__DbConnection` in the API process environment; ASP.NET Core environment settings override appsettings.json.

Loyalty integration is disabled by default. To enable it, set `LoyaltyApi__Enabled=true`, `LoyaltyApi__ApiKey` to your current key, and `LoyaltyApi__SystemId` to your merchant ID in the process environment. Never commit a real API key or SQL password.

The previously committed database password and loyalty API key were removed from the PR history. Their owners must revoke/rotate them in SQL Server and the loyalty provider. Old clones and public commit/PR references may retain exposed values; removing source values does not revoke them.
