# Online Art Gallery - ASP.NET Core Razor Pages CRUD (Lab 07)

ASP.NET Core (.NET 9.0) Razor Pages application implementing full Create, Read, Update, and Delete (CRUD) operations for the **Online Art Gallery** using `Microsoft.Data.SqlClient` and Microsoft SQL Server LocalDB.

## Prerequisites
- .NET 8.0 / 9.0 SDK
- Microsoft SQL Server LocalDB (`(LocalDB)\MSSQLLocalDB`)

## Setup & Execution
1. Clone repository:
   ```bash
   git clone <your-github-repo-url>
   cd ArtGalleryRazorCRUD
   ```
2. Restore & run:
   ```bash
   dotnet restore
   dotnet run
   ```
3. Navigate to `http://localhost:5077/Artworks` (or the URL printed in console). Database `Lab07ArtGalleryDB` and table `dbo.Artworks` are automatically initialized on startup via `DbInitializer` (or manually via `sql_script.sql`).
