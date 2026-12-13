using Microsoft.AspNetCore.Mvc;
using Recipea.Data;
using Recipea.Models;

namespace Recipea.Controllers;

public class RecipesController : Controller
{
    public IActionResult Index(string? search, string? category)
    {
        var recipes = AppData.Recipes.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            recipes = recipes.Where(r =>
                r.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                r.Ingredients.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            recipes = recipes.Where(r => r.Category == category);
        }

        ViewBag.Search = search;
        ViewBag.Category = category;
        ViewBag.Categories = AppData.Categories;
        return View(recipes.ToList());
    }

    public IActionResult Details(int id)
    {
        var recipe = AppData.Recipes.FirstOrDefault(r => r.Id == id);
        if (recipe == null) return NotFound();
        return View(recipe);
    }

    public IActionResult Create()
    {
        ViewBag.Categories = AppData.Categories;
        return View(new Recipe());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Recipe recipe)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = AppData.Categories;
            return View(recipe);
        }

        recipe.Id = AppData.NextRecipeId();
        AppData.Recipes.Add(recipe);
        return RedirectToAction(nameof(Details), new { id = recipe.Id });
    }

    public IActionResult Edit(int id)
    {
        var recipe = AppData.Recipes.FirstOrDefault(r => r.Id == id);
        if (recipe == null) return NotFound();
        ViewBag.Categories = AppData.Categories;
        return View(recipe);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Recipe recipe)
    {
        var existing = AppData.Recipes.FirstOrDefault(r => r.Id == recipe.Id);
        if (existing == null) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = AppData.Categories;
            return View(recipe);
        }

        existing.Name = recipe.Name;
        existing.Category = recipe.Category;
        existing.Calories = recipe.Calories;
        existing.Rating = recipe.Rating;
        existing.Servings = recipe.Servings;
        existing.TimeMinutes = recipe.TimeMinutes;
        existing.ImageUrl = recipe.ImageUrl;
        existing.Ingredients = recipe.Ingredients;
        existing.Instructions = recipe.Instructions;

        return RedirectToAction(nameof(Details), new { id = recipe.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var recipe = AppData.Recipes.FirstOrDefault(r => r.Id == id);
        if (recipe != null)
        {
            AppData.Recipes.Remove(recipe);
            AppData.MealPlan.RemoveAll(m => m.RecipeId == id);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleFavorite(int id)
    {
        var recipe = AppData.Recipes.FirstOrDefault(r => r.Id == id);
        if (recipe != null) recipe.IsFavorite = !recipe.IsFavorite;
        return RedirectToAction(nameof(Details), new { id });
    }

    public IActionResult Favorites()
    {
        var favorites = AppData.Recipes.Where(r => r.IsFavorite).ToList();
        return View(favorites);
    }
}
