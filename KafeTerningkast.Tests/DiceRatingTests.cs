using Bunit;
using KafeTerningkast.Components;

namespace KafeTerningkast.Tests;

public class DiceRatingTests : BunitContext
{
    [Fact]
    public void ClickingRating_ShouldInvokeValueChanged()
    {
        // Arrange
        int? receivedRating = null;
        
        var component = Render<DiceRating>(parameters => parameters
                .Add(p => p.Value, 2)
                .Add(p => p.ReadOnly, false)
                .Add(p => p.ValueChanged, (int value) => receivedRating = value)
        );

        // Act
        component.FindAll("button")[3].Click();

        // Assert
        Assert.Equal(4, receivedRating);
    }
}