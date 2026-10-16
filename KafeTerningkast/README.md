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

### `GameCard.razor`
`GameCard.razor` is a reusable Blazor component which displays an individual game. It receives two parameters from 
`Games.razor`:

| Parameter       | Purpose                                                                                                                                                                      |
|-----------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `BoardGameCard` | The `BoardGame` object whose information should be displayed.                                                                                                                |
| `IsSelected`    | A boolean indicating whether the game was randomly selected. When `IsSelected` is true, the component applies the selected CSS class, giving the game its blue highlighting. |

It displays the game's name, minimum and maximum players, play time, category, rating and description.
`GameCard.razor` does not store the full collection, decide which games match the filters or generate random 
selections. Its responsibility is displaying one game only.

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

### Summary
| File               | Type                      | Main responsibility                            |
|--------------------|---------------------------|------------------------------------------------|
| Games.razor        | Blazor page/component     | Manages the game library and user interactions |
| GameCard.razor     | Reusable Blazor component | Displays an individual game                    | 
| BoardGame.cs       | C# model class            | Defines what information a board game contains |
| GameCollection.cs  | C# data class             | Stores the collection of board games           | 
| GameCard.razor.css | CSS stylesheet            | Controls the appearance of game cards          |

## Component Separation and Design Decisions
### Component Communication
`Games.razor` is a parent component that uses `@foreach` to create a card for each matching game. It passes 
`BoardGameCard` and `IsSelected` to the child component, `GameCard.razor`. `BoardGameCard` provides the information 
about one particular game and `IsSelected` tells the card whether it should use the blue highlighting.

`GameCard.razor` displays the game and applies highlighting to a game card when selected. It does not need to know how 
searching, filtering or random selection works. It only uses the values it receives.

### Reusability and Maintainability
In my application I have `GameCard` as its own component. This makes my application easier to reuse and maintain.

In my collection, I currently have 12 board games. If I wanted to change how the rating of a game appears on its card, 
I could change `GameCard.razor` once, and it would be applied to all 12 cards. This means it would not need 
to be rewritten for all of the different board games. 

I can use the same HTML for all of them and so this makes the same component and HTML structure reusable with the 
different game data.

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

## Known Limitations


## AI Usage and Reflection
