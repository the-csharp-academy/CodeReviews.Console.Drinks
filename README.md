# C# Bar – Drinks Menu

A console application for restaurant staff to browse the drinks menu. The drink data is not stored locally: it is fetched live from an external drinks database, [TheCocktailDB](https://www.thecocktaildb.com/api.php), over HTTP.

## What the app does

1. When the app starts, it fetches every drink category from the API and lists it with a number (Beer, Cocktail, Cocoa, Coffee / Tea, and so on).
2. The employee types a category number, or `12` to exit. The app fetches and lists all drinks in the chosen category.
3. The employee types the name of a drink from the list. The app fetches and shows its details: name, category, the glass to serve it in and the ingredients.
4. The app then returns to the category list.

## Requirements

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0). `global.json` pins SDK 9.0.x and allows newer minor versions.
- An internet connection, because all data comes from TheCocktailDB.
- No database, API key or other configuration is needed. The app uses the free public test key (`1`) that is part of the API URL.

### NuGet packages

| Package | Used for |
|---|---|
| `Spectre.Console` | Coloured output, exception output and the FIGlet banner |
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

- At the category list, type the **number** of the category and press **Enter**. Type `12` to exit.
- At the drink list, type the **name** of the drink exactly as it is shown, including upper and lower case, and press **Enter**. The number in front of the drink can't be used.

## How it works

### Project structure

```
Kerem.Drinks/
├── Program.cs                         Category menu and flow between the steps
├── Models/
│   ├── Category.cs                    Response wrapper for list.php?c=list
│   ├── CategoriesProperties.cs        One category (strCategory)
│   ├── Drink.cs                       Response wrapper for filter.php?c=<category>
│   ├── Properties.cs                  One drink in a category (strDrink)
│   ├── DrinkDetails.cs                Response wrapper for search.php?s=<name>
│   └── DrinkDetailsProperties.cs      Drink details (name, category, glass, ingredients 1-15)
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
- Other errors, such as a request timeout or a response that isn't valid JSON, are not caught yet and will stop the app.
- When the API returns `drinks: null` for the category list or the drinks in a category, the app prints a red message instead of looping over an empty result.
- If the category input is not a number, or the number is outside 1–12, the app prints a red message and shows the category list again.
- If the drink name is empty or not in the list that was just shown, the app prints a red message and shows the category list again.
- Ingredient fields that are `null` in the API response are left out of the drink details.

### Category numbers

The category list on screen is numbered in the order the API returns it. `Program.cs` maps each number from 1 to 11 to a hard-coded category name (1 = Beer, 2 = Cocktail, … 11 = Soft Drink), and passes that name to `DrinkByCategoryApiService`. If TheCocktailDB adds, removes or reorders categories, the numbers on screen and the hard-coded names will no longer match.

## Known limitations

- Each step creates and disposes its own `HttpClient`.

## Architectural choices

- **Console UI with Spectre.Console.** Spectre gives coloured output and the FIGlet banner with very little code. The menus are numbered lists read with `Console.ReadLine`.
- **One service per endpoint.** Each API call lives in its own class under `Services/`. `Program.cs` only decides what happens next and doesn't build URLs or parse JSON.
- **Separate models per response.** Each endpoint returns different fields, so each has its own small model instead of one large shared class.
- **Newtonsoft.Json for deserialization.** `[JsonProperty]` maps the API's `strXxx` field names to readable C# property names, such as `strDrink` → `Name`.
- **HttpClient passed in through the constructor.** The services take an `HttpClient` instead of creating one themselves. This keeps them independent of how the client is created and leaves room for dependency injection later.
- **Only a few detail fields.** The detail view shows name, category, glass and ingredients. Other fields in the API response, such as measures and instructions, are not shown.

## Reflection

I had already worked with APIs in my job before this project, so making HTTP calls was not new to me. I still found it useful to go back to the basics and build the whole thing myself in a small console app.

The hardest part was mapping the JSON to models. I had to understand the shape of each response before I could write classes that matched it.

What I am most happy with is the full API flow: sending a request, turning the response into C# objects and showing the result to the user in the console.

With more time, I would remove the repetition in `Program.cs`. The switch statement has eleven cases that do almost the same thing, and one shared block could replace them. I would also improve the menus, so that the user can pick a drink from the list instead of typing its exact name.
