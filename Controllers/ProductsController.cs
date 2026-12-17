using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Souvlaki.Data;
using Souvlaki.Models;

namespace Souvlaki.Controllers;

[Authorize(Roles = "Admin")]
public class ProductsController : Controller
{
    private readonly SouvlakiContext db;

    public ProductsController(SouvlakiContext db)
    {
        this.db = db;
    }

    public IActionResult Index(string? search)
    {
        ViewBag.Categories = db.Categories.ToList();
        return View(db.Products.Where(p => search == null || p.Name.Contains(search))
            .OrderBy(p => p.Name).ToList());
    }

    public IActionResult Edit(int id = 0)
    {
        var product = id == 0 ? new Product() : db.Products.Find(id);
        if (product == null) return NotFound();
        ViewBag.Categories = db.Categories.ToList();
        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Product product)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(product.Name) ||
            product.Name.Length > 100 || product.Price <= 0 ||
            product.Price > 99999999m || !db.Categories.Any(c => c.Id == product.CategoryId))
        {
            ModelState.AddModelError("", "Проверьте название, цену и категорию.");
            ViewBag.Categories = db.Categories.ToList();
            return View(product);
        }

        if (product.Id == 0)
            db.Products.Add(product);
        else
        {
            var current = db.Products.Find(product.Id);
            if (current == null) return NotFound();
            current.Name = product.Name;
            current.Price = product.Price;
            current.CategoryId = product.CategoryId;
        }
        db.SaveChanges();
        return RedirectToAction("Index");
    }
}
