#nullable enable
#pragma warning disable CS8600 // Resource casts emitted by the Windows Forms designer.

using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SpravochnikLekarya;

partial class UsersForm
{
    private IContainer? components = null;
    private Panel headerPanel = null!;
    private Label titleLabel = null!;
    private Label subtitleLabel = null!;
    private DataGridView grid = null!;
    private Panel editorPanel = null!;
    private Label editorTitleLabel = null!;
    private Label loginLabel = null!;
    private TextBox login = null!;
    private Label passwordLabel = null!;
    private TextBox password = null!;
    private Label roleLabel = null!;
    private ComboBox role = null!;
    private CheckBox active = null!;
    private Button addButton = null!;
    private Button toggleButton = null!;
    private Button refreshButton = null!;
    private Label usersCountLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        ComponentResourceManager resources = new ComponentResourceManager(typeof(UsersForm));
        headerPanel = new Panel();
        titleLabel = new Label();
        subtitleLabel = new Label();
        grid = new DataGridView();
        editorPanel = new Panel();
        editorTitleLabel = new Label();
        loginLabel = new Label();
        login = new TextBox();
        passwordLabel = new Label();
        password = new TextBox();
        roleLabel = new Label();
        role = new ComboBox();
        active = new CheckBox();
        addButton = new Button();
        toggleButton = new Button();
        refreshButton = new Button();
        usersCountLabel = new Label();
        headerPanel.SuspendLayout();
        ((ISupportInitialize)grid).BeginInit();
        editorPanel.SuspendLayout();
        SuspendLayout();
        // 
        // headerPanel
        // 
        headerPanel.BackColor = Color.White;
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Controls.Add(subtitleLabel);
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Location = new Point(0, 0);
        headerPanel.Name = "headerPanel";
        headerPanel.Size = new Size(940, 94);
        headerPanel.TabIndex = 0;
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(22, 54, 48);
        titleLabel.Location = new Point(24, 12);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(465, 47);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Управление пользователями";
        // 
        // subtitleLabel
        // 
        subtitleLabel.AutoSize = true;
        subtitleLabel.Font = new Font("Segoe UI", 10F);
        subtitleLabel.ForeColor = Color.FromArgb(82, 106, 100);
        subtitleLabel.Location = new Point(24, 63);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(435, 23);
        subtitleLabel.TabIndex = 1;
        subtitleLabel.Text = "Создание учётных записей и назначение прав доступа";
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.ColumnHeadersHeight = 38;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.GridColor = Color.FromArgb(219, 228, 226);
        grid.Location = new Point(24, 106);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.RowHeadersWidth = 51;
        grid.RowTemplate.Height = 32;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(892, 274);
        grid.TabIndex = 1;
        // 
        // editorPanel
        // 
        editorPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        editorPanel.BackColor = Color.White;
        editorPanel.Controls.Add(editorTitleLabel);
        editorPanel.Controls.Add(loginLabel);
        editorPanel.Controls.Add(login);
        editorPanel.Controls.Add(passwordLabel);
        editorPanel.Controls.Add(password);
        editorPanel.Controls.Add(roleLabel);
        editorPanel.Controls.Add(role);
        editorPanel.Controls.Add(active);
        editorPanel.Controls.Add(addButton);
        editorPanel.Controls.Add(toggleButton);
        editorPanel.Controls.Add(refreshButton);
        editorPanel.Controls.Add(usersCountLabel);
        editorPanel.Location = new Point(24, 396);
        editorPanel.Name = "editorPanel";
        editorPanel.Size = new Size(892, 200);
        editorPanel.TabIndex = 2;
        // 
        // editorTitleLabel
        // 
        editorTitleLabel.AutoSize = true;
        editorTitleLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        editorTitleLabel.ForeColor = Color.FromArgb(22, 54, 48);
        editorTitleLabel.Location = new Point(16, 12);
        editorTitleLabel.Name = "editorTitleLabel";
        editorTitleLabel.Size = new Size(239, 30);
        editorTitleLabel.TabIndex = 0;
        editorTitleLabel.Text = "Новая учётная запись";
        // 
        // loginLabel
        // 
        loginLabel.AutoSize = true;
        loginLabel.Font = new Font("Segoe UI", 9.4F, FontStyle.Bold);
        loginLabel.ForeColor = Color.FromArgb(57, 73, 91);
        loginLabel.Location = new Point(16, 51);
        loginLabel.Name = "loginLabel";
        loginLabel.Size = new Size(59, 21);
        loginLabel.TabIndex = 1;
        loginLabel.Text = "Логин";
        // 
        // login
        // 
        login.Font = new Font("Segoe UI", 10F);
        login.Location = new Point(16, 76);
        login.MaxLength = 50;
        login.Name = "login";
        login.Size = new Size(220, 30);
        login.TabIndex = 0;
        // 
        // passwordLabel
        // 
        passwordLabel.AutoSize = true;
        passwordLabel.Font = new Font("Segoe UI", 9.4F, FontStyle.Bold);
        passwordLabel.ForeColor = Color.FromArgb(57, 73, 91);
        passwordLabel.Location = new Point(252, 51);
        passwordLabel.Name = "passwordLabel";
        passwordLabel.Size = new Size(198, 21);
        passwordLabel.TabIndex = 2;
        passwordLabel.Text = "Пароль (от 8 символов)";
        // 
        // password
        // 
        password.Font = new Font("Segoe UI", 10F);
        password.Location = new Point(252, 76);
        password.Name = "password";
        password.Size = new Size(236, 30);
        password.TabIndex = 1;
        password.UseSystemPasswordChar = true;
        // 
        // roleLabel
        // 
        roleLabel.AutoSize = true;
        roleLabel.Font = new Font("Segoe UI", 9.4F, FontStyle.Bold);
        roleLabel.ForeColor = Color.FromArgb(57, 73, 91);
        roleLabel.Location = new Point(504, 51);
        roleLabel.Name = "roleLabel";
        roleLabel.Size = new Size(49, 21);
        roleLabel.TabIndex = 3;
        roleLabel.Text = "Роль";
        // 
        // role
        // 
        role.DropDownStyle = ComboBoxStyle.DropDownList;
        role.Font = new Font("Segoe UI", 10F);
        role.FormattingEnabled = true;
        role.Items.AddRange(new object[] { "Admin", "Editor", "Viewer" });
        role.Location = new Point(504, 76);
        role.Name = "role";
        role.Size = new Size(168, 31);
        role.TabIndex = 2;
        // 
        // active
        // 
        active.AutoSize = true;
        active.Checked = true;
        active.CheckState = CheckState.Checked;
        active.Font = new Font("Segoe UI", 9.4F);
        active.Location = new Point(688, 79);
        active.Name = "active";
        active.Size = new Size(91, 25);
        active.TabIndex = 3;
        active.Text = "Активна";
        active.UseVisualStyleBackColor = true;
        // 
        // addButton
        // 
        addButton.BackColor = Color.FromArgb(20, 108, 94);
        addButton.FlatAppearance.BorderSize = 0;
        addButton.FlatStyle = FlatStyle.Flat;
        addButton.Font = new Font("Segoe UI", 9.3F, FontStyle.Bold);
        addButton.ForeColor = Color.White;
        addButton.Location = new Point(16, 119);
        addButton.Name = "addButton";
        addButton.Size = new Size(224, 36);
        addButton.TabIndex = 4;
        addButton.Text = "Создать пользователя";
        addButton.UseVisualStyleBackColor = false;
        addButton.Click += AddButton_Click;
        // 
        // toggleButton
        // 
        toggleButton.BackColor = Color.White;
        toggleButton.FlatAppearance.BorderSize = 0;
        toggleButton.FlatStyle = FlatStyle.Flat;
        toggleButton.Font = new Font("Segoe UI", 9.3F, FontStyle.Bold);
        toggleButton.ForeColor = Color.FromArgb(22, 54, 48);
        toggleButton.Location = new Point(252, 119);
        toggleButton.Name = "toggleButton";
        toggleButton.Size = new Size(208, 36);
        toggleButton.TabIndex = 5;
        toggleButton.Text = "Включить / отключить";
        toggleButton.UseVisualStyleBackColor = false;
        toggleButton.Click += ToggleButton_Click;
        // 
        // refreshButton
        // 
        refreshButton.BackColor = Color.White;
        refreshButton.FlatAppearance.BorderSize = 0;
        refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.Font = new Font("Segoe UI", 9.3F, FontStyle.Bold);
        refreshButton.ForeColor = Color.FromArgb(22, 54, 48);
        refreshButton.Location = new Point(472, 119);
        refreshButton.Name = "refreshButton";
        refreshButton.Size = new Size(168, 36);
        refreshButton.TabIndex = 6;
        refreshButton.Text = "Обновить список";
        refreshButton.UseVisualStyleBackColor = false;
        refreshButton.Click += RefreshButton_Click;
        // 
        // usersCountLabel
        // 
        usersCountLabel.AutoSize = true;
        usersCountLabel.ForeColor = Color.FromArgb(82, 106, 100);
        usersCountLabel.Location = new Point(16, 168);
        usersCountLabel.Name = "usersCountLabel";
        usersCountLabel.Size = new Size(131, 20);
        usersCountLabel.TabIndex = 7;
        usersCountLabel.Text = "Пользователей: 0";
        // 
        // UsersForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(242, 247, 245);
        ClientSize = new Size(940, 620);
        Controls.Add(grid);
        Controls.Add(editorPanel);
        Controls.Add(headerPanel);
        Icon = (Icon)resources.GetObject("$this.Icon");
        MinimumSize = new Size(900, 610);
        Name = "UsersForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Управление пользователями";
        Shown += UsersForm_Shown;
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        ((ISupportInitialize)grid).EndInit();
        editorPanel.ResumeLayout(false);
        editorPanel.PerformLayout();
        ResumeLayout(false);
    }
}
