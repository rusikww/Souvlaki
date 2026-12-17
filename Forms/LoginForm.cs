namespace Souvlaki;

public class LoginForm : Form
{
    public bool IsAdmin { get; private set; }

    public LoginForm()
    {
        Text = "Вход в сувлачную";
        ClientSize = new Size(320, 220);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var login = new TextBox { Left = 25, Top = 45, Width = 270 };
        var password = new TextBox { Left = 25, Top = 105, Width = 270, UseSystemPasswordChar = true };
        var button = new Button { Left = 25, Top = 155, Width = 270, Height = 32, Text = "Войти" };

        Controls.Add(new Label { Left = 25, Top = 22, Text = "Логин", AutoSize = true });
        Controls.Add(login);
        Controls.Add(new Label { Left = 25, Top = 82, Text = "Пароль", AutoSize = true });
        Controls.Add(password);
        Controls.Add(button);
        AcceptButton = button;

        button.Click += (_, _) =>
        {
            string? expected = login.Text switch
            {
                "admin" => Environment.GetEnvironmentVariable("SOUVLAKI_ADMIN_PASSWORD"),
                "cashier" => Environment.GetEnvironmentVariable("SOUVLAKI_CASHIER_PASSWORD"),
                _ => null
            };

            if (string.IsNullOrEmpty(expected) || expected.Length < 8 || password.Text != expected)
            {
                MessageBox.Show("Неверный логин или пароль.");
                password.Clear();
                return;
            }

            IsAdmin = login.Text == "admin";
            DialogResult = DialogResult.OK;
        };
    }
}
