# Arbeidskrav 2 - Kafe Terningkast

## Contents
- [Project Overview](#project-overview)
- [How to Build and Run](#how-to-build-and-run)
- [Pages and Components](#pages-and-components)
- [Component Separation and Design Decisions](#component-separation-and-design-decisions)
- [Testing](#testing)
- [Task 5 - Design Documentation](#task-5---design-documentation)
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
game's rating, so that they can give the game their own rating. The rating changes immediately on the page, and is 
saved in the API's in-memory collection. They survive navigating away and refreshing the browser, however, they do not 
survive restarting the API as I am not using a database. When games are viewed in the game library, they cannot be 
changed as that is Read Only. 

I have added an Add to/Remove from Game Night button so when customers click on it, it adds/removes the game, and it 
displays a confirmation message saying that the game has been added to/removed from their collection. I have also added 
admin functionality which allows an administrator to create, edit and delete games through the REST API. 

## How to Build and Run
Application uses .NET 10 so .NET 10 SDK must be installed to build the application.

1. Open JetBrains Rider.
2. Open the file by choosing Open/Open Project and open `Arbeidskrav_2_Kafe_Terningkast.sln`.
3. Build the solution in Rider by using Build -> Build Solution.
4. Start KafeTerningkast.Api on http://localhost:5218/.
5. Start KafeTerningkast Blazor application.
6. Open the Blazor application's browser URL and navigate to /games or /admin/games.

## Pages and Components
### `Games.razor`
`Games.razor` is a Blazor page/component which manages the overall game library and decides which games should be 
displayed. Its responsibilities include:
- Retrieves games through `GameApiClient`, while the API accesses the in-memory collection.
- Managing the search text and selected player count.
- Filtering games through `FilterGames()`.
- Displaying the number of matching results.
- Showing game cards using `@foreach`, or a message using `@if` when no games match.
- Handling the Roll the Dice button through `@onclick`.
- Remembering which game was randomly selected.
- `confirmationMessage` string field that stores the confirmation text.
- `HandleAddToGameNight` is a method that receives a `BoardGame` from `GameCard` and updates `confirmationMessage`.
- Handles adding and removing selections through `GameNightState`
- Uses `OnInitializedAsync()` to retrieve games and displays loading, error or empty states when appropriate.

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
`DiceRating.razor` never changes its own `Value` directly. Instead, it calls `ValueChanged`. 

### `GameDetails.razor`
`GameDetails.razor` is the page that customers visit when they want to see information about one particular board game.

Its responsibilities include:
- `@page "/games/{Id:int}"` – Defines the URL for an individual game. The `Id` must be an integer.
- `[Parameter] public int Id` – Receives the game's ID from the URL. 
- `OnParametersSetAsync()` – To retrieve game details when the route ID changes.
- `FirstOrDefault()` – Used when finding the next available game from the list of games returned by the API.
- `GameApi.GetGameByIdAsync(Id)` - Retrieves the selected game from the REST API.
- Game details – Displays the selected game's name, category, player numbers, playing time, description and rating. 
- `DiceRating` – Uses `Value` and `ValueChanged="HandleRatingChanged"` to save changes through the API.
- Missing games – If no game matches the ID, displays a Game Not Found message and a link to the library. 
- `NavigationManager` – Handles the Back to Game Library button by navigating to `/games`.
- Allows games to be added to and removed from My Game Night.
- Next Game button - finds the next available ID and allows navigation without reloading the browser.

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

### `GameApiClient.cs`
`GameApiClient.cs` handles communication with the REST API, including sending HTTP requests and receiving responses.
In terms of communication with the REST API, it uses `HttpClient`. It uses four HTTP methods:
1. GET
2. POST
3. PUT
4. DELETE

`GameApiClient` receives its `HttpClient` through dependency injection and uses `async`/`await` for API calls. 

Keeping HTTP requests in one place makes it easier as if there are changes, then they only need to be made in one place.
This makes it easier to maintain because the components focus on displaying information and handling user interactions, 
rather than managing HTTP requests.

### `AdminGames.razor`
`AdminGames.razor` handles the administration interface (creating, editing and deleting games). It uses `GameApiClient`
to retrieve games and send changes to the REST API. 

The user is able to enter game information such as its name, player numbers and rating. I use `EditForm` with data 
binding to enter and edit game information. 
The form checks that any required fields are completed and that the values which are entered are valid. It ensures that
maximum number of players cannot be lower than the minimum number of players, as well as ensuring that ratings are 
between 1 and 6. My API also validates incoming data, even if someone sends a request without using the form.

When the user clicks Edit, they have the ability to change the game's details. When the game is edited this way, the 
updated information is sent to the API using a PUT request. If a person has clicked edit, but then decides or sees 
that this is wrong, they  can click Cancel, which closes the editing form without saving the changes. 

My application displays a confirmation message when someone clicks Delete. Before deleting a game, the user must 
confirm the action. This helps to prevent accidental deletion. Any successful changes appear in the admin list 
without needing to manually refresh the browser. If a deleted game is in the current user's Game Night, 
then it is also removed from their selection, as they cannot have a game in Game Night if it is not in the Cafe's 
collection. If a person has clicked delete, but then decides or sees that this is wrong, they 
can click Cancel, which closes the deletion confirmation without deleting the game. 

If an API request fails, the page displays an error message instead of crashing.

### `KafeTerningkast.Api/Program.cs`
`KafeTerningkast.Api/Program.cs` defines the minimal REST API endpoints and uses `GameCollection` to store games
in memory. 

| HTTP Method | Endpoint           | Purpose            | Status Codes  |
|-------------|--------------------|--------------------|---------------|
| GET         | `/api/games`       | Retrieve all games | 200           |
| GET         | `/api/games/{id}`  | Retrieve one game  | 200, 404      |
| POST        | `/api/games`       | Create a game      | 201, 400      |
| PUT         | `/api/games/{id}`  | Update a game      | 204, 400, 404 |
| DELETE      | `/api/games/{id}`  | Delete a game      | 204, 404      | 

While the API is running, changes persist, however, when the API restarts they disappear. When it is started again,
it starts with the original 12 games from `GameCollection`.

### `KafeTerningkast.Shared`
`KafeTerningkast.Shared` contains models shared between the Blazor web application and API. 

Without a shared project, I might need to update the model separately in the Blazor application and the REST API.
With `KafeTerningkast.Shared`, I only need to update the model once. This makes maintenance easier because changes
only need to be made in one place.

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
| File                           | Type                      | Main responsibility                                                                                                                      |
|--------------------------------|---------------------------|------------------------------------------------------------------------------------------------------------------------------------------|
| Games.razor                    | Blazor page/component     | Manages the game library and user interactions                                                                                           |
| GameCard.razor                 | Reusable Blazor component | Displays an individual game. Also provides navigation to game details and sends an event to the parent when Add to Game Night is clicked | 
| BoardGame.cs                   | C# model class            | Defines what information a board game contains                                                                                           |
| GameCollection.cs              | C# data class             | Stores the collection of board games                                                                                                     | 
| GameCard.razor.css             | CSS stylesheet            | Controls the appearance of game cards                                                                                                    |
| DiceRating.razor               | Reusable Blazor component | Displays ratings from 1–6 and notifies the parent of changes when editable.                                                              |
| GameDetails.razor              | Blazor page/component     | Displays an individual game's details and allows its rating to be changed.                                                               |
| NavMenu.razor                  | Blazor layout component   | Provides navigation between the application's pages.                                                                                     |
| GameNight.razor                | Blazor page/component     | Selected games, count, total playtime and removal functionality.                                                                         |
| NotFound.razor                 | Blazor page/component     | Displays a message and homepage link for unknown routes.                                                                                 |
| GameNightState.cs              | C# state class            | Add/remove methods, duplicate prevention, totals and change notification.                                                                |
| GameApiClient.cs               | Service class             | Centralises HTTP communication with the REST API                                                                                         | 
| AdminGames.razor               | Blazor page               | Provides the interface for creating, editing and deleting games                                                                          |
| KafeTerningkast.Api/Program.cs | Minimal API               | Defines the REST API endpoints and handles requests                                                                                      |
| KafeTerningkast.Shared         | Class library             | Contains models shared between the Blazor application and API                                                                            |
| Home.razor                     | Blazor page               | Displays the application's homepage                                                                                                      |
| MainLayout.razor               | Layout component          | Provides the common layout and displays the active page through `@Body`                                                                  |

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
selected through `ValueChanged` to call `HandleRatingChanged()`. Then, through `GameApi.UpdateGameAsync()` the new 
rating is saved through the API. `DiceRating.razor` should not directly change its own parameter as the parent should 
be responsible for storing the current rating. `ValueChanged` allows the parent to receive the new rating and then 
update it, preventing the child and parent from having any conflicting values.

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

### Component Lifecycle
`Games.razor` uses `OnInitializedAsync()` because it retrieves the game collection when the library page is initialised. 
`OnInitializedAsync()` runs when a component is first initialised. It does not automatically run again just because a 
route parameter changes. 

`GameDetails.razor` uses `OnParametersSetAsync()` because Blazor can use the same component. `OnParametersSetAsync()` 
runs when the component receives its parameters, including when the ID changes. When someone is viewing `/games/1` but 
they click Next Game, wanting to go to `/games/2`, Blazor can reuse the existing `GameDetails.razor` component. 
`OnParametersSetAsync()` runs again because the `Id` parameter has changed. Then my application retrieves the new 
game's details from the API. Without retrieving the new details, the page could continue displaying the previous game.

### Rendering Mode
I chose Interactive Server rendering for my Blazor application because it allows users to interact with the application.
This includes clicking buttons, changing ratings and adding games to Game Night. 

With Interactive Server, C# runs on the server, including my component event handlers. The browser communicates with the 
server through a SignalR connection when users interact with the page. HTTP requests are sent, using `GameApiClient`, 
from the Blazor server to the REST API. This method of rendering works best for my project, as I do not need to set
up a separate WebAssembly frontend. 

One disadvantage of Interactive Server is that it relies on an active connection between the browser and server for 
users to interact with the application.

### Error Handling
In the components that communicate with the REST API, I use `try/catch` to handle API failures and display appropriate 
error messages.

| Situation                                                      | What the user sees                                     |
|----------------------------------------------------------------|--------------------------------------------------------|
| Games are still being retrieved                                | Loading message                                        |
| API is unavailable                                             | Error message                                          |
| API returns games, but none match the filters                  | No games found message                                 |
| A game ID does not exist, e.g. `/games/9999`                   | Game Not Found message with a link to the Game Library |
| An API request fails when creating, editing or deleting a game | Error message on the admin page                        |
| API returns an empty game collection                           | Empty collection message                               |

A failed rating update in `GameDetails.razor` displays an error and restores the previous rating. 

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

### Task 4
| Test Case                       | Input                                                     | Expected result                                          | Actual result                                                    | Status |
|---------------------------------|-----------------------------------------------------------|----------------------------------------------------------|------------------------------------------------------------------|--------|
| GET all games                   | Send GET request to `/api/games`                          | HTTP 200 and game collection returned                    | HTTP 200 and game collection returned                            | Pass   |
| GET existing game               | Send GET request to `/api/games/1`                        | HTTP 200 and correct game details                        | HTTP 200 and correct game details                                | Pass   |
| GET nonexistent game            | Send GET request to `/api/games/9999`                     | HTTP 404                                                 | HTTP 404 returned                                                | Pass   |
| POST invalid game               | Send POST request with invalid game information           | HTTP 400 and game not created                            | HTTP 400 returned and invalid game rejected                      | Pass   | 
| PUT existing game               | Update an existing game's information                     | HTTP 204 and game updated                                | HTTP 204 returned and updated details retrieved successfully     | Pass   |
| PUT invalid game                | Send PUT request with invalid information                 | HTTP 400 and changes rejected                            | HTTP 400 returned and invalid changes rejected                   | Pass   |
| PUT nonexistent game            | Send PUT request with a nonexistent game ID               | HTTP 404                                                 | HTTP 404 returned                                                | Pass   |
| DELETE existing game            | Send DELETE request for an existing game                  | HTTP 204 and game removed                                | HTTP 204 returned and game no longer available                   | Pass   |
| DELETE nonexistent game         | Send DELETE request for a nonexistent game                | HTTP 404                                                 | HTTP 404 returned                                                | Pass   |
| Load Game Library through API   | Start both applications and open `/games`                 | Games retrieved and displayed                            | Games loaded successfully from API                               | Pass   |
| API unavailable                 | Stop API and open Game Library                            | Error message displayed without crashing                 | Error message displayed                                          | Pass   |
| Create game in admin page       | Complete form with valid game details and save            | New game appears in admin list                           | Game created and displayed without manual refresh                | Pass   |
| Invalid admin form              | Enter invalid player numbers or rating                    | Validation messages displayed and invalid game not saved | Invalid information rejected and validation messages displayed   | Pass   |
| Edit game in admin page         | Change an existing game's details and save                | Game updated through API and changes displayed           | Changes saved and updated details displayed                      | Pass   |
| Cancel editing                  | Open Edit form, change details and click Cancel           | Changes not saved                                        | Edit cancelled without saving changes                            | Pass   |
| Cancel deletion                 | Click Delete and then Cancel                              | Game remains in collection                               | Deletion cancelled and game remained available                   | Pass   |
| Confirm deletion                | Click Delete and confirm                                  | Game removed from admin list                             | Game removed without manually refreshing                         | Pass   |
| Delete selected Game Night game | Add game to Game Night, then delete it in admin page      | Deleted game removed from current Game Night             | Game removed from Game Night and navigation count updated        | Pass   |
| Rating saved through API        | Change a rating, navigate away and return                 | Updated rating remains visible                           | Updated rating remained after navigation                         | Pass   |
| Rating after refresh            | Change a rating and refresh browser while API is running  | Updated rating remains saved                             | Updated rating still displayed                                   | Pass   |
| API restart                     | Change game data, stop and restart API                    | In-memory changes lost and original games restored       | Original 12 games restored when API restarted                    | Pass   |
| Next Game navigation            | Open game details and click Next Game                     | Navigate to next available game                          | Correct next game displayed                                      | Pass   |
| Next Game with ID gaps          | Delete a game and use Next Game navigation                | Skip missing ID and open next existing game              | Navigation skipped deleted ID successfully                       | Pass   |
| Missing game details            | Navigate to `/games/9999`                                 | Game Not Found message and return link                   | Game Not Found message and return link displayed                 | Pass   |
| POST valid game                 | Send POST request with valid game information             | HTTP 201 and new game created with an ID                 | HTTP 201 returned and game added to collection                   | Pass   |

### Task 5 – Automated Tests
I created a separate `KafeTerningkast.Tests` project using xUnit and bUnit to test the application's logic and 
Blazor components.

| Test                                                       | Purpose                                                                     | Result |
|------------------------------------------------------------|-----------------------------------------------------------------------------|--------|
| `AddGame_ShouldIncreaseCount`                              | Check that adding a game increases the Game Night count                     | Pass   |
| `AddGame_ShouldPreventDuplicates`                          | Check that the same game cannot be added twice                              | Pass   |
| `RemoveGame_ShouldDecreaseCount`                           | Check that removing a game decreases the count                              | Pass   |
| `BoardGame_MaxPlayersBelowMinPlayers_ShouldFailValidation` | Check that invalid player numbers are rejected                              | Pass   |
| `ClickingRating_ShouldInvokeValueChanged`                  | Check that DiceRating sends the correct selected value through ValueChanged | Pass   |

All five automated tests passed. The tests cover normal behaviour and edge cases, including duplicate prevention and invalid player numbers.

The tests can be run from Rider's Unit Tests window or with `dotnet test` from the solution directory.

## Task 5 - Design Documentation
### Page Overview
| Route             | Page component      | Purpose                       |
|-------------------|---------------------|-------------------------------|
| `/`               | `Home.razor`        | Homepage                      |
| `/games`          | `Games.razor`       | Browse and filter board games |
| `/games/{Id:int}` | `GameDetails.razor` | View individual game details  |
| `/game-night`     | `GameNight.razor`   | View selected games           |
| `/admin/games`    | `AdminGames.razor`  | Manage the game collection    |

### Component Tree
```mermaid
flowchart TB
    Games["Games.razor"]
    Card["GameCard.razor"]
    Details["GameDetails.razor"]
    Rating["DiceRating.razor"]
    Layout["MainLayout.razor"]
    Nav["NavMenu.razor"]
    Home["Home.razor"]
    Night["GameNight.razor"]
    Admin["AdminGames.razor"]
    Missing["NotFound.razor"]

    Games -->|"Parameters: BoardGameCard, IsSelected, IsInGameNight"| Card
    Card -.->|"Events: OnAddToGameNight, OnRemoveFromGameNight"| Games

    Details -->|"Parameters: Value, ReadOnly=false"| Rating
    Rating -.->|"Event: ValueChanged"| Details

    Card -->|"Parameters: Value, ReadOnly=true"| Rating

    Layout --> Nav
    Layout -->|"Page content (@Body)"| Home
    Layout --> Games
    Layout --> Details
    Layout --> Night
    Layout --> Admin
    Layout --> Missing

```
`MainLayout.razor` contains `NavMenu.razor` and displays the active page through `@Body`. The page components are not all 
displayed simultaneously.

### Data Flow – Add to Game Night
```mermaid
flowchart TB
    A["User clicks Add to Game Night"]
    B["GameCard.razor invokes EventCallback"]
    C["Games.razor handles the callback"]
    D["GameNightState.AddGame()"]
    E["Game is added if not already selected"]
    F["GameNightState invokes Changed event"]
    G["NavMenu.razor receives notification"]
    H["Navigation count updates"]
    I["Games.razor displays confirmation message"]
    
        A --> B --> C --> D --> E
        E --> F --> G --> H
        C --> I
```
- GameCard.razor uses EventCallback to notify Games.razor.
- GameNightState stores the selected games and notifies NavMenu.razor when the collection changes.
- The action updates the current user's session state, not the REST API.

### Design Decisions
#### Decision 1 – Sharing Game Night State
In my Blazor web application, several pages and the navigation menu need access to the same Game Night selection. 
One alternative for this which I considered is `EventCallback` with parameters. This passes the selected games 
between components. This works well for parent-child communication, but it becomes complicated when there are several 
unrelated pages which need the same data. A second alternative was Singleton. This makes the state accessible across
components, however, Singleton would share users' Game Night selections. Another alternative is to use a scoped 
state service. This would let components share a selection within the same Blazor circuit without sharing it with 
every user.

I chose `GameNightState` registered with `AddScoped()`. This was the approach I chose because several components need 
access to the same Game Night selection, but each user should have their own selection. However, it does require 
dependency injection and careful event subscription/unsubscription. The state is also not permanently stored because I
am keeping it in memory without persistent storage.

#### Decision 2 – Rendering Mode
My application needs interactive features such as buttons, changing ratings and adding games to Game Night. Therefore,
my application needs interactive rendering. 

Alternative 1 is Interactive Server. C# code runs on the server, with browser interactions communicated through 
SignalR. Alternative 2 is Interactive WebAssembly. C# code runs in the user's browser. I chose to use Interactive
Server in my application. This was because it fits my existing server-side application and does not require setting up 
a separate WebAssembly frontend. However, interactive features do depend on an active connection to the server, and the
server handles the component logic.

When someone clicks a rating button, the interaction is sent to the Blazor server, where my C# event handler runs. 
`GameApiClient` then communicates with the REST API. If I had used Interactive WebAssembly, the interactive C# code runs
in the browser, so API communication would originate instead from the browser.

#### Decision 3 – Data Storage
My Blazor web application needs somewhere to store the cafe's board game collection and the changes made through the
API. Alternative 1 is in-memory storage using `GameCollection`. Alternative 2 is permanent storage in a database such 
as SQL Server or SQLite. 

I chose in-memory storage because it is simpler to implement and meets the assignment's requirements. `GameCollection`
provides the original game data, while the API maintains the current collection in memory, including any changes made 
through CRUD operations. However, changes disappear when the API restarts, and the approach is not suitable for 
reliable permanent storage. 

### Maintainability and Future Changes
#### Example 1 – Adding a New Property
Adding a `Publisher` property would be relatively easy because `BoardGame.cs` is in `KafeTerningkast.Shared`, so I do 
not need separate model definitions for my Blazor application and REST API. However, although the model only needs 
updating once, several UI components and the original game data would still need changing. I would also be required to 
test that the new field displays and saves correctly.

Here are the files I would need to consider updating if I added a Publisher property:

| File                | What would change?                                     |
|---------------------|--------------------------------------------------------|
| `BoardGame.cs`      | Add the `Publisher` property once in the shared model. |
| `GameCard.razor`    | Display the publisher on each game card.               | 
| `GameDetails.razor` | Display the publisher on the individual game page.     |
| `AdminGames.razor`  | Add a field so staff can enter or edit the publisher.  |
| `GameCollection.cs` | Add publisher information to the original 12 games.    |

#### Example 2 – Replacing In-Memory Storage with a Database
Replacing the API's in-memory collection with a database such as SQLite or SQL Server would be relatively easy because
the Blazor components already use `GameApiClient`, so they could continue using the same REST API endpoints. This
means that keeping the frontend working would be easier. However, the API would need database connection logic, 
queries or Entity Framework Core, and possibly also database migrations. This could require a significant amount of 
work.

A benefit of using a database is that games and changes would survive an API restart. The CRUD operations would need 
to be tested again to confirm they work correctly with the database.

## Known Limitations
The admin page used in my Blazor web application does not currently require authentication, meaning anyone with access 
to the application can create, edit or delete games. This would not be the case in a real-world application. In a 
real-world application, authentication and authorisation would be needed to restrict the actions only to authorised 
staff. 

The changes to games are lost when the API restarts because I use in-memory storage. For a real-world application, a 
database might be more suitable if the changes would need to be saved.

My `GameNightState` is temporary and so selections are associated with the current Blazor circuit. They are not 
permanently stored. 

My Blazor frontend depends on the REST API being available and accessible to retrieve or modify games.

## AI Usage and Reflection
Throughout this assignment, I used ChatGPT as a learning and support tool. I used it to help me understand 
concepts, troubleshoot problems, review my code and improve my documentation. I wanted to understand the code and write 
it myself, so I used ChatGPT for guidance, explanations and feedback.

AI helped me understand different aspects of Blazor and C#, including `EventCallback`, component parameters, dependency
injection, scoped services, lifecycle methods, REST APIs and automated testing. When I was unsure how to approach 
something, I asked for explanations and examples so I could work through the problem myself. 

I also used AI when writing my README. It helped me organise my documentation and review my descriptions for technical 
accuracy. AI provided examples for the Mermaid diagrams and helped me compile the manual testing table from the tests
I had performed. 

For Task 5, I wrote and ran the xUnit and bUnit tests in Rider, and checked that they passed. One problem I encountered 
was using `Assert.False(false)` in a validation test. ChatGPT pointed out that this assertion would always pass, even if 
the validation was incorrect. I changed the test to check the actual result returned by `Validator.TryValidateObject()`.

I did not assume every AI suggestion was correct. I needed to check suggestions against my own implementation, make
adjustments where necessary and test the results. AI examples did not match the exact names or structure of my code. 

Using AI helped me understand unfamiliar concepts and made it easier to identify mistakes. However, I was still 
responsible for implementing the application, choosing my design approaches, testing the functionality and 
understanding the code I submitted. I found AI most useful when it explained why something worked rather than 
simply providing an answer.