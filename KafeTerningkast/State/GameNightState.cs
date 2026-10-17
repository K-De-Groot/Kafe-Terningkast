using KafeTerningkast.Shared.Models;

namespace KafeTerningkast.State;

public class GameNightState
{
    private List<BoardGame> boardGames = [];
    
    public IReadOnlyList<BoardGame> BoardGames => boardGames.AsReadOnly();

    public void AddGame(BoardGame boardGame)
    {
        if (!boardGames.Any(existingGame => existingGame.Id == boardGame.Id))
        {
            boardGames.Add(boardGame);
            Changed?.Invoke();
        }
    }
    
    public void RemoveGame(int id)
    {
        // Find and remove the game whose ID matches the supplied ID.
        var foundGame = boardGames.FirstOrDefault(game => game.Id == id);

        if (foundGame != null)
        {
            boardGames.Remove(foundGame);
            Changed?.Invoke();
        }
    }
    
    public bool ContainsGame(int id)
    {
        return boardGames.Any(existingGame => existingGame.Id == id);
    }
    
    public int BoardGameCount => boardGames.Count;
    
    public int TotalPlayTime => boardGames.Sum(game => game.PlayTimeMinutes);
    
    public event Action? Changed;

}