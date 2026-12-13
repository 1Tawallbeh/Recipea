using Microsoft.AspNetCore.Mvc;
using Recipea.Data;
using Recipea.Models;

namespace Recipea.Controllers;

public class PlannerController : Controller
{
    public IActionResult Index()
    {
        ViewBag.Days = AppData.Days;
        ViewBag.Meals = AppData.Meals;
        ViewBag.Recipes = AppData.Recipes;
        return View(AppData.MealPlan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Set(string day, string meal, int recipeId)
    {
        AppData.MealPlan.RemoveAll(m => m.Day == day && m.Meal == meal);

        if (recipeId != 0)
        {
            AppData.MealPlan.Add(new MealPlanEntry { Day = day, Meal = meal, RecipeId = recipeId });
        }
        return RedirectToAction(nameof(Index));
    }
}
