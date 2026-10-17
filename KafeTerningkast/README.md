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

I have added an Add to/Remove from Game Night button so when customers click on it, it adds/removes the game, and it 
displays a confirmation message saying that the game has been added to/removed from their collection.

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
- Handles adding and removing selections through `GameNightState`

### `GameCard.razor`
`GameCard.razor` is a reusable Blazor component which displays an individual game, raises an event and provides 
navigation. It receives five parameters from `Games.razor`:

| Parameter               | Purpose                                                                                                                                                                      |
|-------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `BoardGameCard`         | The `BoardGame` object whose information should be displayed.                                                                                                                |
| `IsSelected`            | A boolean indicating whether the game was randomly selected. When `IsSelected` is true, the component applies the selected CSS class, giving the game its blue highlighting. |
| `OnAddToGameNight`      | Is an `EventCallback<BoardGame>` that sends the selected game to the parent.                                                                                                 |
| `IsInGameNight`         | A boolean indicating whether the game is in My Game Night.                                                                                                                   |
| `OnRemoveFromGameNight` | Is an `EventCallback<BoardGame>` that sends the selected game to the parent.                                                                                                 |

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
- Allows games to be added to and removed from My Game Night.

### `GameNightState.cs`
`GameNightState.cs` contains add/remove methods, duplicate prevention, totals and change notification.
- `BoardGames` allows other components to read the selected games without directly modifying the underlying list.
- `AddGame()` adds a board game to the collection if its ID is not already present.
- `RemoveGame()` removes a selected game using its ID.
- `ContainsGame()` checks whether a game is already selected.
- `BoardGameCount` returns the number of selected games. 
- `TotalPlayTime` uses `Sum()` to calculate the combined playing time.

The event updates the navigation menu after `AddGame()` or `RemoveGame()` has successfully changed the collection by 
having `Changed?.Invoke()` notify the subscribed components. Then `NavMenu.razor` receives the event and schedules 
`StateHasChanged`. This then updates the navigation count without refreshing the page.

`NavMenu.razor` uses `IDisposable` to unsubscribe from `Changed` when the component is removed. My `Changed` event only 
fires when a game is actually added or removed, not when someone attempts to add a duplicate.

### Navigation Components
#### `NavMenu.razor`
The purpose of `NavMenu.razor` is the navigation around the application. It contains links to Home, Game Library and 
My Game Night. Rather than using ordinary HTML links, it uses `NavLink` and it uses `NavLinkMatch.All` for Home so that 
it only highlights on the homepage. Using the active CSS class, it automatically highlights the active page.

It displays a live count and uses the `Changed` event `StateHasChanged` and `IDisposable`.

#### `GameNight.razor`
`GameNight.razor`'s purpose is the My Game Night page of the Blazor web application. It uses the route `/game-night` 
and it displays selected games, total count, total playtime and has removal buttons. 

#### `NotFound.razor`
The purpose of `NotFound.razor` is to handle any unknown pages. When an address does not match a route, it displays a 
Page Not Found message and provides a link back to the homepage. It is used for addresses such as `/games/abc`, which 
cannot match the integer ID route.

### Summary
| File               | Type                      | Main responsibility                                                                                                                      |
|--------------------|---------------------------|------------------------------------------------------------------------------------------------------------------------------------------|
| Games.razor        | Blazor page/component     | Manages the game library and user interactions                                                                                           |
| GameCard.razor     | Reusable Blazor component | Displays an individual game. Also provides navigation to game details and sends an event to the parent when Add to Game Night is clicked | 
| BoardGame.cs       | C# model class            | Defines what information a board game contains                                                                                           |
| GameCollection.cs  | C# data class             | Stores the collection of board games                                                                                                     | 
| GameCard.razor.css | CSS stylesheet            | Controls the appearance of game cards                                                                                                    |
| DiceRating.razor   | Reusable Blazor component | Displays ratings from 1–6 and notifies the parent of changes when editable.                                                              |
| GameDetails.razor  | Blazor page/component     | Displays an individual game's details and allows its rating to be changed.                                                               |
| NavMenu.razor      | Blazor layout component   | Provides navigation between the application's pages.                                                                                     |
| GameNight.razor    | Blazor page/component     | Selected games, count, total playtime and removal functionality.                                                                         |
| NotFound.razor     | Blazor page/component     | Displays a message and homepage link for unknown routes.                                                                                 |
| GameNightState.cs  | C# state class            | Add/remove methods, duplicate prevention, totals and change notification.                                                                |

## Component Separation and Design Decisions
### Component Communication
`Games.razor` is a parent component that uses `@foreach` to create a card for each matching game. It passes 
`BoardGameCard` and `IsSelected` to the child component, `GameCard.razor`. `BoardGameCard` provides the information 
about one particular game and `IsSelected` tells the card whether it should use the blue highlighting.

`GameCard.razor` displays the game and applies highlighting to a game card when selected. It does not need to know how 
searching, filtering or random selection works. It only uses the values it receives. The parent also adds or removes 
games through `GameNightState.cs`

