using System;
using System.Windows.Forms;

namespace SpravochnikLekarya;

/// <summary>Авторизация. Внешний вид редактируется в LoginForm.Designer.cs.</summary>
public partial class LoginForm : Form
{
    public AppUser? CurrentUser { get; private set; }

    public LoginForm()
    {
        InitializeComponent();
        UiTheme.Apply(this);
        UiTheme.ApplyHeader(headerPanel);
    }

    private void LoginClick(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(loginBox.Text) || string.IsNullOrEmpty(passwordBox.Text))
        {
            MessageBox.Show(this, "Введите логин и пароль.", "Авторизация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            CurrentUser = Db.Authenticate(loginBox.Text, passwordBox.Text);
            if (CurrentUser is null)
            {
                MessageBox.Show(this, "Неверный логин или пароль либо учётная запись отключена.",
                    "Вход не выполнен", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Ошибка подключения к базе данных:\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
