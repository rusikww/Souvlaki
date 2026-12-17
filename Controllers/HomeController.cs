using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Souvlaki.Data;
using Souvlaki.Models;

namespace Souvlaki.Controllers;

public class HomeController : Controller
{
    private readonly SouvlakiContext db;

    public HomeController(SouvlakiContext db)
    {
        this.db = db;
    }

    public IActionResult Index()
    {
        return View(db.Products.OrderBy(p => p.Name).ToList());
    }

    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
