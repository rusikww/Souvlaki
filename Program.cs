using Microsoft.EntityFrameworkCore;
using Souvlaki.Models;

namespace Souvlaki;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        using var login = new LoginForm();
        if (login.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            using var db = new ContextFactory().CreateDbContext(Array.Empty<string>());
            db.Database.Migrate();
            Application.Run(new MainForm(login.IsAdmin));
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
