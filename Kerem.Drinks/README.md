# C# Bar – Drinks Menu

A console application for restaurant staff to browse the drinks menu. The drink data is not stored locally: it is fetched live from an external drinks database, [TheCocktailDB](https://www.thecocktaildb.com/api.php), over HTTP.

## What the app does

1. When the app starts, it shows a main menu with **Drinks Menu** and **Exit**.
2. **Drinks Menu** fetches every drink category from the API and lists it with a number (Beer, Cocktail, Cocoa, Coffee / Tea, and so on).
3. The employee types a category number, and the app fetches and lists all drinks in that category.
4. The employee types the name of a drink, and the app fetches and shows its details: name, category and the glass to serve it in. The API search matches partial names, so a search such as `Margarita` can show more than one drink.
5. The employee then returns to the main menu.

## Requirements

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0). `global.json` pins SDK 9.0.x and allows newer minor versions.
- An internet connection, because all data comes from TheCocktailDB.
- No database, API key or other configuration is needed. The app uses the free public test key (`1`) that is part of the API URL.

### NuGet packages

| Package | Used for |
|---|---|
| `Spectre.Console` | Selection menu, coloured output and the FIGlet banner |
| `Newtonsoft.Json` | Deserializing the API's JSON responses into the models |
| `Microsoft.Extensions.DependencyInjection` | Referenced but not used yet |
| `System.Security.Permissions` | Referenced but not used yet |

`dotnet restore` installs all of them.

## How to run

From a terminal:

```bash
git clone <repository-url>
cd CodeReviews.Console.Drinks/Kerem.Drinks
dotnet restore
dotnet run --project Kerem.Drinks
```

From an IDE: open `Kerem.Drinks.slnx` in Rider or Visual Studio 2022 (17.13 or newer), set **Kerem.Drinks** as the startup project and run it.

### Using the app

- Move through the main menu with the arrow keys and press **Enter**.
- At the category list, type the **number** of the category and press **Enter**.
- At the drink list, type the **name** of the drink, for example `Mojito`, and press **Enter**.

## How it works

### Project structure

```
Kerem.Drinks/
├── Program.cs                         Main menu and flow between the steps
├── Models/
│   ├── Category.cs                    Response wrapper for list.php?c=list
│   ├── CategoriesProperties.cs        One category (strCategory)
│   ├── Drink.cs                       Response wrapper for filter.php?c=<category>
│   ├── Properties.cs                  One drink in a category (strDrink)
│   ├── DrinkDetails.cs                Response wrapper for search.php?s=<name>
│   └── DrinkDetailsProperties.cs      Drink details (strDrink, strCategory, strGlass)
└── Services/
    ├── CategoryApiService.cs          Fetches and lists categories
    ├── DrinkByCategoryApiService.cs   Fetches and lists drinks in a category
    └── DrinkDetailsApiService.cs      Fetches and shows details for a drink
```

### API endpoints

| Step | Endpoint |
|---|---|
| Categories | `GET https://www.thecocktaildb.com/api/json/v1/1/list.php?c=list` |
| Drinks in a category | `GET https://www.thecocktaildb.com/api/json/v1/1/filter.php?c={category}` |
| Drink details | `GET https://www.thecocktaildb.com/api/json/v1/1/search.php?s={name}` |

Every response has the shape `{ "drinks": [ ... ] }`. Each wrapper model maps the `drinks` array to a list of small property classes. When nothing matches, the API returns `"drinks": null`.

### Error handling

- Each service wraps its HTTP call in `try/catch` for `HttpRequestException`. If the API is unreachable or returns an error status, the app prints the error instead of crashing. The category and details services print the full exception with `AnsiConsole.WriteException`. The drinks-by-category service prints only the error message, in red.
- When the API returns `drinks: null`, for example for a drink name that doesn't exist, the app prints a red message instead of looping over an empty result.
- If the category input is not a number, or the number is outside 1–11, the app prints a red message and goes back to the main menu.

### Category numbers

The category list on screen is numbered in the order the API returns it. `Program.cs` maps each number from 1 to 11 to a hard-coded category name (1 = Beer, 2 = Cocktail, … 11 = Soft Drink), and passes that name to `DrinkByCategoryApiService`. If TheCocktailDB adds, removes or reorders categories, the numbers on screen and the hard-coded names will no longer match.

## Known limitations

- **Exit doesn't close the app yet.** The main menu only handles option 1, so choosing **2. Exit** shows the menu again. Close the app with **Ctrl+C** for now.
- The drink name is not checked against the list that was just shown. Any name can be typed, and the search runs across all categories.
- Each step creates and disposes its own `HttpClient`.

## Architectural choices

- **Console UI with Spectre.Console.** Spectre gives a selection menu with arrow keys, coloured output and the FIGlet banner, with very little code.
- **One service per endpoint.** Each API call lives in its own class under `Services/`. `Program.cs` only decides what happens next and doesn't build URLs or parse JSON.
- **Separate models per response.** Each endpoint returns different fields, so each has its own small model instead of one large shared class.
- **Newtonsoft.Json for deserialization.** `[JsonProperty]` maps the API's `strXxx` field names to readable C# property names, such as `strDrink` → `Name`.
- **HttpClient passed in through the constructor.** The services take an `HttpClient` instead of creating one themselves. This keeps them independent of how the client is created and leaves room for dependency injection later.
- **Only a few detail fields.** The detail view shows name, category and glass, which are always filled in by the API. <!-- TODO: explain in your own words why you chose these fields, or update this point if you show more fields. -->

## Reflection

<!--
The requirements say this part must be written in your own words, so it is left for you.
Some questions to get you started:
- Was this your first time consuming a Web API? What surprised you?
- What was hard? (for example: understanding the JSON shape, async/await, HttpClient, nulls from the API)
- What would you do differently if you started over?
- What would you improve with more time?
- What did you learn that you will take into the next project (building your own API)?
-->

_TODO: write your reflection here._
