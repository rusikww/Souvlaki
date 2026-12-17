using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Souvlaki.Data;
using Souvlaki.Models;

namespace Souvlaki.Controllers;

[Authorize(Roles = "Admin,Cashier")]
public class OrdersController : Controller
{
    private readonly SouvlakiContext db;

    public OrdersController(SouvlakiContext db)
    {
        this.db = db;
    }

    public IActionResult Index(string? search)
    {
        ViewBag.Customers = db.Customers.ToList();
        ViewBag.Employees = db.Employees.ToList();
        ViewBag.Products = db.Products.ToList();
        ViewBag.Items = db.OrderItems.ToList();
        ViewBag.Payments = db.Payments.ToList();
        ViewBag.Methods = db.PaymentMethods.ToList();

        var orders = db.Orders.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            orders = orders.Where(o => db.Customers.Any(c =>
                c.Id == o.CustomerId && (c.Name.Contains(search) || c.Phone.Contains(search))));
        }
        return View(orders.OrderByDescending(o => o.Id).ToList());
    }

    public IActionResult Create()
    {
        return OrderForm();
    }

    private IActionResult OrderForm()
    {
        ViewBag.Customers = db.Customers.ToList();
        ViewBag.Employees = db.Employees.ToList();
        ViewBag.Methods = db.PaymentMethods.ToList();
        return View("Create", db.Products.OrderBy(p => p.Name).ToList());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(int customerId, int employeeId, int paymentMethodId,
        int[] productIds, int[] quantities)
    {
        if (!ModelState.IsValid || productIds == null || quantities == null ||
            productIds.Length != quantities.Length ||
            quantities.Any(q => q < 0 || q > 100) ||
            !db.Customers.Any(c => c.Id == customerId) ||
            !db.Employees.Any(e => e.Id == employeeId) ||
            !db.PaymentMethods.Any(p => p.Id == paymentMethodId) ||
            productIds.Distinct().Count() != productIds.Length)
        {
            ViewBag.Error = "Проверьте данные заказа.";
            return OrderForm();
        }

        var items = new List<OrderItem>();
        decimal total = 0;
        for (int i = 0; i < productIds.Length; i++)
        {
            if (quantities[i] == 0) continue;
            var product = db.Products.Find(productIds[i]);
            if (product == null)
            {
                ViewBag.Error = "Блюдо не найдено.";
                return OrderForm();
            }

            items.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = quantities[i],
                Price = product.Price
            });
            total += product.Price * quantities[i];
        }

        if (items.Count == 0 || total > 99999999m)
        {
            ViewBag.Error = "Выберите блюда и проверьте сумму.";
            return OrderForm();
        }

        using var transaction = db.Database.BeginTransaction();
        var order = new Order
        {
            Date = DateTime.Now,
            CustomerId = customerId,
            EmployeeId = employeeId
        };
        db.Orders.Add(order);
        db.SaveChanges();

        foreach (var item in items)
        {
            item.OrderId = order.Id;
            db.OrderItems.Add(item);
        }

        db.Payments.Add(new Payment
        {
            OrderId = order.Id,
            PaymentMethodId = paymentMethodId,
            Amount = total
        });
        db.SaveChanges();
        transaction.Commit();

        return RedirectToAction("Index");
    }
}
