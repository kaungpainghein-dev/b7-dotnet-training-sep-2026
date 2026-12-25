# ReaderClub

First student contributor: **Wai Yan Lin** ([waiyanlin-wonz](https://github.com/waiyanlin-wonz)).

First submission: [PR #2](https://github.com/sannlynnhtun-coding/b7-dotnet-training-sep-2026/pull/2), created **2026-11-13T14:12:55Z** (UTC). Attribution follows the earliest student PR creation date, including submissions later replaced by repair PRs; maintainer repair commits do not replace student authorship.

Open [ReaderClub.slnx](ReaderClub.slnx).

| Folder | Project file |
|---|---|
| `Database` | [Sep2026.WaiYanLin.ReaderClub.Database.csproj](Database/Sep2026.WaiYanLin.ReaderClub.Database.csproj) |
| `WebApi` | [Sep2026.WaiYanLin.ReaderClub.WebApi.csproj](WebApi/Sep2026.WaiYanLin.ReaderClub.WebApi.csproj) |

Project filenames, assemblies, namespaces, application source, configuration values, and database content retain their existing names and behavior. Only folder/solution organization, file references, and documentation are changed.

## Existing project documentation

Database access defaults to Windows integrated authentication against local SQL Server. Override with the `ConnectionStrings__DefaultConnection` environment variable; keep credentials outside source control. Rotate any previously exposed database credentials.
