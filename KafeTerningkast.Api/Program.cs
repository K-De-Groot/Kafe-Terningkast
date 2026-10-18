using KafeTerningkast.Shared.Models;
using System.ComponentModel.DataAnnotations;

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
    var errors = new List<ValidationResult>();

    bool isValid = Validator.TryValidateObject(
        newBoardGame,
        new ValidationContext(newBoardGame),
        errors,
        validateAllProperties: true
    );

    if (!isValid)
    {
        return Results.BadRequest(errors);
    }
    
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

app.MapPut("/api/games/{id:int}", (GameCollection games, int id, BoardGame newBoardGame) =>
    {
        var game = games.BoardGames.FirstOrDefault(game => game.Id == id);
        
        if (game == null)
        {
            return Results.NotFound();
        }
        
        var errors = new List<ValidationResult>();

        bool isValid = Validator.TryValidateObject(
            newBoardGame,
            new ValidationContext(newBoardGame),
            errors,
            validateAllProperties: true
        );

        if (!isValid)
        {
            return Results.BadRequest(errors);
        }
        
        game.Name = newBoardGame.Name;
        game.MinPlayers = newBoardGame.MinPlayers;
        game.MaxPlayers = newBoardGame.MaxPlayers;
        game.PlayTimeMinutes = newBoardGame.PlayTimeMinutes;
        game.Category = newBoardGame.Category;
        game.Rating = newBoardGame.Rating;
        game.Description = newBoardGame.Description;

        return Results.NoContent();
    });

app.MapDelete("/api/games/{id:int}", (GameCollection games, int id) =>
{
    var game = games.BoardGames.FirstOrDefault(game => game.Id == id);

    if (game == null)
    {
        return Results.NotFound();
    }

    games.BoardGames.Remove(game);

    return Results.NoContent();
});

app.Run();