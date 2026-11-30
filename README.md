# Kafé Terningkast
A board game café web application built with C#, .NET 10,
Blazor and an ASP.NET Core Minimal REST API.

**Project type:** Academic project – Software Design  
**Completed:** October 2026  
**Institution:** Goxstad Akademiet

## Project Overview
Kafé Terningkast is a web application designed for a board
game café, allowing customers to browse available games,
discover games suitable for their group and plan a game night.

The application also includes an administration interface
for managing the café's board game collection through a
separate REST API.

The project focuses on component-based development, software
design, state management, API communication, validation
and automated testing.

## Technologies

| Technology               | Purpose                               |
|--------------------------|---------------------------------------|
| C#                       | Application logic                     |
| .NET 10                  | Application platform                  |
| Blazor                   | Interactive web interface             |
| ASP.NET Core Minimal API | REST API development                  |
| SignalR                  | Interactive Server communication      |
| HttpClient               | HTTP communication                    |
| HTML / CSS               | User interface and responsive layouts |
| xUnit                    | Automated testing                     |
| bUnit                    | Blazor component testing              |
| Git / GitHub             | Version control                       |

## Features
### Game Library
- Browse a collection of board games.
- Search for games by name using case-insensitive searching.
- Filter games according to the number of players.
- Randomly select a suitable game using Roll the Dice.
- View individual game details.
- Display game ratings on a scale from 1 to 6.
- Responsive layouts for desktop and mobile devices.

### Game Details
- Display detailed information about individual games.
- Update game ratings through the REST API.
- Navigate to the next available game.
- Add or remove games from My Game Night.
- Handle missing games and invalid routes.

### My Game Night
- Add and remove selected games.
- Prevent duplicate selections.
- Calculate the number of selected games.
- Calculate total estimated playtime.
- Automatically update the navigation menu.
- Maintain separate game-night selections within
  individual Blazor circuits.

### Administration
- Create, retrieve, update and delete board games.
- Validate user input on both the frontend and API.
- Confirm deletion before removing games.
- Cancel editing without saving changes.
- Display errors when API requests fail.
- Update the interface without manually refreshing the page.

## Application Screenshots
### Game Library
![Game Library](docs/screenshots/game-library.png)

### Game Details
![Game Details](docs/screenshots/game-details.png)

### My Game Night
![My Game Night](docs/screenshots/game-night.png)

### Administration
![Game Administration](docs/screenshots/admin-games.png)

### Responsive Mobile Layout

The game library adapts to smaller screen sizes using CSS Grid
and media queries.

| Mobile Game Library                                           | Mobile Navigation                                                            |
|---------------------------------------------------------------|------------------------------------------------------------------------------|
| ![Mobile game library](docs/screenshots/mobile-library-1.png) | ![Mobile navigation and game library](docs/screenshots/mobile-library-2.png) |

## Solution Architecture
The solution is divided into four projects to separate
the user interface, API, shared data models and testing.

| Project | Responsibility |
|---|---|
| `KafeTerningkast` | Blazor web application |
| `KafeTerningkast.Api` | ASP.NET Core Minimal REST API |
| `KafeTerningkast.Shared` | Shared data models |
| `KafeTerningkast.Tests` | Automated tests |

```mermaid
flowchart TD
    Browser["Web Browser"]
    Blazor["Blazor Interactive Server"]
    Components["Pages and Reusable Components"]
    State["Scoped GameNightState"]
    Client["GameApiClient"]
    API["ASP.NET Core Minimal API"]
    Data[("In-Memory Game Collection")]
    Shared["Shared Models"]
    Tests["xUnit and bUnit Tests"]

    Browser <-->|SignalR| Blazor
    Blazor --> Components
    Components --> State
    Components --> Client
    Client <-->|HTTP / JSON| API
    API --> Data
    Blazor --> Shared
    API --> Shared
    Tests -.-> Components
    Tests -.-> State
    Tests -.-> Shared
```

## REST API
The API manages the board game collection using standard
HTTP methods and status codes.

| Method | Endpoint | Purpose | Status Codes |
|---|---|---|---|
| GET | `/api/games` | Retrieve all games | 200 |
| GET | `/api/games/{id}` | Retrieve a game | 200, 404 |
| POST | `/api/games` | Create a game | 201, 400 |
| PUT | `/api/games/{id}` | Update a game | 204, 400, 404 |
| DELETE | `/api/games/{id}` | Delete a game | 204, 404 |

The API validates incoming data independently of frontend
validation.

The game collection is stored in memory and is initialised
with 12 board games.

Changes remain available while the API is running but
are reset when the API restarts.

## Technical Design Decisions
### Reusable Components
The application uses reusable Blazor components, including
`GameCard.razor` and `DiceRating.razor`.

Component parameters and EventCallback are used to
communicate between parent and child components.

