namespace KafeTerningkast.Shared.Models;
using System.ComponentModel.DataAnnotations;

public class BoardGame : IValidatableObject
{
    public int Id { get; set; }
    [Required] public string Name { get; set; } = "";
    [Range(1, int.MaxValue)] public int MinPlayers { get; set; }
    [Range(1, int.MaxValue)] public int MaxPlayers { get; set; }
    [Range(1, int.MaxValue)] public int PlayTimeMinutes { get; set; }
    public string Category { get; set; } = "";
    [Range(1, 6)] public int Rating { get; set; } // dice roll 1-6
    public string Description { get; set; } = "";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (MaxPlayers < MinPlayers)
        {
            yield return new ValidationResult(
                "Maximum players cannot be lower than minimum players.",
                new[] { nameof(MaxPlayers) });
        }
    }
}