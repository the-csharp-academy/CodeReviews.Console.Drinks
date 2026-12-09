# Drinks Information

Drinks Information is a console-based application for browsing drink categories and recipes using TheCocktailDB API. It allows users to view drink details, save favorite drinks, and track the most viewed drinks locally.

## Features

- Browse drinks by category
- View drink details and ingredients
- Add drinks to a favorites list
- Remove drinks from favorites
- View popular drinks by number of views
- Store favorites and popularity data locally using SQL Server

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB
- An internet connection for TheCocktailDB API

## Setup

1. Clone or download the repository:

```bash
git clone <repository-url>
cd Drinks
```

2. Run the application:

```bash
dotnet run --project Drinks/Drinks_Info.csproj
```

You can also open `Drinks.slnx` in Visual Studio and run the project using the start button.

## Configuration

The `appsettings.json` file contains the SQL Server connection string:

```json
{
  "ConnectionStrings": {
	"DefaultConnection": "Server=(localdb)\\DrinksInfoDB;Database=DrinksInfoDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

The application uses SQL Server LocalDB and creates the database and required tables automatically when it starts.

## How It Works

The application initializes the database, configures an HTTP client for TheCocktailDB API, and displays a Spectre.Console menu.

Users can browse categories, select a category, choose a drink, and view its details. Opening a drink detail page increments or creates its entry in the popular-drinks table.

The application stores two types of records:

- Favorite drinks, with a drink ID and name
- Popular drinks, with a drink ID, name, and view count

The application uses Dapper to insert, retrieve, update, and delete records in SQL Server.

## Development Challenges
- This was my first calling an API to retrieve data from it, I wanted to use .NETs HTTP client as I read it was used as the industry standard so I can start to get familiarized with it.
- It was also the first time I created an extension method, as I wanted a reusable way to translate raw data into a readable table and Spectre.Console didn't provide a simple way to do so. And understanding reflection was also a bit confusing in the beginning but once I understood how it works I quickly found out how powerful of a tool it is.
- Also this was the first time too (lots of first times here 😅) that im working with an async architecture, I dont exactly understand yet the implications of this, since I come from a background in Game Development I thought it was gonna be more about doing multiple things at the same time or multiple methods getting called asynchronously but it felt like coding synchronously just having to change syntax to Task and async -> await 🤷‍♂️.