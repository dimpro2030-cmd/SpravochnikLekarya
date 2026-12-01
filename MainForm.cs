using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace SpravochnikLekarya;

/// <summary>
/// Основная форма. Пустой конструктор нужен конструктору WinForms в Visual Studio;
/// он не обращается к SQL Server. Для обычного запуска используется конструктор с AppUser.
/// </summary>
public partial class MainForm : Form
{
    private AppUser? user;
    private int selectedId;
    private bool isRefreshingGrid;
    private MedicineInstructionData? selectedInstructionData;

    // Visual Studio Designer создаёт форму именно через этот конструктор.
    public MainForm()
    {
        InitializeComponent();
        UiTheme.Apply(this);
        UiTheme.ApplyHeader(headerPanel);
    }

    public MainForm(AppUser currentUser) : this()
    {
        user = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
        Text = $"Справочник лекаря — {user.Login} ({RoleName(user.Role)})";
        userLabel.Text = $"Пользователь: {user.Login}  |  Роль: {RoleName(user.Role)}";

        bool canEdit = user.Role is "Admin" or "Editor";
        addButton.Enabled = canEdit;
        saveButton.Enabled = canEdit;
        deleteButton.Enabled = canEdit;
        nameBox.ReadOnly = !canEdit;
        ingredientBox.ReadOnly = !canEdit;
        categoryBox.Enabled = canEdit;
        manageCategoriesButton.Visible = canEdit;
        descriptionBox.ReadOnly = !canEdit;
        indicationsBox.ReadOnly = !canEdit;
        contraindicationsBox.ReadOnly = !canEdit;
        instructionsBox.ReadOnly = !canEdit;
        usersButton.Visible = user.Role == "Admin";
    }

    private void MainForm_Shown(object? sender, EventArgs e)
    {
        // Только при показе работающей программы; Designer не требует базу данных.
        if (user is not null)
            LoadMedicines();
    }

    private void SearchButton_Click(object? sender, EventArgs e) => LoadMedicines(searchBox.Text);

    private void ResetButton_Click(object? sender, EventArgs e)
    {
        searchBox.Clear();
        LoadMedicines();
    }

