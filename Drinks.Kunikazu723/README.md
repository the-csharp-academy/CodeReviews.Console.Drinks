<a id="readme-top"></a>

<!-- PROJECT LOGO -->
<div align="center">
<h3 align="center">DrinksInfo-TUI</h3>

  <p align="center">
    Text-based User Interface application where you can look up Drinks details: Ingredients, IBA, How to prepare and more.
    <br />
  </p>
</div>

<!-- TABLE OF CONTENTS -->
<details>
  <summary>Table of Contents</summary>
  <ol>
    <li>
      <a href="#about-the-project">About The Project</a>
      <ul>
        <li><a href="#built-with">Built With</a></li>
      </ul>
    </li>
    <li>
      <a href="#getting-started">Getting Started</a>
      <ul>
        <li><a href="#prerequisites">Prerequisites</a></li>
        <li><a href="#installation">Installation</a></li>
      </ul>
    </li>
    <li><a href="#usage">Usage</a></li>
    <li><a href="#architectural-choices">Architectural Choices</a></li>
    <li><a href="#reflection-on-the-development-experience">Reflection on Development</a></li>
  </ol>
</details>



<!-- ABOUT THE PROJECT -->
## About The Project

Flashcards TUI is a simple flashcards application with a Text-Based User Interface (TUI). 
With it you can look up useful information about many different types of drinks. All the data related to drinks comes from [The Cocktail DB](https://www.thecocktaildb.com/api.php).
<details>
  <summary>Features</summary>
  <ol>
    <li>Drink lookup by category</li>
    <li>Option to add drink to favorites list</li>
    <li>View previously browsed drinks</li>
    <li>List top 10 most looked-up drinks</li>
  </ol>
</details>

<p align="right">(<a href="#readme-top">back to top</a>)</p>



### Built With
* ![Dotnet](https://img.shields.io/badge/dotnet_10-purple?style=for-the-badge&logo=.NET)
* ![SQL-Server](https://img.shields.io/badge/SQLite-blue?style=for-the-badge&logo=SQLite)

<p align="right">(<a href="#readme-top">back to top</a>)</p>



<!-- GETTING STARTED -->
## Getting Started

### Prerequisites

* [SQLite](https://www.sqlite.org/download.html) 
* [.NET 10+](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

### Installation

1. Clone the repo
   ```sh
   git clone https://github.com/Kunikazu723/Drinks-TUI
   ```

2. Restore external dependencies
   ```sh
   dotnet restore
   ```
3. Run the app
   ```sh
   dotnet run
   ```
<p align="right">(<a href="#readme-top">back to top</a>)</p>

## Usage

At the main menu, the user should see all the available features.
From there they can: look up a drink by specifying its category, favorite a drink, browse between favorited drinks, display every drinks they saw and see the drinks they most look up.


<p align="right">(<a href="#readme-top">back to top</a>)</p>

## Architectural Choices

Most choices revolve around the User Interface since the database and data access is pretty standard. 

### User Interface

User Interface was built using [Spectre.Console Library][Spectre-url]. Tables, colors, prompts and all were built using this package, without it the project would take way longer to be finished or it wouldn't be as pleasant to the eyes. 

Instead of a procedural line by line user interface, I opted to make thing a little bit more dynamic by simulating screen changes (From menu to sub-menus instead of just writing below the sub-menu, the console is cleared and the sub-menu is displayed). This produces less cognitive overload from screen polution by displaying only what the user chooses to manage in a previous menu.

### Data Access Layer

All data related to user actions (favoriting and saving to history) is accessed through Data Access Objects before being passed down to the User Interface. By making use of DAOs, fixing an error or updating how data should be handled is easier since all of its access is clearly defined in specialized objects.

Access of data that must be limited or transformed is done with [Data Transfer Objects](https://en.wikipedia.org/wiki/Data_transfer_object).

The use of services in the application acts as a shield layer that protects the data access layer while also creating the possibility of more business logic before the data reaching the user and vice-versa.
### Database

The database has a very simple set up: 2 tables, the first to save drinks the user added to favorites and the second to log every drink the user looked up.
The popularity list (top 10 most viewed drinks) is created by using sqlite's aggregator function count, grouped by drink name.

<p align="right">(<a href="#readme-top">back to top</a>)</p>

## Reflection on the development experience

Although understanding what the async and await keywords meant and how they worked was a challenge by itself, the project was very familiar in terms of overall design, with the only difference being accessing an external API.

The greatest questions I face are related to dealing with the way the API's response objects are structured. I found myself fighting the shape until I gave up and manually mapped the response to a 'cleaner' format that is readable in my data access layers. 
I'm not sure if that's a common bump in the road while handling external apis responses but I found it to be just a little bit jarring. 

One thing I noticed is that I'm much quicker to solve previously challenging problems (setting up a database, mapping bad data to a cleaner form and sql syntax in general).

<!-- MARKDOWN LINKS & IMAGES -->
<!-- https://www.markdownguide.org/basic-syntax/#reference-style-links -->
[contributors-shield]: https://img.shields.io/github/contributors/Kunikazu723/CodeReviews.Console.Flashcards.svg?style=for-the-badge
[contributors-url]: https://github.com/Kunikazu723/CodeReviews.Console.Flashcards/graphs/contributors
[forks-shield]: https://img.shields.io/github/forks/Kunikazu723/CodeReviews.Console.Flashcards.svg?style=for-the-badge
[forks-url]: https://github.com/Kunikazu723/CodeReviews.Console.Flashcards/network/members
[stars-shield]: https://img.shields.io/github/stars/Kunikazu723/CodeReviews.Console.Flashcards.svg?style=for-the-badge
[stars-url]: https://github.com/Kunikazu723/CodeReviews.Console.Flashcards/stargazers
[issues-shield]: https://img.shields.io/github/issues/Kunikazu723/CodeReviews.Console.Flashcards.svg?style=for-the-badge
[issues-url]: https://github.com/Kunikazu723/CodeReviews.Console.Flashcards/issues
[license-shield]: https://img.shields.io/github/license/Kunikazu723/CodeReviews.Console.Flashcards.svg?style=for-the-badge
[license-url]: https://github.com/Kunikazu723/CodeReviews.Console.Flashcards/blob/master/LICENSE.txt
[linkedin-shield]: https://img.shields.io/badge/-LinkedIn-black.svg?style=for-the-badge&logo=linkedin&colorB=555
[linkedin-url]: https://linkedin.com/in/linkedin_username
[product-screenshot]: images/main-menu-screenshot.jpg
<!-- Shields.io badges. You can a comprehensive list with many more badges at: https://github.com/inttter/md-badges -->
[Next.js]: https://img.shields.io/badge/next.js-000000?style=for-the-badge&logo=nextdotjs&logoColor=white
[Next-url]: https://nextjs.org/
[React.js]: https://img.shields.io/badge/React-20232A?style=for-the-badge&logo=react&logoColor=61DAFB
[React-url]: https://reactjs.org/
[Vue.js]: https://img.shields.io/badge/Vue.js-35495E?style=for-the-badge&logo=vuedotjs&logoColor=4FC08D
[Vue-url]: https://vuejs.org/
[Angular.io]: https://img.shields.io/badge/Angular-DD0031?style=for-the-badge&logo=angular&logoColor=white
[Angular-url]: https://angular.io/
[Svelte.dev]: https://img.shields.io/badge/Svelte-4A4A55?style=for-the-badge&logo=svelte&logoColor=FF3E00
[Svelte-url]: https://svelte.dev/
[Laravel.com]: https://img.shields.io/badge/Laravel-FF2D20?style=for-the-badge&logo=laravel&logoColor=white
[Laravel-url]: https://laravel.com
[Bootstrap.com]: https://img.shields.io/badge/Bootstrap-563D7C?style=for-the-badge&logo=bootstrap&logoColor=white
[Bootstrap-url]: https://getbootstrap.com
[JQuery.com]: https://img.shields.io/badge/jQuery-0769AD?style=for-the-badge&logo=jquery&logoColor=white
[JQuery-url]: https://jquery.com 
[Spectre-url]: https://spectreconsole.net/