namespace KafeTerningkast.Tests;
using System.ComponentModel.DataAnnotations;
using KafeTerningkast.Shared.Models;

public class BoardGameValidationTests
{
    [Fact]
    public void BoardGame_MaxPlayersBelowMinPlayers_ShouldFailValidation()
    {
        // Arrange
        BoardGame boardGame = new BoardGame
        {
            Id = 1,
            Name = "Test Game",
            MinPlayers = 4,
            MaxPlayers = 2,
            PlayTimeMinutes = 30,
            Rating = 2,
            Category = "Strategy",
            Description = "Test description"
        };
        
        ValidationContext context = new ValidationContext(boardGame);
        List<ValidationResult> results = new List<ValidationResult>();

        // Act
        bool isValid = Validator.TryValidateObject(boardGame, context, results, true);

        // Assert
        Assert.False(isValid);
    }
}