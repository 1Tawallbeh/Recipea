namespace Recipea.Models;

public class ShoppingItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Label { get; set; } = "Shopping";
    public bool IsBought { get; set; }
}
