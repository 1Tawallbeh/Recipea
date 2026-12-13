using Microsoft.AspNetCore.Mvc;
using Recipea.Models;

namespace Recipea.Controllers;

public class CalculatorController : Controller
{
    public IActionResult Index()
    {
        return View(new CalculatorModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(CalculatorModel model)
    {
        if (ModelState.IsValid)
        {
            model.TotalCalories = Math.Round(model.Calories * model.Amount / 100, 1);
            model.CaloriesPerServing = Math.Round(model.TotalCalories.Value / model.Servings, 1);
        }
        return View(model);
    }
}
