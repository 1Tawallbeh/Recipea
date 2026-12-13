using Microsoft.AspNetCore.Mvc;
using Recipea.Data;
using Recipea.Models;

namespace Recipea.Controllers;

public class ShoppingController : Controller
{
    public IActionResult Index()
    {
        return View(AppData.ShoppingList);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(string name, string label)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            AppData.ShoppingList.Add(new ShoppingItem
            {
                Id = AppData.NextShoppingId(),
                Name = name.Trim(),
                Label = label
            });
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddFromRecipe(int id)
    {
        var recipe = AppData.Recipes.FirstOrDefault(r => r.Id == id);
        if (recipe != null)
        {
            foreach (var ingredient in recipe.IngredientList)
            {
                AppData.ShoppingList.Add(new ShoppingItem
                {
                    Id = AppData.NextShoppingId(),
                    Name = ingredient,
                    Label = recipe.Name
                });
            }
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Toggle(int id)
    {
        var item = AppData.ShoppingList.FirstOrDefault(s => s.Id == id);
        if (item != null) item.IsBought = !item.IsBought;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        AppData.ShoppingList.RemoveAll(s => s.Id == id);
        return RedirectToAction(nameof(Index));
    }
}
