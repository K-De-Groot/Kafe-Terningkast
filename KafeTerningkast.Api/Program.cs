using KafeTerningkast.Shared.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<GameCollection>();
var app = builder.Build();

app.MapGet("/api/games", (GameCollection boardGames) => boardGames.BoardGames);     // Returns all games as JSON

app.MapGet("/api/games/{id:int}", (GameCollection boardGames, int id) =>
{
    var game = boardGames.BoardGames.FirstOrDefault(game => game.Id == id);

    if (game == null)
    {
        return Results.NotFound();
    }
    
    return Results.Ok(game);
});

app.MapPost("/api/games", (GameCollection games, BoardGame newBoardGame) =>
{
    int newId;
    
    if (games.BoardGames.Count == 0)
    {
        newId = 1;
    }
    else
    {
        newId = games.BoardGames.Max(game => game.Id) + 1;
    }
    
    newBoardGame.Id = newId;
    games.BoardGames.Add(newBoardGame);
    
    return Results.Created($"/api/games/{newId}", newBoardGame);
});

app.Run();