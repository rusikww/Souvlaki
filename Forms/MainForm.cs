using Souvlaki.Models;

namespace Souvlaki;

public class MainForm : Form
{
    private readonly bool isAdmin;
    private readonly DataGridView grid = new DataGridView
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    private readonly TextBox search = new TextBox { Width = 220 };
    private readonly Button add = new Button { Text = "Добавить", AutoSize = true };
    private readonly Button edit = new Button { Text = "Изменить", AutoSize = true };
    private string section = "Меню";

    public MainForm(bool isAdmin)
    {
        this.isAdmin = isAdmin;
        Text = "Сувлачная — " + (isAdmin ? "Администратор" : "Кассир");
        ClientSize = new Size(1000, 620);
        MinimumSize = new Size(720, 420);
        StartPosition = FormStartPosition.CenterScreen;

        var menu = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45, Padding = new Padding(5) };
        var names = isAdmin
            ? new[] { "Меню", "Заказы", "Клиенты", "Блюда", "Сотрудники", "Категории", "Способы оплаты" }
            : new[] { "Меню", "Заказы", "Клиенты" };

        foreach (string name in names)
        {
            var button = new Button { Text = name, AutoSize = true, Height = 30 };
            button.Click += (_, _) => OpenSection(name);
            menu.Controls.Add(button);
        }

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, Padding = new Padding(5) };
        toolbar.Controls.Add(new Label { Text = "Поиск:", AutoSize = true, Padding = new Padding(0, 5, 0, 0) });
        toolbar.Controls.Add(search);
        toolbar.Controls.Add(add);
        toolbar.Controls.Add(edit);

        Controls.Add(grid);
        Controls.Add(toolbar);
        Controls.Add(menu);

        search.TextChanged += (_, _) => Execute(Reload);
        add.Click += (_, _) => Execute(() => EditRecord(0));
        edit.Click += (_, _) =>
        {
            if (grid.CurrentRow != null)
                Execute(() => EditRecord(Convert.ToInt32(grid.CurrentRow.Cells[0].Value)));
        };

        Shown += (_, _) => OpenSection("Меню");
    }

    private void OpenSection(string name)
    {
        section = name;
        add.Visible = name != "Меню";
        edit.Visible = name != "Меню" && name != "Заказы";
        search.Clear();
        Execute(Reload);
    }

    private void Execute(Action action)
    {
        try { action(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка"); }
    }

    private bool Matches(params string[] values)
    {
        return values.Any(value => value.Contains(search.Text, StringComparison.OrdinalIgnoreCase));
    }

    private void Columns(params string[] names)
    {
        grid.Rows.Clear();
        grid.Columns.Clear();
        foreach (string name in names)
            grid.Columns.Add(name, name);
    }

    private void Reload()
    {
        using var db = new ContextFactory().CreateDbContext(Array.Empty<string>());

        switch (section)
        {
            case "Меню":
            case "Блюда":
                Columns("ID", "Блюдо", "Категория", "Цена");
                var categories = db.Categories.ToList();
                foreach (var p in db.Products.ToList())
                {
                    string category = categories.First(c => c.Id == p.CategoryId).Name;
                    if (Matches(p.Name, category))
                        grid.Rows.Add(p.Id, p.Name, category, p.Price);
                }
                break;

            case "Клиенты":
                Columns("ID", "Имя", "Телефон");
                foreach (var c in db.Customers.ToList())
                    if (Matches(c.Name, c.Phone))
                        grid.Rows.Add(c.Id, c.Name, c.Phone);
                break;

            case "Заказы":
                Columns("ID", "Дата", "Клиент", "Сотрудник", "Блюда", "Оплата", "Сумма");
                var customers = db.Customers.ToList();
                var employees = db.Employees.ToList();
                var products = db.Products.ToList();
                var items = db.OrderItems.ToList();
                var payments = db.Payments.ToList();
                var methods = db.PaymentMethods.ToList();

                foreach (var o in db.Orders.OrderByDescending(x => x.Id).ToList())
                {
                    var customer = customers.First(c => c.Id == o.CustomerId);
                    string dishes = string.Join(", ", items.Where(i => i.OrderId == o.Id)
                        .Select(i => products.First(p => p.Id == i.ProductId).Name + " x " + i.Quantity));
                    var payment = payments.FirstOrDefault(p => p.OrderId == o.Id);
                    string method = payment == null ? "" : methods.First(m => m.Id == payment.PaymentMethodId).Name;
                    if (Matches(o.Id.ToString(), customer.Name, customer.Phone, dishes))
                        grid.Rows.Add(o.Id, o.Date.ToString("dd.MM.yyyy"), customer.Name,
                            employees.First(e => e.Id == o.EmployeeId).Name, dishes, method,
                            payments.Where(p => p.OrderId == o.Id).Sum(p => p.Amount));
                }
                break;

            case "Сотрудники":
                Columns("ID", "Имя");
                foreach (var e in db.Employees.ToList())
                    if (Matches(e.Name)) grid.Rows.Add(e.Id, e.Name);
                break;

            case "Категории":
                Columns("ID", "Название");
                foreach (var c in db.Categories.ToList())
                    if (Matches(c.Name)) grid.Rows.Add(c.Id, c.Name);
                break;

            case "Способы оплаты":
                Columns("ID", "Название");
                foreach (var m in db.PaymentMethods.ToList())
                    if (Matches(m.Name)) grid.Rows.Add(m.Id, m.Name);
                break;
        }
    }

    private void EditRecord(int id)
    {
        if (section == "Меню" || (!isAdmin && section != "Клиенты" && section != "Заказы"))
            return;

        using var db = new ContextFactory().CreateDbContext(Array.Empty<string>());

        if (section == "Заказы")
        {
            if (id != 0) return;
            using var order = new OrderForm(db);
            if (order.ShowDialog(this) == DialogResult.OK) Reload();
            return;
        }

        using var form = new EditForm(section, section == "Клиенты", section == "Блюда");

        switch (section)
        {
            case "Клиенты":
                var c = id == 0 ? new Customer() : db.Customers.Find(id);
                if (c == null) return;
                form.NameInput.Text = c.Name;
                form.PhoneInput.Text = c.Phone;
                if (form.ShowDialog(this) != DialogResult.OK) return;
                c.Name = form.NameInput.Text.Trim();
                c.Phone = form.PhoneInput.Text.Trim();
                if (id == 0) db.Customers.Add(c);
                break;

            case "Блюда":
                var p = id == 0 ? new Product() : db.Products.Find(id);
                if (p == null) return;
                form.NameInput.Text = p.Name;
                if (id != 0) form.PriceInput.Value = p.Price;
                form.CategoryInput.DisplayMember = "Name";
                form.CategoryInput.ValueMember = "Id";
                form.CategoryInput.DataSource = db.Categories.ToList();
                if (id != 0) form.CategoryInput.SelectedValue = p.CategoryId;
                if (form.ShowDialog(this) != DialogResult.OK) return;
                p.Name = form.NameInput.Text.Trim();
                p.Price = form.PriceInput.Value;
                p.CategoryId = (int)form.CategoryInput.SelectedValue!;
                if (id == 0) db.Products.Add(p);
                break;

            case "Сотрудники":
                var e = id == 0 ? new Employee() : db.Employees.Find(id);
                if (e == null) return;
                form.NameInput.Text = e.Name;
                if (form.ShowDialog(this) != DialogResult.OK) return;
                e.Name = form.NameInput.Text.Trim();
                if (id == 0) db.Employees.Add(e);
                break;

            case "Категории":
                var category = id == 0 ? new Category() : db.Categories.Find(id);
                if (category == null) return;
                form.NameInput.Text = category.Name;
                if (form.ShowDialog(this) != DialogResult.OK) return;
                category.Name = form.NameInput.Text.Trim();
                if (id == 0) db.Categories.Add(category);
                break;

            case "Способы оплаты":
                var method = id == 0 ? new PaymentMethod() : db.PaymentMethods.Find(id);
                if (method == null) return;
                form.NameInput.Text = method.Name;
                if (form.ShowDialog(this) != DialogResult.OK) return;
                method.Name = form.NameInput.Text.Trim();
                if (id == 0) db.PaymentMethods.Add(method);
                break;

            default:
                return;
        }

        db.SaveChanges();
        Reload();
    }
}
