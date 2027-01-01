# Local secrets and configuration

The checked-in SQL connection strings use local Windows authentication and contain no SQL passwords. For another database or SQL authentication, set `ConnectionStrings__DbConnection` in the API process environment. The TestBogus sample uses `ConnectionStrings__DefaultConnection`. ASP.NET Core environment configuration overrides appsettings.json.

For the loyalty-enabled API under `2/Sep2026_NL_DI`, set `ThirdPartyApi__ApiKey` in the process environment before making loyalty requests. The checked-in API key is intentionally empty. You may override `ThirdPartyApi__SystemId` and `ThirdPartyApi__ApiBaseUrl` the same way. Never paste credentials into the example notes or commit them to configuration.

The database passwords and loyalty API key previously committed in this PR have been removed from its commits and example notes. Their owners must revoke/rotate them in SQL Server and the loyalty provider. Old fork clones, PR references, and public commit links may still retain them; source cleanup does not revoke credentials.
