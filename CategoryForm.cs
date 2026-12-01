using Microsoft.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SpravochnikLekarya;

/// <summary>Окно просмотра и редактирования справочника категорий лекарств.</summary>
public sealed class CategoryForm : Form
{
    private readonly DataGridView grid = new();
    private readonly TextBox nameBox = new();
    private readonly TextBox descriptionBox = new();
    private readonly CheckBox activeCheckBox = new();
    private readonly Button addButton = new();
    private readonly Button saveButton = new();
    private readonly Button deleteButton = new();
    private readonly Button closeButton = new();
    private int selectedId;
    private bool isLoading;

    public CategoryForm()
    {
        InitializeLayout();
        LoadCategories();
    }

    private void InitializeLayout()
    {
        SuspendLayout();
        Text = "Управление категориями лекарств";
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        MinimumSize = SizeFromClientSize(new Size(700, 638));
        ClientSize = new Size(784, 651);
        Font = new Font("Segoe UI", 9.5F);

        var headerPanel = new Panel
        {
            Name = "headerPanel",
            Dock = DockStyle.Top,
            Height = 94,
            TabIndex = 0
        };
        var title = new Label
        {
            Name = "titleLabel",
            Text = "Категории лекарств",
            Font = new Font("Segoe UI", 21F, FontStyle.Bold),
            Location = new Point(24, 16),
            AutoSize = true
        };
        var help = new Label
        {
            Name = "subtitleLabel",
            Text = "Добавляйте категории, указывайте их описание и при необходимости отключайте их.",
            Location = new Point(24, 58),
            AutoSize = true
        };
        headerPanel.Controls.AddRange(new Control[] { title, help });

        grid.Location = new Point(24, 106);
        grid.Size = new Size(736, 261);
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grid.TabIndex = 1;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.CurrentCellChanged += Grid_CurrentCellChanged;

        var editorPanel = new Panel
        {
            Name = "editorPanel",
            Location = new Point(24, 383),
            Size = new Size(736, 244),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            TabIndex = 2
        };
        var nameLabel = CreateLabel("Название категории", 16, 14);
        nameBox.Location = new Point(16, 39);
        nameBox.Size = new Size(704, 28);
        nameBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        nameBox.MaxLength = 100;
        nameBox.TabIndex = 0;

        var descriptionLabel = CreateLabel("Описание категории", 16, 77);
        descriptionBox.Location = new Point(16, 102);
        descriptionBox.Size = new Size(704, 56);
        descriptionBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        descriptionBox.Multiline = true;
        descriptionBox.ScrollBars = ScrollBars.Vertical;
        descriptionBox.MaxLength = 500;
        descriptionBox.TabIndex = 1;

        activeCheckBox.Text = "Категория активна и доступна для выбора";
        activeCheckBox.Location = new Point(16, 169);
        activeCheckBox.AutoSize = true;
        activeCheckBox.Checked = true;
        activeCheckBox.TabIndex = 2;

        ConfigureButton(addButton, "addCategoryButton", "Новая", 16, 104, 3, AddButton_Click);
        ConfigureButton(saveButton, "saveButton", "Сохранить", 128, 120, 4, SaveButton_Click);
        ConfigureButton(deleteButton, "deleteCategoryButton", "Удалить", 256, 104, 5, DeleteButton_Click);
        ConfigureButton(closeButton, "closeButton", "Закрыть", 608, 112, 6, (_, _) => Close());
        closeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        editorPanel.Controls.AddRange(new Control[]
        {
            nameLabel, nameBox, descriptionLabel, descriptionBox,
            activeCheckBox, addButton, saveButton, deleteButton, closeButton
        });
        Controls.AddRange(new Control[] { grid, editorPanel, headerPanel });
        UiTheme.Apply(this);
        UiTheme.ApplyHeader(headerPanel);
        ResumeLayout(false);
    }

    private static Label CreateLabel(string text, int x, int y) => new()
    {
        Text = text,
        Location = new Point(x, y),
        AutoSize = true,
        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
        ForeColor = UiTheme.Text
    };

    private static void ConfigureButton(Button button, string name, string text, int x, int width, int tabIndex,
        EventHandler clickHandler)
    {
        button.Name = name;
        button.Text = text;
        button.Location = new Point(x, 199);
        button.Size = new Size(width, 32);
        button.TabIndex = tabIndex;
        button.Click += clickHandler;
    }

