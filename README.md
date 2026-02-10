# Image Service API

Web API for image management:
- upload image by URL
- generate previews (100x100, 300x300)
- get image URLs
- delete images

## Tech stack
- ASP.NET Core (.NET 8)
- Entity Framework Core
- SQL Server LocalDB
- ImageSharp
- Postman

## How to run
1. Clone repository
2. Run the project (`dotnet run` or via Visual Studio)
3. API will be available at `http://localhost:5203`

## Database
Uses SQL Server LocalDB.
Database is created automatically via EF Core migrations.

## API testing
Postman collection is available in `/postman`.

Import the collection and set:
- `baseUrl` = `http://localhost:5203`

The `imageId` variable is set automatically after successful upload.
