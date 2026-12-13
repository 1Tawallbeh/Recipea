using System.ComponentModel.DataAnnotations;

namespace Recipea.Models;

public class Recipe
{
    public int Id { get; set; }

    [Required(ErrorMessage = "*")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "*")]
    public string Category { get; set; } = "";

    [Range(0, 5000, ErrorMessage = "0 - 5000")]
    public int Calories { get; set; }

    [Range(1, 5, ErrorMessage = "1 - 5")]
    public int Rating { get; set; } = 3;

    [Range(1, 50, ErrorMessage = "1 - 50")]
    public int Servings { get; set; } = 1;

    public int TimeMinutes { get; set; }

    public string? ImageUrl { get; set; }

    [Required(ErrorMessage = "*")]
    public string Ingredients { get; set; } = "";

    [Required(ErrorMessage = "*")]
    public string Instructions { get; set; } = "";

    public bool IsFavorite { get; set; }

    public List<string> IngredientList => SplitLines(Ingredients);
    public List<string> StepList => SplitLines(Instructions);

    private static List<string> SplitLines(string text) =>
        text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
}