    private void SearchBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        LoadMedicines(searchBox.Text);
    }

    private void Grid_CurrentCellChanged(object? sender, EventArgs e)
    {
        if (!isRefreshingGrid && user is not null && grid.Columns.Contains("id") &&
            grid.CurrentRow?.Cells["id"].Value is int id && id != selectedId)
            FillFieldsFromSelection();
    }

    private void AddButton_Click(object? sender, EventArgs e)
    {
        ClearSelection();
        nameBox.Focus();
    }

    private void InstructionButton_Click(object? sender, EventArgs e)
    {
        if (selectedId == 0 || string.IsNullOrWhiteSpace(nameBox.Text))
        {
            MessageBox.Show(this, "Сначала выберите лекарство в таблице.", "Инструкция",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var details = (selectedInstructionData ?? new MedicineInstructionData()) with
        {
            Name = nameBox.Text,
            ActiveIngredient = ingredientBox.Text,
            Category = categoryBox.Text,
            Description = descriptionBox.Text,
            Indications = indicationsBox.Text,
            Contraindications = contraindicationsBox.Text,
            Instructions = instructionsBox.Text
        };
        using var form = new InstructionForm(details);
        form.ShowDialog(this);
    }

    private void SaveButton_Click(object? sender, EventArgs e) => SaveMedicine();
    private void DeleteButton_Click(object? sender, EventArgs e) => DeleteMedicine();

    private void ClearButton_Click(object? sender, EventArgs e)
    {
        ClearSelection();
    }

    private void ClearSelection()
    {
        grid.CurrentCell = null;
        selectedId = 0;
        grid.ClearSelection();
        ClearFields();
    }

    private void UsersButton_Click(object? sender, EventArgs e)
    {
        if (user?.Role != "Admin") return;
        using var form = new UsersForm();
        form.ShowDialog(this);
    }

    private void ManageCategoriesButton_Click(object? sender, EventArgs e)
    {
        if (user?.Role is not ("Admin" or "Editor")) return;
        using var form = new CategoryForm();
        form.ShowDialog(this);
        LoadMedicines(searchBox.Text, selectedId);
    }

    private void LoadCategories(SqlConnection con)
    {
        using var cmd = new SqlCommand("""
            SELECT id,
                   name + CASE WHEN is_active = 0 THEN N' (неактивна)' ELSE N'' END AS display_name
            FROM dbo.categories
            ORDER BY is_active DESC, name
            """, con);
        var table = new DataTable();
        using var adapter = new SqlDataAdapter(cmd);
        adapter.Fill(table);

        categoryBox.DataSource = null;
        categoryBox.DisplayMember = "display_name";
        categoryBox.ValueMember = "id";
        categoryBox.DataSource = table;
    }

    private void LoadMedicines(string search = "", int preferredId = 0)
    {
        if (user is null) return;
        try
        {
            using var con = Db.GetConnection();
            con.Open();
            using var cmd = new SqlCommand("""
                SELECT m.id, m.name AS 'Название',
                       m.active_ingredient AS 'Действующее вещество',
                       c.name AS 'Категория'
                FROM dbo.medicines AS m
                INNER JOIN dbo.categories AS c ON c.id = m.category_id
                WHERE m.name LIKE @q OR m.active_ingredient LIKE @q OR c.name LIKE @q
                ORDER BY m.name
                """, con);
            cmd.Parameters.AddWithValue("@q", "%" + search.Trim() + "%");
            var table = new DataTable();
            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(table);

            isRefreshingGrid = true;
            try
            {
                LoadCategories(con);
                grid.DataSource = table;
                if (grid.Columns.Contains("id"))
                {
                    grid.Columns["id"]!.Visible = false;
                    if (preferredId != 0)
                    {
                        foreach (DataGridViewRow row in grid.Rows)
                        {
                            if (row.Cells["id"].Value is int id && id == preferredId)
                            {
                                grid.CurrentCell = row.Cells["Название"];
                                break;
                            }
                        }
                    }
                }
                countLabel.Text = $"Найдено препаратов: {table.Rows.Count}";
                selectedId = 0;
                ClearFields();
            }
            finally
            {
                isRefreshingGrid = false;
            }

            FillFieldsFromSelection();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Не удалось загрузить справочник:\n" + ex.Message,
                "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FillFieldsFromSelection()
    {
        if (user is null || !grid.Columns.Contains("id") ||
            grid.CurrentRow?.Cells["id"].Value is not int id)
            return;

        selectedId = 0;
        ClearFields();
        try
        {
            using var con = Db.GetConnection();
            con.Open();
            using var cmd = new SqlCommand("""
                SELECT m.*, c.name AS category_name
                FROM dbo.medicines AS m
                INNER JOIN dbo.categories AS c ON c.id = m.category_id
                WHERE m.id = @id
                """, con);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return;
            nameBox.Text = Val(r, "name");
            ingredientBox.Text = Val(r, "active_ingredient");
            categoryBox.SelectedValue = Convert.ToInt32(r["category_id"]);
            descriptionBox.Text = Val(r, "description");
            indicationsBox.Text = Val(r, "indications");
            contraindicationsBox.Text = Val(r, "contraindications");
            instructionsBox.Text = Val(r, "instructions");
            selectedInstructionData = new MedicineInstructionData
            {
                Name = nameBox.Text,
                ActiveIngredient = ingredientBox.Text,
                Category = Val(r, "category_name"),
                PharmaceuticalForm = Val(r, "pharmaceutical_form"),
                CompositionFull = Val(r, "composition_full"),
                Description = descriptionBox.Text,
                Indications = indicationsBox.Text,
                Contraindications = contraindicationsBox.Text,
                Precautions = Val(r, "precautions"),
                Instructions = instructionsBox.Text,
                SideEffects = Val(r, "side_effects"),
                StorageConditions = Val(r, "storage_conditions"),
                PackageContents = Val(r, "package_contents"),
                InformationSource = Val(r, "information_source")
            };
            selectedId = id;
        }
        catch (Exception ex)
        {
            ClearFields();
            MessageBox.Show(this, "Не удалось открыть препарат:\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string Val(SqlDataReader r, string field)
        => r.IsDBNull(r.GetOrdinal(field)) ? "" : r.GetString(field);

    private void SaveMedicine()
    {
        if (user?.Role is not ("Admin" or "Editor")) return;
        if (string.IsNullOrWhiteSpace(nameBox.Text))
        {
            MessageBox.Show(this, "Введите название препарата.");
            nameBox.Focus();
            return;
        }
        try
        {
            if (!int.TryParse(Convert.ToString(categoryBox.SelectedValue), out int categoryId))
            {
                MessageBox.Show(this, "Выберите категорию лекарства.", "Категория",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                categoryBox.Focus();
                return;
            }

            using var con = Db.GetConnection();
            con.Open();
            using var transaction = con.BeginTransaction();
            using (var categoryStatus = new SqlCommand(
                "SELECT is_active FROM dbo.categories WITH (HOLDLOCK) WHERE id=@id", con, transaction))
            {
                categoryStatus.Parameters.AddWithValue("@id", categoryId);
                bool categoryIsActive = Convert.ToBoolean(categoryStatus.ExecuteScalar() ?? false);
                if (!categoryIsActive)
                {
                    bool sameExistingCategory = false;
                    if (selectedId != 0)
                    {
                        using var currentCategory = new SqlCommand(
                            "SELECT category_id FROM dbo.medicines WITH (UPDLOCK, HOLDLOCK) WHERE id=@id", con, transaction);
                        currentCategory.Parameters.AddWithValue("@id", selectedId);
                        sameExistingCategory = Convert.ToInt32(currentCategory.ExecuteScalar() ?? 0) == categoryId;
                    }

                    if (!sameExistingCategory)
                    {
                        transaction.Rollback();
                        MessageBox.Show(this,
                            "Выбранная категория неактивна. Активируйте её в окне «Категории» или выберите другую.",
                            "Неактивная категория", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        categoryBox.Focus();
                        return;
                    }
                }
            }

            string sql = selectedId == 0
                ? "INSERT INTO dbo.medicines (name, active_ingredient, category_id, description, indications, contraindications, instructions) " +
                  "VALUES (@n, @a, @categoryId, @d, @i, @x, @t)"
                : "UPDATE dbo.medicines SET name=@n, active_ingredient=@a, category_id=@categoryId, description=@d, " +
                  "indications=@i, contraindications=@x, instructions=@t, updated_at=SYSDATETIME() WHERE id=@id";
            using var cmd = new SqlCommand(sql, con, transaction);
            AddParameters(cmd);
            if (selectedId != 0) cmd.Parameters.AddWithValue("@id", selectedId);
            int saved = cmd.ExecuteNonQuery();
            transaction.Commit();
            LoadMedicines(searchBox.Text, selectedId);
            if (saved == 0)
            {
                MessageBox.Show(this, "Препарат уже удалён. Список обновлён.", "Справочник",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            MessageBox.Show(this, "Запись сохранена.", "Справочник", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Ошибка сохранения:\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddParameters(SqlCommand cmd)
    {
        cmd.Parameters.AddWithValue("@n", nameBox.Text.Trim());
        cmd.Parameters.AddWithValue("@a", ingredientBox.Text.Trim());
        cmd.Parameters.AddWithValue("@categoryId", Convert.ToInt32(categoryBox.SelectedValue));
        cmd.Parameters.AddWithValue("@d", descriptionBox.Text);
        cmd.Parameters.AddWithValue("@i", indicationsBox.Text);
        cmd.Parameters.AddWithValue("@x", contraindicationsBox.Text);
        cmd.Parameters.AddWithValue("@t", instructionsBox.Text);
    }

    private void DeleteMedicine()
    {
        if (user?.Role is not ("Admin" or "Editor") || selectedId == 0) return;
        if (MessageBox.Show(this, "Удалить выбранный препарат?", "Подтверждение",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        try
        {
            using var con = Db.GetConnection();
            con.Open();
            using var cmd = new SqlCommand("DELETE FROM dbo.medicines WHERE id=@id", con);
            cmd.Parameters.AddWithValue("@id", selectedId);
            cmd.ExecuteNonQuery();
            LoadMedicines(searchBox.Text);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Ошибка удаления:\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearFields()
    {
        selectedInstructionData = null;
        nameBox.Clear();
        ingredientBox.Clear();
        categoryBox.SelectedIndex = -1;
        descriptionBox.Clear();
        indicationsBox.Clear();
        contraindicationsBox.Clear();
        instructionsBox.Clear();
    }

    private static string RoleName(string role) => role switch
    {
        "Admin" => "Администратор",
        "Editor" => "Редактор",
        _ => "Просмотр"
    };
}