This separates presentation from application logic and
reduces duplication.

### State Management
`GameNightState` is registered as a scoped service using
dependency injection.

This allows multiple components to access the same game-night
selection within an interactive Blazor circuit without
sharing selections across all users.

Change notifications update subscribed components, including
the navigation menu.

Event subscriptions are removed when components are disposed.

### API Communication
`GameApiClient` centralises communication with the REST API.

The service uses dependency-injected HttpClient and
asynchronous programming with async/await.

Keeping HTTP communication separate allows UI components
to focus on presentation and user interaction.

### Shared Models
The BoardGame model is stored in `KafeTerningkast.Shared`
and referenced by both the Blazor application and API.

This avoids maintaining duplicate model definitions.

### Validation and Error Handling
The application includes frontend form validation and
server-side validation.

Examples include:

- Required game information.
- Valid minimum and maximum player numbers.
- Ratings between 1 and 6.
- Handling missing games.
- Handling unavailable API services.
- Restoring the previous rating when an update fails.

### Responsive Design
The game library uses CSS Grid and media queries to
display one column on smaller screens and two columns
on screens at least 900px wide.

Component-specific styling is implemented using Blazor
CSS isolation.

## Testing
### Automated Testing
The separate `KafeTerningkast.Tests` project uses xUnit
and bUnit to test application logic and Blazor components.

| Test | Purpose |
|---|---|
| AddGame_ShouldIncreaseCount | Verify selection count |
| AddGame_ShouldPreventDuplicates | Prevent duplicate selections |
| RemoveGame_ShouldDecreaseCount | Verify removal behaviour |
| BoardGame_MaxPlayersBelowMinPlayers_ShouldFailValidation | Validate player numbers |
| ClickingRating_ShouldInvokeValueChanged | Verify component event handling |

All five automated tests passed when the solution was
built and tested on 30 November 2026.

### Latest Test Results

| Result      | Count |
|-------------|-------|
| Total tests | 5     |
| Passed      | 5     |
| Failed      | 0     |
| Skipped     | 0     |

Run the tests from the solution directory:

```bash
dotnet test
```

### Manual Testing
Manual testing was performed for:

- Game searching and filtering.
- Random game selection.
- Routing and navigation.
- Game-night state management.
- Responsive layouts.
- REST API requests and HTTP status codes.
- CRUD operations.
- Validation and error handling.

HTTP requests used during API testing are available in
`KafeTerningkast.Api/ApiTests.http`.


## Installation and Setup

### Prerequisites

- .NET 10 SDK (verified using SDK 10.0.201)
- Git
- A web browser
- JetBrains Rider, Visual Studio or another suitable IDE (optional)

### 1. Clone the Repository

```bash
git clone https://github.com/K-De-Groot/Kafe-Terningkast.git
cd Kafe-Terningkast
```

### 2. Build the Solution

```bash
dotnet restore
dotnet build
```

### 3. Start the REST API

Open a terminal in the solution directory:

```bash
dotnet run --project KafeTerningkast.Api --launch-profile http
```

The API will be available at:

http://localhost:5218

### 4. Start the Blazor Application

Open a second terminal in the solution directory:

```bash
dotnet run --project KafeTerningkast --launch-profile http
```

Open the following URL in your browser:

http://localhost:5096

Both projects must be running for API-dependent functionality
to work.

### 5. Run Automated Tests

From the solution directory:

```bash
dotnet test
```

### Application Routes

| Route          | Purpose                 |
|----------------|-------------------------|
| `/`            | Homepage                |
| `/games`       | Game library            |
| `/games/{id}`  | Individual game details |
| `/game-night`  | Selected games          |
| `/admin/games` | Game administration     |

## Known Limitations
This application was developed as an academic project
and is not intended for production use.

- The API uses in-memory storage rather than a database.
- Changes to the game collection are lost when the API restarts.
- Game-night selections are temporary and associated with
  the current Blazor circuit.
- Authentication and authorisation are not implemented.
- Administration functionality is accessible without
  authentication.
- API-dependent functionality requires the REST API
  to be running.

## Potential Future Improvements
- Introduce persistent storage using a relational database.
- Implement authentication and role-based authorisation.
- Improve visual styling and accessibility.
- Expand automated testing and API integration testing.
- Introduce persistent user-specific game-night collections.

## Development Documentation
Further information about the project's design decisions,
component architecture, manual testing and AI usage reflection
is available in the original coursework documentation.

[View detailed development documentation](docs/development-documentation.md)

AI was used as a learning and support tool for conceptual
explanations, debugging, code review and documentation.


## Author
**Kalisha De Groot**

Backend Programming Student at Goxstad Akademiet (2025–2027).

- [GitHub](https://github.com/K-De-Groot)
- [LinkedIn](https://www.linkedin.com/in/kalisha-de-groot-a450861a9/)