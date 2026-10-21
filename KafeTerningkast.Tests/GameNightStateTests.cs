namespace KafeTerningkast.Tests;
using KafeTerningkast.State;
using KafeTerningkast.Shared.Models;

public class GameNightStateTests
{
    [Fact]
    public void AddGame_ShouldIncreaseCount()
    {
        // Arrange
        GameNightState gameNightState = new GameNightState();
        BoardGame boardGame = new BoardGame
        {
            Id = 1,
            Name = "Test Game"
        };

        // Act
        gameNightState.AddGame(boardGame);

        // Assert
        Assert.Equal(1, gameNightState.BoardGameCount);
    }

    [Fact]
    public void AddGame_ShouldPreventDuplicates()
    {
        // Arrange
        GameNightState gameNightState = new GameNightState();
        BoardGame boardGame = new BoardGame
        {
            Id = 1,
            Name = "Test Game"
        };
        
        // Act
        gameNightState.AddGame(boardGame);
        gameNightState.AddGame(boardGame);
        
        // Assert
        Assert.Equal(1, gameNightState.BoardGameCount);
    }
    
    [Fact]
    public void RemoveGame_ShouldDecreaseCount()
    {
        // Arrange
        GameNightState gameNightState = new GameNightState();
        BoardGame boardGame = new BoardGame
        {
            Id = 1,
            Name = "Test Game"
        };
        
        gameNightState.AddGame(boardGame);
        
        // Act
        gameNightState.RemoveGame(boardGame.Id);
        
        // Assert
        Assert.Equal(0, gameNightState.BoardGameCount);
    }
}