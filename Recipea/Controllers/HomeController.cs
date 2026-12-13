using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Recipea.Models;

namespace Recipea.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Help()
    {
        return View();
    }

    public IActionResult SetLanguage(string lang, string? returnUrl)
    {
        Response.Cookies.Append("lang", lang == "ar" ? "ar" : "en",
            new CookieOptions { Expires = DateTimeOffset.Now.AddYears(1) });

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);
        return RedirectToAction(nameof(Index));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
