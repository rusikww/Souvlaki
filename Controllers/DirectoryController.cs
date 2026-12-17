using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Souvlaki.Data;
using Souvlaki.Models;

namespace Souvlaki.Controllers;

[Authorize(Roles = "Admin")]
public class DirectoryController : Controller
{
    private readonly SouvlakiContext db;

    public DirectoryController(SouvlakiContext db)
    {
        this.db = db;
    }

    public IActionResult Index()
    {
        ViewBag.Employees = db.Employees.ToList();
        ViewBag.Categories = db.Categories.ToList();
        ViewBag.Methods = db.PaymentMethods.ToList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Save(string type, int id, string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
            return BadRequest("Некорректное название");

        switch (type)
        {
            case "employee":
                if (id == 0) db.Employees.Add(new Employee { Name = name });
                else
                {
                    var item = db.Employees.Find(id);
                    if (item == null) return NotFound();
                    item.Name = name;
                }
                break;
            case "category":
                if (id == 0) db.Categories.Add(new Category { Name = name });
                else
                {
                    var item = db.Categories.Find(id);
                    if (item == null) return NotFound();
                    item.Name = name;
                }
                break;
            case "method":
                if (id == 0) db.PaymentMethods.Add(new PaymentMethod { Name = name });
                else
                {
                    var item = db.PaymentMethods.Find(id);
                    if (item == null) return NotFound();
                    item.Name = name;
                }
                break;
            default:
                return BadRequest();
        }

        db.SaveChanges();
        return RedirectToAction("Index");
    }
}
