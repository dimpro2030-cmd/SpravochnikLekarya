using System;
using System.Windows.Forms;

namespace SpravochnikLekarya;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            Db.Initialize();
            using var login = new LoginForm();
            if (login.ShowDialog() == DialogResult.OK && login.CurrentUser != null)
                Application.Run(new MainForm(login.CurrentUser));
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось запустить приложение.\nПроверьте SQL Server, наличие базы, права доступа и строку подключения. " +
                "Для другого экземпляра задайте переменную SPRAVOCHNIK_SQL_CONNECTION_STRING.\n\n" + ex.Message,
                "Ошибка запуска", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
