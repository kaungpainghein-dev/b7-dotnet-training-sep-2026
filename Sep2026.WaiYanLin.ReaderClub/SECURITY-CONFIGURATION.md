# Local database configuration

ReaderClub reads its SQL Server connection string from the process environment variable `ConnectionStrings__DefaultConnection` when a context is created without configured EF options. Set it to a valid connection string outside the repository before running the API. Contexts created with configured `DbContextOptions` keep those options.

For a local Windows-authenticated SQL Server, use `Server=.;Database=Sep2026Db;Integrated Security=True;TrustServerCertificate=True;`. Certificate trust is for local development only. For SQL authentication, supply the full connection string through the environment; do not commit it.

The password previously committed here has been removed from the PR commits. The database owner must rotate it anywhere it was used. Old fork clones, PR references, and public commit links may still retain the exposed value; source cleanup does not revoke credentials.
