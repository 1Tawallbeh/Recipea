using Recipea.Models;

namespace Recipea.Data;

public static class AppData
{
    public static List<string> Categories = new()
    {
        "Breakfast", "Dinner", "Desserts", "Baking", "Salad", "Other"
    };

    public static List<string> Days = new() { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
    public static List<string> Meals = new() { "Breakfast", "Lunch", "Dinner" };

    public static List<Recipe> Recipes = new()
    {
        new Recipe
        {
            Id = 1, Name = "Chocolate Lava Cake", Category = "Desserts",
            Calories = 450, Rating = 5, Servings = 4, TimeMinutes = 30, IsFavorite = true,
            ImageUrl = "https://images.unsplash.com/photo-1673551490812-eaee2e9bf0ef?w=600&q=80",
            Ingredients = "170 g dark chocolate\n1/2 cup butter\n2 eggs\n2 egg yolks\n1/4 cup sugar\n2 tbsp flour",
            Instructions = "Preheat oven to 220°C.\nMelt chocolate and butter together.\nWhisk eggs, yolks and sugar.\nMix everything and add the flour.\nBake for 12-14 minutes."
        },
        new Recipe
        {
            Id = 2, Name = "Greek Salad", Category = "Salad",
            Calories = 180, Rating = 4, Servings = 2, TimeMinutes = 15,
            ImageUrl = "https://images.unsplash.com/photo-1769481614068-47cfb4d1f125?w=600&q=80",
            Ingredients = "2 tomatoes\n1 cucumber\n1/2 red onion\n100 g feta cheese\nOlives\nOlive oil",
            Instructions = "Chop the vegetables.\nAdd olives and feta on top.\nDrizzle with olive oil and serve."
        },
        new Recipe
        {
            Id = 3, Name = "Margherita Pizza", Category = "Dinner",
            Calories = 700, Rating = 5, Servings = 2, TimeMinutes = 40, IsFavorite = true,
            ImageUrl = "https://images.unsplash.com/photo-1574071318508-1cdbab80d002?w=600&q=80",
            Ingredients = "Pizza dough\nTomato sauce\nMozzarella\nFresh basil",
            Instructions = "Roll out the dough.\nSpread the tomato sauce.\nAdd mozzarella.\nBake at 250°C for 10 minutes.\nTop with basil."
        },
        new Recipe
        {
            Id = 4, Name = "Banana Pancakes", Category = "Breakfast",
            Calories = 350, Rating = 4, Servings = 2, TimeMinutes = 20,
            ImageUrl = "https://images.unsplash.com/photo-1528207776546-365bb710ee93?w=600&q=80",
            Ingredients = "1 banana\n1 cup flour\n1 egg\n1 cup milk\n1 tsp baking powder",
            Instructions = "Mash the banana.\nMix all ingredients.\nCook on a hot pan until golden on both sides."
        }
    };

    public static List<ShoppingItem> ShoppingList = new();

    public static List<MealPlanEntry> MealPlan = new();

    public static int NextRecipeId() => Recipes.Count == 0 ? 1 : Recipes.Max(r => r.Id) + 1;
    public static int NextShoppingId() => ShoppingList.Count == 0 ? 1 : ShoppingList.Max(s => s.Id) + 1;
}
