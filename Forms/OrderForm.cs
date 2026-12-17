using Souvlaki.Models;

namespace Souvlaki;

public class OrderForm : Form
{
    private readonly SouvlakiContext db;
    private readonly List<Product> products;
    private readonly ComboBox customer = new ComboBox { Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox employee = new ComboBox { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox method = new ComboBox { Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label total = new Label { AutoSize = true, Text = "Сумма: 0 руб." };
    private readonly DataGridView grid = new DataGridView
    {
        Dock = DockStyle.Fill, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    public OrderForm(SouvlakiContext db)
    {
        this.db = db;
        products = db.Products.OrderBy(p => p.Name).ToList();

        Text = "Новый заказ";
        ClientSize = new Size(820, 460);
        StartPosition = FormStartPosition.CenterParent;

        FillCombo(customer, db.Customers.ToList());
        FillCombo(employee, db.Employees.ToList());
        FillCombo(method, db.PaymentMethods.ToList());

        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 65, Padding = new Padding(6) };
        top.Controls.Add(new Label { Text = "Клиент", AutoSize = true });
        top.Controls.Add(customer);
        top.Controls.Add(new Label { Text = "Сотрудник", AutoSize = true });
        top.Controls.Add(employee);
        top.Controls.Add(new Label { Text = "Оплата", AutoSize = true });
        top.Controls.Add(method);

        grid.Columns.Add("Id", "ID");
        grid.Columns.Add("Name", "Блюдо");
        grid.Columns.Add("Price", "Цена");
        grid.Columns.Add("Quantity", "Количество");
        for (int i = 0; i < 3; i++)
            grid.Columns[i].ReadOnly = true;

        foreach (var p in products)
            grid.Rows.Add(p.Id, p.Name, p.Price, 0);

        grid.CellEndEdit += (_, _) => UpdateTotal();

        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 45, Padding = new Padding(6) };
        var save = new Button { Text = "Создать заказ", AutoSize = true };
        bottom.Controls.Add(total);
        bottom.Controls.Add(save);

        save.Click += (_, _) =>
        {
            try { SaveOrder(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка"); }
        };

        Controls.Add(grid);
        Controls.Add(bottom);
        Controls.Add(top);
    }

    private static void FillCombo<T>(ComboBox box, List<T> data)
    {
        box.DisplayMember = "Name";
        box.ValueMember = "Id";
        box.DataSource = data;
    }

    private bool ReadItems(out List<OrderItem> items, out decimal amount)
    {
        items = new List<OrderItem>();
        amount = 0;
        foreach (DataGridViewRow row in grid.Rows)
        {
            if (!int.TryParse(Convert.ToString(row.Cells[3].Value), out int quantity) ||
                quantity < 0 || quantity > 100)
                return false;

            if (quantity == 0) continue;
            var p = products.First(x => x.Id == Convert.ToInt32(row.Cells[0].Value));
            items.Add(new OrderItem { ProductId = p.Id, Quantity = quantity, Price = p.Price });
            amount += quantity * p.Price;
        }
        return amount <= 99999999m;
    }

    private void UpdateTotal()
    {
        total.Text = ReadItems(out _, out decimal amount)
            ? "Сумма: " + amount.ToString("0.00") + " руб."
            : "Проверьте количество";
    }

    private void SaveOrder()
    {
        grid.EndEdit();
        if (customer.SelectedValue == null || employee.SelectedValue == null ||
            method.SelectedValue == null || !ReadItems(out var items, out decimal amount) || items.Count == 0)
        {
            MessageBox.Show("Выберите клиента, сотрудника, оплату и блюда.");
            return;
        }

        using var transaction = db.Database.BeginTransaction();
        var order = new Order
        {
            Date = DateTime.Now,
            CustomerId = (int)customer.SelectedValue,
            EmployeeId = (int)employee.SelectedValue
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
            OrderId = order.Id, PaymentMethodId = (int)method.SelectedValue, Amount = amount
        });
        db.SaveChanges();
        transaction.Commit();
        DialogResult = DialogResult.OK;
    }
}
