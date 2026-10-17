using KafeTerningkast.Shared.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<GameCollection>();
var app = builder.Build();

app.MapGet("/api/games", (GameCollection boardGames) => boardGames.BoardGames);


app.Run();