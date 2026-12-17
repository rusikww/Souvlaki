namespace Souvlaki;

public class EditForm : Form
{
    public TextBox NameInput { get; } = new TextBox { Width = 290 };
    public TextBox PhoneInput { get; } = new TextBox { Width = 290 };
    public NumericUpDown PriceInput { get; } = new NumericUpDown
    {
        Width = 290, DecimalPlaces = 2, Minimum = 0.01m, Maximum = 99999999m, Value = 1
    };
    public ComboBox CategoryInput { get; } = new ComboBox
    {
        Width = 290, DropDownStyle = ComboBoxStyle.DropDownList
    };

    public EditForm(string title, bool phone = false, bool product = false)
    {
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(340, product ? 270 : phone ? 205 : 145);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, Padding = new Padding(15)
        };

        NameInput.MaxLength = 100;
        PhoneInput.MaxLength = 30;
        panel.Controls.Add(new Label { Text = "Название / имя", AutoSize = true });
        panel.Controls.Add(NameInput);

        if (phone)
        {
            panel.Controls.Add(new Label { Text = "Телефон", AutoSize = true });
            panel.Controls.Add(PhoneInput);
        }

        if (product)
        {
            panel.Controls.Add(new Label { Text = "Цена", AutoSize = true });
            panel.Controls.Add(PriceInput);
            panel.Controls.Add(new Label { Text = "Категория", AutoSize = true });
            panel.Controls.Add(CategoryInput);
        }

        var save = new Button { Text = "Сохранить", Width = 290, Height = 32 };
        save.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(NameInput.Text) ||
                (phone && string.IsNullOrWhiteSpace(PhoneInput.Text)) ||
                (product && CategoryInput.SelectedItem == null))
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            DialogResult = DialogResult.OK;
        };

        panel.Controls.Add(save);
        Controls.Add(panel);
        AcceptButton = save;
    }
}
