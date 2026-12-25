# KhStore

First student contributor: **Kaung Htet Naing** ([juggerkaung](https://github.com/juggerkaung)).

First submission: [PR #34](https://github.com/sannlynnhtun-coding/b7-dotnet-training-sep-2026/pull/34), created **2026-12-05T07:29:16Z** (UTC). Attribution follows the earliest student PR creation date, including submissions later replaced by repair PRs; maintainer repair commits do not replace student authorship.

Open [KhStore.slnx](KhStore.slnx).

| Folder | Project file |
|---|---|
| `DataAccess` | [Sep2026_NL_DI.DataAccess.csproj](DataAccess/Sep2026_NL_DI.DataAccess.csproj) |
| `Domain` | [Sep2026_NL_DI.Domain.csproj](Domain/Sep2026_NL_DI.Domain.csproj) |
| `WebApi` | [Sep2026_NL_DI.csproj](WebApi/Sep2026_NL_DI.csproj) |

Project filenames, assemblies, namespaces, application source, configuration values, and database content retain their existing names and behavior. Only folder/solution organization, file references, and documentation are changed.

## Existing project documentation

# Store API

Set `ConnectionStrings__DbConnection` through the environment or a local secret store before running the API. `GET /api/store` reads the configured SQL Server database.