    private void LoadCategories(int? categoryIdToSelect = null)
    {
        try
        {
            using var con = Db.GetConnection();
            con.Open();
            using var cmd = new SqlCommand("""
                SELECT id,
                       name AS [Название],
                       ISNULL(description, N'') AS [Описание],
                       CASE WHEN is_active = 1 THEN N'Да' ELSE N'Нет' END AS [Активна],
                       created_at AS [Создана],
                       updated_at AS [Изменена]
                FROM dbo.categories
                ORDER BY name
                """, con);
            var table = new DataTable();
            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(table);

            isLoading = true;
            grid.DataSource = table;
            if (grid.Columns.Contains("id"))
                grid.Columns["id"]!.Visible = false;
            if (grid.Columns.Contains("Описание"))
                grid.Columns["Описание"]!.FillWeight = 170;
            if (grid.Columns.Contains("Создана"))
                grid.Columns["Создана"]!.FillWeight = 95;
            if (grid.Columns.Contains("Изменена"))
                grid.Columns["Изменена"]!.FillWeight = 95;
            if (table.Rows.Count == 0)
                ClearFields();
            else if (grid.Rows.Count > 0)
            {
                int selectedRowIndex = 0;
                if (categoryIdToSelect.HasValue)
                {
                    for (int i = 0; i < table.Rows.Count; i++)
                    {
                        if (Convert.ToInt32(table.Rows[i]["id"]) == categoryIdToSelect.Value)
                        {
                            selectedRowIndex = i;
                            break;
                        }
                    }
                }

                grid.ClearSelection();
                grid.Rows[selectedRowIndex].Selected = true;
                if (grid.Columns.Contains("Название"))
                    grid.CurrentCell = grid.Rows[selectedRowIndex].Cells["Название"];
            }
            selectedId = 0;
            isLoading = false;
            Grid_CurrentCellChanged(grid, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            isLoading = false;
            MessageBox.Show(this, "Не удалось загрузить категории:\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Grid_CurrentCellChanged(object? sender, EventArgs e)
    {
        if (isLoading || !grid.Columns.Contains("id") || grid.CurrentRow is not { } row ||
            row.Cells["id"].Value is not int id || id == selectedId)
            return;

        selectedId = id;
        nameBox.Text = Convert.ToString(row.Cells["Название"].Value);
        descriptionBox.Text = Convert.ToString(row.Cells["Описание"].Value);
        activeCheckBox.Checked = row.Cells["Активна"].Value is "Да";
    }

    private void AddButton_Click(object? sender, EventArgs e)
    {
        grid.CurrentCell = null;
        grid.ClearSelection();
        ClearFields();
        nameBox.Focus();
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        string name = nameBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show(this, "Введите название категории.", "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            nameBox.Focus();
            return;
        }

        try
        {
            using var con = Db.GetConnection();
            con.Open();
            bool isNew = selectedId == 0;
            string sql = isNew
                ? "INSERT INTO dbo.categories (name, description, is_active) VALUES (@name, @description, @active); SELECT CAST(SCOPE_IDENTITY() AS INT);"
                : "UPDATE dbo.categories SET name=@name, description=@description, is_active=@active, updated_at=SYSDATETIME() WHERE id=@id";
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
            cmd.Parameters.Add("@description", SqlDbType.NVarChar, 500).Value =
                string.IsNullOrWhiteSpace(descriptionBox.Text) ? DBNull.Value : descriptionBox.Text.Trim();
            cmd.Parameters.Add("@active", SqlDbType.Bit).Value = activeCheckBox.Checked;
            if (!isNew)
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = selectedId;
            int savedCategoryId;
            if (isNew)
                savedCategoryId = Convert.ToInt32(cmd.ExecuteScalar());
            else
            {
                if (cmd.ExecuteNonQuery() == 0)
                {
                    LoadCategories();
                    MessageBox.Show(this, "Категория уже удалена. Список обновлён.", "Категории",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                savedCategoryId = selectedId;
            }
            LoadCategories(savedCategoryId);
            MessageBox.Show(this, "Категория сохранена.", "Категории",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            MessageBox.Show(this, "Категория с таким названием уже существует.", "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Не удалось сохранить категорию:\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (selectedId == 0) return;
        if (MessageBox.Show(this,
            "Удалить выбранную категорию? Если к ней привязаны лекарства, SQL Server запретит удаление.",
            "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            using var con = Db.GetConnection();
            con.Open();
            using var cmd = new SqlCommand("DELETE FROM dbo.categories WHERE id=@id", con);
            cmd.Parameters.AddWithValue("@id", selectedId);
            cmd.ExecuteNonQuery();
            LoadCategories();
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            MessageBox.Show(this,
                "Нельзя удалить категорию, к которой привязаны лекарства. Снимите флажок активности, чтобы скрыть её из использования.",
                "Категория используется", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Не удалось удалить категорию:\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearFields()
    {
        selectedId = 0;
        nameBox.Clear();
        descriptionBox.Clear();
        activeCheckBox.Checked = true;
    }
}
