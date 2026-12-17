using Souvlaki.Models;

namespace Souvlaki;

public class OrderForm : Form
{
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
        products = db.Products.ToList();

        Text = "Новый заказ";
        ClientSize = new Size(820, 460);
        StartPosition = FormStartPosition.CenterParent;

        FillCombo(customer, db.Customers.ToList());
        FillCombo(employee, db.Employees.ToList());
        FillCombo(method, db.PaymentMethods.ToList());

        FlowLayoutPanel top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 65, Padding = new Padding(6) };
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

        foreach (Product p in products)
            grid.Rows.Add(p.Id, p.Name, p.Price, 0);

        grid.Sort(grid.Columns[1], System.ComponentModel.ListSortDirection.Ascending);
        grid.CellEndEdit += Grid_CellEndEdit;

        FlowLayoutPanel bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 45, Padding = new Padding(6) };
        Button save = new Button { Text = "Создать заказ", AutoSize = true };
        bottom.Controls.Add(total);
        bottom.Controls.Add(save);

        save.Click += Save_Click;

        Controls.Add(grid);
        Controls.Add(bottom);
        Controls.Add(top);
    }

    private static void FillCombo(ComboBox box, object data)
    {
        box.DisplayMember = "Name";
        box.ValueMember = "Id";
        box.DataSource = data;
    }

    private void Grid_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
    {
        UpdateTotal();
    }

    private void Save_Click(object? sender, EventArgs e)
    {
        try
        {
            SaveOrder();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    private List<OrderItem>? ReadItems()
    {
        List<OrderItem> items = new List<OrderItem>();

        foreach (DataGridViewRow row in grid.Rows)
        {
            int quantity;
            if (!int.TryParse(Convert.ToString(row.Cells[3].Value), out quantity))
                return null;

            if (quantity < 0 || quantity > 100)
                return null;

            if (quantity == 0)
                continue;

            int id = Convert.ToInt32(row.Cells[0].Value);
            foreach (Product product in products)
            {
                if (product.Id == id)
                {
                    OrderItem item = new OrderItem();
                    item.ProductId = product.Id;
                    item.Quantity = quantity;
                    item.Price = product.Price;
                    items.Add(item);
                    break;
                }
            }
        }

        return items;
    }

    private decimal CalculateTotal(List<OrderItem> items)
    {
        decimal amount = 0;
        foreach (OrderItem item in items)
        {
            amount += item.Price * item.Quantity;
        }

        return amount;
    }

    private void UpdateTotal()
    {
        List<OrderItem>? items = ReadItems();

        if (items == null)
        {
            total.Text = "Проверьте количество";
            return;
        }

        decimal amount = CalculateTotal(items);
        if (amount > 99999999m)
            total.Text = "Слишком большая сумма";
        else
            total.Text = "Сумма: " + amount.ToString("0.00") + " руб.";
    }

    private void SaveOrder()
    {
        grid.EndEdit();
        List<OrderItem>? items = ReadItems();

        if (customer.SelectedValue == null || employee.SelectedValue == null ||
            method.SelectedValue == null || items == null || items.Count == 0)
        {
            MessageBox.Show("Выберите клиента, сотрудника, оплату и блюда.");
            return;
        }

        decimal amount = CalculateTotal(items);
        if (amount > 99999999m)
        {
            MessageBox.Show("Слишком большая сумма.");
            return;
        }

        using SouvlakiContext db = new ContextFactory().CreateDbContext(Array.Empty<string>());
        using var transaction = db.Database.BeginTransaction();
        Order order = new Order
        {
            Date = DateTime.Now,
            CustomerId = (int)customer.SelectedValue,
            EmployeeId = (int)employee.SelectedValue
        };
        db.Orders.Add(order);
        db.SaveChanges();

        foreach (OrderItem item in items)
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
