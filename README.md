# FirstApp (Razor Pages + MVC Feature Folders)

Simple ASP.NET Core app that keeps existing Razor Pages and adds two MVC features using feature folders. Includes responsive layout, partial form, validation, and attribute routing.

## How to run
1) Open `FirstApp.csproj` in Visual Studio 2022 (17.12+).
2) Tools → NuGet Package Manager → Package Manager Console:
   - Add-Migration InitialCreate
   - Update-Database
3) Press F5.

## Route Map
### HelloWorld (feature folder, attribute routing)
- GET /hello → HelloWorldController.Index → /Features/HelloWorld/Views/Index.cshtml
- GET /hello/welcome/{name?}/{numTimes?} → HelloWorldController.Welcome
  - Examples: /hello/welcome, /hello/welcome/Milo, /hello/welcome/Milo/3

### Movies (feature folder, attribute routing)
- GET /movies → MoviesController.Index
- GET /movies/details/{id:int} → MoviesController.Details
  - Examples: /movies/details/1, /movies/details/2

### Razor Pages (existing)
- Students CRUD under /Students/* (e.g., /Students/Index, /Students/Create, /Students/Edit).

Why use feature folders? Controllers and views live together per feature, reducing navigation time and keeping related code in one place.
