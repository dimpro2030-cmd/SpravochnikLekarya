using Microsoft.Data.SqlClient;
using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;

namespace SpravochnikLekarya;

/// <summary>Управление пользователями. UI редактируется в UsersForm.Designer.cs.</summary>
public partial class UsersForm : Form
{
    public UsersForm()
    {
        // Ни одного SQL-запроса при создании формы в WinForms Designer.
        InitializeComponent();
        UiTheme.Apply(this);
        UiTheme.ApplyHeader(headerPanel);
    }

    private void UsersForm_Shown(object? sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        LoadUsers();
    }
    private void AddButton_Click(object? sender, EventArgs e) => AddUser();
    private void ToggleButton_Click(object? sender, EventArgs e) => ToggleUser();
    private void RefreshButton_Click(object? sender, EventArgs e) => LoadUsers();

    private void LoadUsers()
    {
        try
        {
            using var con = Db.GetConnection();
            con.Open();
            using var cmd = new SqlCommand(
                "SELECT id, username AS 'Логин', role AS 'Роль', is_active AS 'Активна' FROM dbo.users ORDER BY username", con);
            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            grid.DataSource = dt;
            if (grid.Columns.Contains("id")) grid.Columns["id"]!.Visible = false;
            usersCountLabel.Text = $"Пользователей: {dt.Rows.Count}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Не удалось загрузить пользователей:\n" + ex.Message,
                "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddUser()
    {
        if (string.IsNullOrWhiteSpace(login.Text) || password.Text.Length < 8)
        {
            MessageBox.Show(this, "Введите логин и пароль длиной не менее 8 символов.",
                "Проверьте данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            using var con = Db.GetConnection();
            con.Open();
            using var cmd = new SqlCommand(
                "INSERT INTO dbo.users(username,password_hash,role,is_active) VALUES(@u,@p,@r,@a)", con);
            cmd.Parameters.AddWithValue("@u", login.Text.Trim());
            cmd.Parameters.AddWithValue("@p", Db.HashPassword(password.Text));
            cmd.Parameters.AddWithValue("@r", role.SelectedItem?.ToString() ?? "Viewer");
            cmd.Parameters.AddWithValue("@a", active.Checked);
            cmd.ExecuteNonQuery();
            login.Clear();
            password.Clear();
            LoadUsers();
            MessageBox.Show(this, "Пользователь создан.", "Готово",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Не удалось создать пользователя:\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ToggleUser()
    {
        if (grid.CurrentRow is null || !grid.Columns.Contains("id") ||
            grid.CurrentRow.Cells["id"].Value is null) return;
        int id = Convert.ToInt32(grid.CurrentRow.Cells["id"].Value);
        try
        {
            using var con = Db.GetConnection();
            con.Open();
            using var cmd = new SqlCommand("""
                UPDATE dbo.users
                   SET is_active = CASE WHEN is_active = 1 THEN 0 ELSE 1 END
                WHERE id = @id
                  AND (is_active = 0 OR role <> N'Admin' OR EXISTS (
                       SELECT 1 FROM dbo.users WITH (UPDLOCK, HOLDLOCK)
                       WHERE role = N'Admin' AND is_active = 1 AND id <> @id));
                """, con);
            cmd.Parameters.AddWithValue("@id", id);
            if (cmd.ExecuteNonQuery() == 0)
            {
                MessageBox.Show(this, "Должен оставаться хотя бы один активный администратор.", "Пользователи",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            LoadUsers();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Не удалось изменить статус пользователя:\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
