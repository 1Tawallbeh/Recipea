using System.ComponentModel.DataAnnotations;

namespace Recipea.Models;

public class CalculatorModel
{
    [Range(0, 10000, ErrorMessage = "0 - 10000")]
    public double Calories { get; set; }

    [Range(0, 10000, ErrorMessage = "0 - 10000")]
    public double Amount { get; set; } = 100;

    [Range(1, 50, ErrorMessage = "1 - 50")]
    public int Servings { get; set; } = 1;

    public double? TotalCalories { get; set; }
    public double? CaloriesPerServing { get; set; }
}
