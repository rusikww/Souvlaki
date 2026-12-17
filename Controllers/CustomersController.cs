using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Souvlaki.Data;
using Souvlaki.Models;

namespace Souvlaki.Controllers;

[Authorize(Roles = "Admin,Cashier")]
public class CustomersController : Controller
{
    private readonly SouvlakiContext db;

    public CustomersController(SouvlakiContext db)
    {
        this.db = db;
    }

    public IActionResult Index(string? search)
    {
        return View(db.Customers.Where(c => search == null ||
            c.Name.Contains(search) || c.Phone.Contains(search)).ToList());
    }

    public IActionResult Edit(int id = 0)
    {
        var customer = id == 0 ? new Customer() : db.Customers.Find(id);
        if (customer == null) return NotFound();
        return View(customer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Customer customer)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(customer.Name) ||
            string.IsNullOrWhiteSpace(customer.Phone) || customer.Name.Length > 100 ||
            customer.Phone.Length > 30)
        {
            ModelState.AddModelError("", "Проверьте имя и телефон.");
            return View(customer);
        }
        if (customer.Id == 0)
            db.Customers.Add(customer);
        else
        {
            var current = db.Customers.Find(customer.Id);
            if (current == null) return NotFound();
            current.Name = customer.Name;
            current.Phone = customer.Phone;
        }
        db.SaveChanges();
        return RedirectToAction("Index");
    }
}
