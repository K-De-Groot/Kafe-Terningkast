# Arbeidskrav 2 - Kafe Terningkast

## Contents
- [Project Overview](#project-overview)
- [How to Build and Run](#how-to-build-and-run)
- [Pages and Components](#pages-and-components)
- [Component Separation and Design Decisions](#component-separation-and-design-decisions)
- [Testing](#testing)
- [Known Limitations](#known-limitations)
- [AI Usage and Reflection](#ai-usage-and-reflection)

## Project Overview
Kafe Terningkast is a board game cafe. This application is designed to show the cafe staff and the customers which 
games are available to play. This means customers can browse the cafe's board game collection. It gives details about 
the different games such as play time and minimum and maximum player numbers. 

Customers are also able to randomly select a game using the Roll the Dice button, if they cannot decide what to play. 
They can also search for games by name and filter games by number of players.

I have implemented individual game pages in my Blazor web application. This means that customers can click on View
Game in the Game Library and be taken to the page with the individual game's details. Customers from here can change a 
game's rating, so that they can give the game their own rating. The rating changes immediately on the page, but it 
is not saved permanently yet. When games are viewed in the game library, they cannot be changed as that is Read Only. 

I have added an Add to Game Night button so when customers click on it, it displays a confirmation message saying that 
the game has been added to their collection, but does not add the game to the collection yet.

## How to Build and Run
Application uses .NET 10 so .NET 10 SDK must be installed to build the application.

1. Open JetBrains Rider.
2. Open the file by choosing Open/Open Project and open `Arbeidskrav_2_Kafe_Terningkast.csproj`.
3. Build the solution in Rider by using Build -> Build Solution.
4. Next, press the green Run button, then wait for the Blazor web app to open. 
5. Once the application is open in the browser, navigate to /games if not already there.

## Pages and Components
### `Games.razor`
`Games.razor` is a Blazor page/component which manages the overall game library and decides which games should be 
displayed. Its responsibilities include:
- Retrieving games from `GameCollection`, which stores the games in an in-memory list, not a database or API.
- Managing the search text and selected player count.
- Filtering games through `FilterGames()`.
- Displaying the number of matching results.
- Showing game cards using `@foreach`, or a message using `@if` when no games match.
- Handling the Roll the Dice button through `@onclick`.
- Remembering which game was randomly selected.
- `confirmationMessage` string field that stores the confirmation text.
- `HandleAddToGameNight` is a method that receives a `BoardGame` from `GameCard` and updates `confirmationMessage`.

### `GameCard.razor`
`GameCard.razor` is a reusable Blazor component which displays an individual game, raises an event and provides 
navigation. It receives three parameters from `Games.razor`:

| Parameter          | Purpose                                                                                                                                                                      |
|--------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `BoardGameCard`    | The `BoardGame` object whose information should be displayed.                                                                                                                |
| `IsSelected`       | A boolean indicating whether the game was randomly selected. When `IsSelected` is true, the component applies the selected CSS class, giving the game its blue highlighting. |
| `OnAddToGameNight` | Is an `EventCallback<BoardGame>` that sends the selected game to the parent.                                                                                                 |

It displays the game's name, minimum and maximum players, play time, category, rating and description.
`GameCard.razor` does not store the full collection, decide which games match the filters or generate random 
selections. 

I have created a View Game link that takes the customer to the individual game page so they can view the specific 
game's details. Customers are able to view the dice rating for the game, but they cannot change it. 

### `BoardGame.cs`
`BoardGame.cs` is a C# model class that defines the structure of a board game. Each game has these properties:
- `Id`
- `Name`
- `MinPlayers`
- `MaxPlayers`
- `PlayTimeMinutes`
- `Category`
- `Rating`
- `Description`

Using a model lets me represent every game consistently using the same set of properties.

### `GameCollection.cs`
`GameCollection.cs` is a C# data class which stores the collection of 12 board games in a list. It provides access to
the list through the `BoardGames` property. The list is kept outside `Games.razor`, as required by the assignment.

By having the game data separate from the UI, it is easier to update the collection without mixing data definitions 
into the page markup.

### `GameCard.razor.css`
`GameCard.razor.css` is a CSS stylesheet which controls the appearance of the game cards.
- `.game` provides the standard card appearance.
- `.selected` adds the blue border and background when `IsSelected` is true.

Separating the styling from the component markup makes the visual changes easier without modifying the filtering or 
selection logic.

The stylesheet is associated with `GameCard.razor` automatically because I am using `GameCard.razor.css`. This is known
as CSS isolation, and helps keep component-specific styles separate. 

### `DiceRating.razor`
`DiceRating.razor` allows customers to see the rating of a game by using a rating scale with six numbered buttons. 
It consists of 3 parameters:

| Parameter    | Type                | Purpose                                           |
|--------------|---------------------|---------------------------------------------------| 
| Value        | int                 | The current rating, from 1–6                      |
| ValueChanged | EventCallback<int>  | Notifies the parent when a new rating is selected |
| ReadOnly     | bool                | Prevents users from changing a rating             |

I have `EventCallback<int>` which sends the newly selected rating number (1-6) to the parent through `ValueChanged`.
`DiceRating.razor` never changes its own `Value` directly. Instead, it calls `ValueChanged`. This allows the parent
to update the value through `@bind-Value`.

### `GameDetails.razor`
`GameDetails.razor` is the page that customers visit when they want to see information about one particular board game.
Its responsibilities include:
- `@page "/games/{Id:int}"` – Defines the URL for an individual game. The `Id` must be an integer.
- `[Parameter] public int Id` – Receives the game's ID from the URL. 
- `OnParametersSet()` – Looks for the matching game when the page receives its parameters. 
- `FirstOrDefault()` – Searches `GameCollection` for a game with the matching ID. 
- Game details – Displays the selected game's name, category, player numbers, playing time, description and rating. 
- `DiceRating` with `@bind-Value` – Lets customers change the game's rating and immediately see the updated selection. 
- Missing games – If no game matches the ID, displays a Game Not Found message and a link to the library. 
- `NavigationManager` – Handles the Back to Game Library button by navigating to `/games`.

### Navigation Components
#### `NavMenu.razor`
The purpose of `NavMenu.razor` is the navigation around the application. It contains links to Home, Game Library and 
My Game Night. Rather than using ordinary HTML links, it uses `NavLink` and it uses `NavLinkMatch.All` for Home so that 
it only highlights on the homepage. Using the active CSS class, it automatically highlights the active page.

#### `GameNight.razor`
`GameNight.razor`'s purpose is the My Game Night page of the Blazor web application. It uses the route `/game-night` 
and it currently displays the My Game Night heading. It acts as a placeholder until the functionality is implemented in 
task 3. 

#### `NotFound.razor`
The purpose of `NotFound.razor` is to handle any unknown pages. When an address does not match a route, it displays a 
Page Not Found message and provides a link back to the homepage. It is used for addresses such as `/games/abc`, which 
cannot match the integer ID route.

### Summary
| File               | Type                      | Main responsibility                                                                                                                       |
|--------------------|---------------------------|-------------------------------------------------------------------------------------------------------------------------------------------|
| Games.razor        | Blazor page/component     | Manages the game library and user interactions                                                                                            |
| GameCard.razor     | Reusable Blazor component | Displays an individual game. Also provides navigation to game details and sends an event to the parent when Add to Game Night is clicked  | 
| BoardGame.cs       | C# model class            | Defines what information a board game contains                                                                                            |
| GameCollection.cs  | C# data class             | Stores the collection of board games                                                                                                      | 
| GameCard.razor.css | CSS stylesheet            | Controls the appearance of game cards                                                                                                     |
| DiceRating.razor   | Reusable Blazor component | Displays ratings from 1–6 and notifies the parent of changes when editable.                                                               |
| GameDetails.razor  | Blazor page/component     | Displays an individual game's details and allows its rating to be changed.                                                                |
| NavMenu.razor      | Blazor layout component   | Provides navigation between the application's pages.                                                                                      |
| GameNight.razor    | Blazor page/component     | Placeholder for the My Game Night functionality.                                                                                          |
| NotFound.razor     | Blazor page/component     | Displays a message and homepage link for unknown routes.                                                                                  |


## Component Separation and Design Decisions
### Component Communication
`Games.razor` is a parent component that uses `@foreach` to create a card for each matching game. It passes 
`BoardGameCard` and `IsSelected` to the child component, `GameCard.razor`. `BoardGameCard` provides the information 
about one particular game and `IsSelected` tells the card whether it should use the blue highlighting.

`GameCard.razor` displays the game and applies highlighting to a game card when selected. It does not need to know how 
searching, filtering or random selection works. It only uses the values it receives.

`GameCard.razor` uses `EventCallback<BoardGame>` to send the selected game to its parent then the parent decides what 
happens when the event is received. `GameCard` sends the selected game to `Games.razor`, which currently displays a 
confirmation message. We do not want the card to manage the game-night collection itself as we like to keep 
responsibilities separate.

`DiceRating.razor` receives the current rating through `Value`. When a customer clicks a rating, it sends the new number 
selected through `ValueChanged`. Then, through `@bind-Value` the parent updates the rating. `DiceRating.razor` should 
not directly change its own parameter as the parent should be responsible for storing the current rating. `ValueChanged`
allows the parent to receive the new rating and then update it, preventing the child and parent from having any 
conflicting values.

### Reusability and Maintainability
In my application I have `GameCard` as its own component. This makes my application easier to reuse and maintain.
This component can display all 12 games, and it uses `BoardGameCard` to provide information for each individual game. 
Changes to the card layout can be made in one component instead of having to make changes in 12 separate places.
I can use the same HTML for all of them and so this makes the same component and HTML structure reusable with the 
different game data.

In `GameCard.razor` and `GameDetails.razor`, I use the same `DiceRating` component. In `GameCard.razor`, the component
is read-only, however, in `GameDetails.razor`, customers are able to change the rating. When I want to update the 
appearance of the rating buttons, I only need to change/update `DiceRating.razor`.

Each component in my Blazor web application has its own responsibility. If I wanted to make changes to how ratings
are displayed, then I do not need to change the game's searching, filtering or random selection logic. This means 
that my application is easier to maintain.

### Routing Design
For individual games, I chose the integer-constrained route. `/games/{Id:int}` expects a game ID that is an integer. In 
my application, the `BoardGame` model uses an integer for the `Id` property. 

`/games/1` matches the route and displays the corresponding game. `/games/9999` matches the route because 9999 is an
integer, but no game exists with that ID so no game is displayed and the Game Not Found message is displayed instead. 
However, `/games/abc` does not match the route because `abc` is not an integer, and so the Page Not Found page is 
displayed.

The route constraint prevents any invalid ID formats from being passed to `GameDetails.razor`.

## Testing
### Task 1 
| Test Case                     | Input                                                | Expected result                                                                                      | Actual result                                                     | Status |
|-------------------------------|------------------------------------------------------|------------------------------------------------------------------------------------------------------|-------------------------------------------------------------------|--------|
| Lowercase search              | `root`                                               | Root displayed                                                                                       | Root displayed                                                    | Pass   |
| Uppercase search              | `ROOT`                                               | Root displayed                                                                                       | Root displayed                                                    | Pass   |
| Nonexistent game              | `oh my pigeons`                                      | 0 results and a message                                                                              | Games found: 0 and No games found.                                | Pass   |
| Below Minimum Player Count    | Search root, select 1 player                         | Root not displayed                                                                                   | Games found: 0 and No games found.                                | Pass   |
| Exact Minimum Player Count    | Search root, select 2 players                        | Root displayed                                                                                       | Root displayed                                                    | Pass   |
| Exact Maximum Player Count    | Search root, select 4 players                        | Root displayed                                                                                       | Root displayed                                                    | Pass   |
| Above Maximum Player Count    | Search root, select 5 players                        | Root not displayed                                                                                   | Games found: 0 and No games found.                                | Pass   |
| Random Selection – No Results | Search `oh my pigeons`, click Roll the Dice          | No crash or error                                                                                    | No crash or error                                                 | Pass   |
| Random Game Highlighting      | All Players, click Roll the Dice several times       | Different games can be randomly highlighted and one game highlighted at a time. Selection can change | Highlight moved between different games, with only 1 highlighted  | Pass   |
| Random Selection with Filters | Search `root`, select 4 players, click Roll the Dice | Root highlighted                                                                                     | Root highlighted                                                  | Pass   |
| Clearing Filters              | Clear search field and select All Players            | All 12 games displayed                                                                               | All 12 games displayed, Games found: 12                           | Pass   |

### Task 2
| Test Case                             | Input                                                 | Expected result                                          | Actual result                                                                                    | Status |
|---------------------------------------|-------------------------------------------------------|----------------------------------------------------------|--------------------------------------------------------------------------------------------------|--------|
| Open `/games/1`                       | Navigate to `/games/1`                                | Successful navigation                                    | Details page displayed the correct game's name, player numbers, category, description and rating | Pass   |
| Open `/games/9999`                    | Navigate to `/games/9999`                             | Game not found and return link appears                   | Game not found is displayed and a link to the game library appears                               | Pass   |
| Open `/games/abc`                     | Navigate to `/games/abc`                              | Custom Page Not Found and Home link appear               | Page Not Found appears with a return link to Home page                                           | Pass   |
| Open an unknown URL                   | Navigate to `/something-random`                       | Custom Page Not Found and Home link appear               | Page Not Found appears with a return link to Home page                                           | Pass   |
| Select DiceRating values 1 and 6      | Open a game details page and click rating 1, then 6   | The selected rating should update immediately            | The new rating is highlighted, and the old one is no longer highlighted                          | Pass   |
| Click a read-only DiceRating          | Try clicking rating buttons in Game Library           | The rating should remain unchanged                       | The rating remains unchanged and so the original rating is highlighted                           | Pass   |
| Pass DiceRating values 0 and 7        | Temporarily pass Value="0" and then Value="7"         | No rating button should be highlighted                   | No button is highlighted                                                                         | Pass   |
| Add to Game Night confirmation        | Click Add to Game Night on one game, then another     | A confirmation appears containing the selected game's name | Message appeared and changed to the second game's name when the second game was selected         | Pass   |
| Open different games from their cards | Click View Game on two different cards                | Each link opens the correct individual game page         | The URL and displayed game details changed correctly                                             | Pass   |
| Navigation menu and active links      | Navigate between Home, Game Library and My Game Night | The selected page opens and its menu link is highlighted | All links worked and the active page highlighting followed the page                              | Pass   |
| NavigationManager back button         | Open `/games/1` and click Back to Game Library        | Return to `/games`                                       | Game library opened successfully                                                                 | Pass   |

## Known Limitations


mention that ratings aren't permanently saved and Add to Game Night currently only displays a confirmation.
Both will be developed further in later tasks.

## AI Usage and Reflection