`GameCard.razor` uses `EventCallback<BoardGame>` to send the selected game to its parent then the parent decides what 
happens when the event is received. `GameCard` sends the selected game to `Games.razor`, which handles the callback,
updates the shared state and displays a confirmation message. We do not want the card to manage the game-night 
collection itself as we like to keep responsibilities separate.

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

### Local State vs Application State
In my Blazor web application, I have `searchText` as a variable inside `Games.razor`. It stores the current search 
text entered by the customer. This information does not need to be stored in a shared service because only Game 
Library needs this information to filter games.

`GameNightState` stores the customer's selected games. Unlike with `searchText`, several components need access to 
the same selection. The game-night collection must remain available when navigating between pages. This is made 
possible by using a scoped service for those components, to access the shared collection. The scoped service also keeps
the selected games available within the same interactive session, rather than sharing them between all users.

### State-Sharing Approaches
Parameters and `EventCallback` work by having parents pass values to children, and then the children send 
events back. They're useful because they are simple and clear for direct parent-child communication. However, they can 
become complicated when passing information through several component levels.

For my Blazor web application, I used a scoped `GameNightState` service for the game-night collection. Scoped state 
service works by having multiple components access the same service using dependency injection. This is useful for this
application because `Games.razor`, `GameDetails.razor`, `GameNight.razor` and `NavMenu.razor` all need access to 
the selected games. Scoped state service keeps shared state in one place, survives navigation within the same circuit
and supports change notifications. One downside, however, is that it requires service registration and careful event 
subscription/unsubscription.

I am still using `EventCallback` between `GameCard` and `Games.razor`. It is just that different approaches are needed
for different responsibilities.

### Service Lifetime – Scoped vs Singleton
I registered `GameNightState` using `AddScoped`. The scoped service belongs to an interactive circuit when using Blazor 
Interactive Server rendering. Different users in the application should have their own selected games. A singleton 
service would share the same instance across users on the server. This would be unsuitable for personal game-night 
collections.

I tested the application using two browser tabs. Tab 1 contained a selected game and when I opened Tab 2, the game that 
was selected was not there. This is expected as normally separate tabs have separate Blazor circuits. I also tested 
navigating between pages in Tab 1, and then the selection remained available. The state however, is not permanently 
stored, so if a browser was refreshed, it may cause the collection to reset. 

### Responsive Design
In `Games.razor.css`, a CSS grid controls how the game cards are arranged. On mobile, the default layout displays one
column, and then on desktop the media query changes the grid to two columns at widths of 900px or greater. On wider 
screens, the existing responsive layout uses a sidebar and on narrower screens it uses a collapsible navigation menu.
I tested the application at approximately 375px and 1200px. This was to check that the layout and navigation were 
usable.

#### Responsive Layout Screenshots
**MOBILE:** 
The following images are at approximately 375px.
![Mobile game library image 1.png](MobileGameLibraryImage1.png) 
![Mobile game library image 2.png](MobileGameLibraryImage2.png)

**DESKTOP:**
The following image is at approximately 1200px.
![Desktop game library.png](DesktopGameLibrary.png)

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

### Task 3
| Test Case                        | Input                                              | Expected result                                                                                              | Actual result                                                        | Status |
|----------------------------------|----------------------------------------------------|--------------------------------------------------------------------------------------------------------------|----------------------------------------------------------------------|--------|
| Add game from library            | Add Root and check the navigation count increases  | Count increases by 1                                                                                         | Count increased by 1, Root displayed in My Game Night                | Pass   |
| Add/remove from details page     | Use the buttons on an individual game's page       | Game is added/removed. Button on the game's page changes what it displays based on outcome                   | Game successfully added/removed from My Game Night                   | Pass   |
| State survives navigation        | Add games, navigate between pages and return       | Games added to My Game Night, after navigating between pages game is still in My Game Night when returned to | Game still in My Game Night after navigating through other pages     | Pass   |
| Duplicate prevention             | Add Root, open its details and try to add it again | Count remains 1. Details page showed the game was already selected.                                          | Count remained 1. Details page showed the game was already selected. | Pass   |
| Remove final game                | Remove the only selected game                      | Count 0, total 0 minutes, empty message                                                                      | Count 0, total 0 minutes, empty message                              | Pass   |
| Total playtime                   | Add Root, Ticket to Ride and Hey, That's My Fish!  | 3 games, 140 minutes                                                                                         | 3 games, 140 minutes                                                 | Pass   |
| Live navigation count            | Add and remove games without refreshing            | Games are removed/added without refreshing, updates live                                                     | Count is updated live when games are added/removed                   | Pass   |
| Separate browser tabs            | Select a game in Tab 1, then open Tab 2            | Tab 2 has an independent collection. Only tab 1 has games in, not tab 2.                                     | Tab 1 retained the selected game, Tab 2 had an empty collection      | Pass   |
| Responsive layout                | Test Game Library at 375px and 1200px              | One column on mobile, two columns on desktop                                                                 | One column on mobile, two columns on desktop                         | Pass   |

## Known Limitations


## AI Usage and Reflection
