#nullable enable
#pragma warning disable CS8600 // Resource casts emitted by the Windows Forms designer.

using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SpravochnikLekarya;

partial class MainForm
{
    private IContainer? components = null;
    private Panel headerPanel = null!;
    private Label mainTitleLabel = null!;
    private Label headerSubtitleLabel = null!;
    private Label userLabel = null!;
    private Panel searchPanel = null!;
    private TextBox searchBox = null!;
    private Button searchButton = null!;
    private Button resetButton = null!;
    private Label countLabel = null!;
    private SplitContainer mainSplit = null!;
    private DataGridView grid = null!;
    private Panel editorPanel = null!;
    private Label editorTitleLabel = null!;
    private Label editorHelpLabel = null!;
    private Label nameBoxLabel = null!;
    private TextBox nameBox = null!;
    private Label ingredientBoxLabel = null!;
    private TextBox ingredientBox = null!;
    private Label categoryBoxLabel = null!;
    private ComboBox categoryBox = null!;
    private Button manageCategoriesButton = null!;
    private Label descriptionBoxLabel = null!;
    private TextBox descriptionBox = null!;
    private Label indicationsBoxLabel = null!;
    private TextBox indicationsBox = null!;
    private Label contraindicationsBoxLabel = null!;
    private TextBox contraindicationsBox = null!;
    private Label instructionsBoxLabel = null!;
    private TextBox instructionsBox = null!;
    private Button addButton = null!;
    private Button saveButton = null!;
    private Button deleteButton = null!;
    private Button clearButton = null!;
    private Button usersButton = null!;
    private Button instructionButton = null!;
    private Label noticeLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        ComponentResourceManager resources = new ComponentResourceManager(typeof(MainForm));
        headerPanel = new Panel();
        mainTitleLabel = new Label();
        headerSubtitleLabel = new Label();
        userLabel = new Label();
        searchPanel = new Panel();
        searchBox = new TextBox();
        searchButton = new Button();
        resetButton = new Button();
        usersButton = new Button();
        countLabel = new Label();
        mainSplit = new SplitContainer();
        grid = new DataGridView();
        editorPanel = new Panel();
        editorTitleLabel = new Label();
        editorHelpLabel = new Label();
        nameBoxLabel = new Label();
        nameBox = new TextBox();
        ingredientBoxLabel = new Label();
        ingredientBox = new TextBox();
        categoryBoxLabel = new Label();
        categoryBox = new ComboBox();
        manageCategoriesButton = new Button();
        descriptionBoxLabel = new Label();
        descriptionBox = new TextBox();
        indicationsBoxLabel = new Label();
        indicationsBox = new TextBox();
        contraindicationsBoxLabel = new Label();
        contraindicationsBox = new TextBox();
        instructionsBoxLabel = new Label();
        instructionsBox = new TextBox();
        addButton = new Button();
        saveButton = new Button();
        deleteButton = new Button();
        clearButton = new Button();
        instructionButton = new Button();
        noticeLabel = new Label();
        headerPanel.SuspendLayout();
        searchPanel.SuspendLayout();
        ((ISupportInitialize)mainSplit).BeginInit();
        mainSplit.Panel1.SuspendLayout();
        mainSplit.Panel2.SuspendLayout();
        mainSplit.SuspendLayout();
        ((ISupportInitialize)grid).BeginInit();
        editorPanel.SuspendLayout();
        SuspendLayout();
        // 
        // headerPanel
        // 
        headerPanel.BackColor = Color.White;
        headerPanel.Controls.Add(mainTitleLabel);
        headerPanel.Controls.Add(headerSubtitleLabel);
        headerPanel.Controls.Add(userLabel);
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Location = new Point(0, 0);
        headerPanel.Name = "headerPanel";
        headerPanel.Size = new Size(1280, 94);
        headerPanel.TabIndex = 0;
        // 
        // mainTitleLabel
        // 
        mainTitleLabel.AutoSize = true;
        mainTitleLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        mainTitleLabel.ForeColor = Color.FromArgb(21, 52, 47);
        mainTitleLabel.Location = new Point(24, 10);
        mainTitleLabel.Name = "mainTitleLabel";
        mainTitleLabel.Size = new Size(399, 46);
        mainTitleLabel.TabIndex = 0;
        mainTitleLabel.Text = "Справочник лекаря";
        // 
        // headerSubtitleLabel
        // 
        headerSubtitleLabel.AutoSize = true;
        headerSubtitleLabel.Font = new Font("Segoe UI", 9.5F);
        headerSubtitleLabel.ForeColor = Color.FromArgb(82, 104, 97);
        headerSubtitleLabel.Location = new Point(26, 63);
        headerSubtitleLabel.Name = "headerSubtitleLabel";
        headerSubtitleLabel.Size = new Size(253, 21);
        headerSubtitleLabel.TabIndex = 1;
        headerSubtitleLabel.Text = "Каталог медицинских препаратов";
        // 
        // userLabel
        // 
        userLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        userLabel.AutoEllipsis = true;
        userLabel.Font = new Font("Segoe UI", 9.5F);
        userLabel.ForeColor = Color.FromArgb(21, 52, 47);
        userLabel.Location = new Point(886, 29);
        userLabel.Name = "userLabel";
        userLabel.Size = new Size(370, 36);
        userLabel.TabIndex = 2;
        userLabel.Text = "Пользователь: просмотр  |  Роль: просмотр";
        userLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // searchPanel
        // 
        searchPanel.BackColor = Color.White;
        searchPanel.Controls.Add(searchBox);
        searchPanel.Controls.Add(searchButton);
        searchPanel.Controls.Add(resetButton);
        searchPanel.Controls.Add(usersButton);
        searchPanel.Controls.Add(countLabel);
        searchPanel.Dock = DockStyle.Top;
        searchPanel.Location = new Point(0, 94);
        searchPanel.Name = "searchPanel";
        searchPanel.Size = new Size(1280, 68);
        searchPanel.TabIndex = 1;
        // 
        // searchBox
        // 
        searchBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        searchBox.BorderStyle = BorderStyle.FixedSingle;
        searchBox.Font = new Font("Segoe UI", 10.5F);
        searchBox.Location = new Point(24, 20);
        searchBox.Name = "searchBox";
        searchBox.PlaceholderText = "Название, действующее вещество или категория...";
        searchBox.Size = new Size(600, 31);
        searchBox.TabIndex = 0;
        searchBox.KeyDown += SearchBox_KeyDown;
        // 
        // searchButton
        // 
        searchButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        searchButton.BackColor = Color.FromArgb(8, 109, 98);
        searchButton.FlatAppearance.BorderSize = 0;
        searchButton.FlatStyle = FlatStyle.Flat;
        searchButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        searchButton.ForeColor = Color.White;
        searchButton.Location = new Point(632, 15);
        searchButton.Name = "searchButton";
        searchButton.Size = new Size(104, 38);
        searchButton.TabIndex = 1;
        searchButton.Text = "Найти";
        searchButton.UseVisualStyleBackColor = false;
        searchButton.Click += SearchButton_Click;
        // 
        // resetButton
        // 
        resetButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        resetButton.BackColor = Color.White;
        resetButton.FlatStyle = FlatStyle.Flat;
        resetButton.ForeColor = Color.FromArgb(21, 52, 47);
        resetButton.Location = new Point(744, 15);
        resetButton.Name = "resetButton";
        resetButton.Size = new Size(112, 38);
        resetButton.TabIndex = 2;
        resetButton.Text = "Сбросить";
        resetButton.UseVisualStyleBackColor = false;
        resetButton.Click += ResetButton_Click;
        // 
        // usersButton
        // 
        usersButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        usersButton.BackColor = Color.FromArgb(225, 241, 236);
        usersButton.FlatAppearance.BorderSize = 0;
        usersButton.FlatStyle = FlatStyle.Flat;
        usersButton.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
        usersButton.ForeColor = Color.FromArgb(21, 52, 47);
        usersButton.Location = new Point(922, 15);
        usersButton.Name = "usersButton";
        usersButton.Size = new Size(146, 38);
        usersButton.TabIndex = 8;
        usersButton.Text = "Пользователи";
        usersButton.UseVisualStyleBackColor = false;
        usersButton.Click += UsersButton_Click;
        // 
        // countLabel
        // 
        countLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        countLabel.Font = new Font("Segoe UI", 9F);
        countLabel.ForeColor = Color.FromArgb(82, 104, 97);
        countLabel.Location = new Point(1084, 15);
        countLabel.Name = "countLabel";
        countLabel.Size = new Size(172, 38);
        countLabel.TabIndex = 3;
        countLabel.Text = "Найдено препаратов: 0";
        countLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // mainSplit
        // 
        mainSplit.BackColor = Color.FromArgb(239, 244, 242);
        mainSplit.Dock = DockStyle.Fill;
        mainSplit.FixedPanel = FixedPanel.Panel2;
        mainSplit.Location = new Point(0, 162);
        mainSplit.Name = "mainSplit";
        // 
        // mainSplit.Panel1
        // 
        mainSplit.Panel1.Controls.Add(grid);
        mainSplit.Panel1.Padding = new Padding(24, 14, 4, 18);
        mainSplit.Panel1MinSize = 360;
        // 
        // mainSplit.Panel2
        // 
        mainSplit.Panel2.Controls.Add(editorPanel);
        mainSplit.Panel2.Padding = new Padding(4, 14, 24, 18);
        mainSplit.Panel2MinSize = 430;
        mainSplit.Size = new Size(1280, 598);
        mainSplit.SplitterDistance = 750;
        mainSplit.SplitterWidth = 8;
        mainSplit.TabIndex = 2;
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.ColumnHeadersHeight = 38;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.Dock = DockStyle.Fill;
        grid.GridColor = Color.FromArgb(230, 238, 245);
        grid.Location = new Point(24, 14);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.RowHeadersWidth = 51;
        grid.RowTemplate.Height = 32;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(722, 566);
        grid.TabIndex = 0;
        grid.CurrentCellChanged += Grid_CurrentCellChanged;
        // 
        // editorPanel
        // 
        editorPanel.AutoScroll = true;
        editorPanel.AutoScrollMinSize = new Size(0, 830);
        editorPanel.BackColor = Color.White;
        editorPanel.Controls.Add(editorTitleLabel);
        editorPanel.Controls.Add(editorHelpLabel);
        editorPanel.Controls.Add(nameBoxLabel);
        editorPanel.Controls.Add(nameBox);
        editorPanel.Controls.Add(ingredientBoxLabel);
        editorPanel.Controls.Add(ingredientBox);
        editorPanel.Controls.Add(categoryBoxLabel);
        editorPanel.Controls.Add(categoryBox);
        editorPanel.Controls.Add(manageCategoriesButton);
        editorPanel.Controls.Add(descriptionBoxLabel);
        editorPanel.Controls.Add(descriptionBox);
        editorPanel.Controls.Add(indicationsBoxLabel);
        editorPanel.Controls.Add(indicationsBox);
        editorPanel.Controls.Add(contraindicationsBoxLabel);
        editorPanel.Controls.Add(contraindicationsBox);
        editorPanel.Controls.Add(instructionsBoxLabel);
        editorPanel.Controls.Add(instructionsBox);
        editorPanel.Controls.Add(addButton);
        editorPanel.Controls.Add(saveButton);
        editorPanel.Controls.Add(deleteButton);
        editorPanel.Controls.Add(clearButton);
        editorPanel.Controls.Add(instructionButton);
        editorPanel.Controls.Add(noticeLabel);
        editorPanel.Dock = DockStyle.Fill;
        editorPanel.Location = new Point(4, 14);
        editorPanel.Name = "editorPanel";
        editorPanel.Size = new Size(494, 566);
        editorPanel.TabIndex = 0;
        // 
        // editorTitleLabel
        // 
        editorTitleLabel.AutoSize = true;
        editorTitleLabel.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        editorTitleLabel.ForeColor = Color.FromArgb(21, 52, 47);
        editorTitleLabel.Location = new Point(20, 16);
        editorTitleLabel.Name = "editorTitleLabel";
        editorTitleLabel.Size = new Size(289, 37);
        editorTitleLabel.TabIndex = 0;
        editorTitleLabel.Text = "Карточка препарата";
        // 
        // editorHelpLabel
        // 
        editorHelpLabel.AutoSize = true;
        editorHelpLabel.Font = new Font("Segoe UI", 9F);
        editorHelpLabel.ForeColor = Color.FromArgb(82, 104, 97);
        editorHelpLabel.Location = new Point(20, 54);
        editorHelpLabel.Name = "editorHelpLabel";
        editorHelpLabel.Size = new Size(339, 20);
        editorHelpLabel.TabIndex = 1;
        editorHelpLabel.Text = "Выберите препарат слева или добавьте новый";
        // 
        // nameBoxLabel
        // 
        nameBoxLabel.AutoSize = true;
        nameBoxLabel.Font = new Font("Segoe UI", 9.4F, FontStyle.Bold);
        nameBoxLabel.ForeColor = Color.FromArgb(37, 58, 54);
        nameBoxLabel.Location = new Point(20, 86);
        nameBoxLabel.Name = "nameBoxLabel";
        nameBoxLabel.Size = new Size(173, 21);
        nameBoxLabel.TabIndex = 2;
        nameBoxLabel.Text = "Название препарата";
        // 
        // nameBox
        // 
        nameBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        nameBox.Font = new Font("Segoe UI", 10F);
        nameBox.Location = new Point(20, 110);
        nameBox.MaxLength = 150;
        nameBox.Name = "nameBox";
        nameBox.Size = new Size(436, 30);
        nameBox.TabIndex = 1;
        // 
        // ingredientBoxLabel
        // 
        ingredientBoxLabel.AutoSize = true;
        ingredientBoxLabel.Font = new Font("Segoe UI", 9.4F, FontStyle.Bold);
        ingredientBoxLabel.ForeColor = Color.FromArgb(37, 58, 54);
        ingredientBoxLabel.Location = new Point(20, 152);
        ingredientBoxLabel.Name = "ingredientBoxLabel";
        ingredientBoxLabel.Size = new Size(199, 21);
        ingredientBoxLabel.TabIndex = 3;
        ingredientBoxLabel.Text = "Действующее вещество";
        // 
        // ingredientBox
        // 
        ingredientBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        ingredientBox.Font = new Font("Segoe UI", 10F);
        ingredientBox.Location = new Point(20, 176);
        ingredientBox.MaxLength = 200;
        ingredientBox.Name = "ingredientBox";
        ingredientBox.Size = new Size(436, 30);
        ingredientBox.TabIndex = 2;
        // 
        // categoryBoxLabel
        // 
        categoryBoxLabel.AutoSize = true;
        categoryBoxLabel.Font = new Font("Segoe UI", 9.4F, FontStyle.Bold);
        categoryBoxLabel.ForeColor = Color.FromArgb(37, 58, 54);
        categoryBoxLabel.Location = new Point(20, 218);
        categoryBoxLabel.Name = "categoryBoxLabel";
        categoryBoxLabel.Size = new Size(91, 21);
        categoryBoxLabel.TabIndex = 4;
        categoryBoxLabel.Text = "Категория";
        // 
        // categoryBox
        // 
        categoryBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        categoryBox.DropDownStyle = ComboBoxStyle.DropDownList;
        categoryBox.Font = new Font("Segoe UI", 10F);
        categoryBox.FormattingEnabled = true;
        categoryBox.Location = new Point(20, 242);
        categoryBox.Name = "categoryBox";
        categoryBox.Size = new Size(314, 31);
        categoryBox.TabIndex = 3;
        // 
        // manageCategoriesButton
        // 
        manageCategoriesButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        manageCategoriesButton.BackColor = Color.FromArgb(225, 241, 236);
        manageCategoriesButton.FlatAppearance.BorderSize = 0;
        manageCategoriesButton.FlatStyle = FlatStyle.Flat;
        manageCategoriesButton.Font = new Font("Segoe UI", 8.4F, FontStyle.Bold);
        manageCategoriesButton.ForeColor = Color.FromArgb(21, 52, 47);
        manageCategoriesButton.Location = new Point(342, 242);
        manageCategoriesButton.Name = "manageCategoriesButton";
        manageCategoriesButton.Size = new Size(114, 31);
        manageCategoriesButton.TabIndex = 4;
        manageCategoriesButton.Text = "Категории...";
        manageCategoriesButton.UseVisualStyleBackColor = false;
        manageCategoriesButton.Click += ManageCategoriesButton_Click;
        // 
        // descriptionBoxLabel
        // 
        descriptionBoxLabel.AutoSize = true;
        descriptionBoxLabel.Font = new Font("Segoe UI", 9.4F, FontStyle.Bold);
        descriptionBoxLabel.ForeColor = Color.FromArgb(37, 58, 54);
        descriptionBoxLabel.Location = new Point(20, 288);
        descriptionBoxLabel.Name = "descriptionBoxLabel";
        descriptionBoxLabel.Size = new Size(88, 21);
        descriptionBoxLabel.TabIndex = 5;
        descriptionBoxLabel.Text = "Описание";
        // 
        // descriptionBox
        // 
        descriptionBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        descriptionBox.Font = new Font("Segoe UI", 10F);
        descriptionBox.Location = new Point(20, 312);
        descriptionBox.Multiline = true;
        descriptionBox.Name = "descriptionBox";
        descriptionBox.ScrollBars = ScrollBars.Vertical;
        descriptionBox.Size = new Size(436, 62);
        descriptionBox.TabIndex = 4;
        // 
        // indicationsBoxLabel
        // 
        indicationsBoxLabel.AutoSize = true;
        indicationsBoxLabel.Font = new Font("Segoe UI", 9.4F, FontStyle.Bold);
        indicationsBoxLabel.ForeColor = Color.FromArgb(37, 58, 54);
        indicationsBoxLabel.Location = new Point(20, 388);
        indicationsBoxLabel.Name = "indicationsBoxLabel";
        indicationsBoxLabel.Size = new Size(96, 21);
        indicationsBoxLabel.TabIndex = 6;
        indicationsBoxLabel.Text = "Показания";
        // 
        // indicationsBox
        // 
        indicationsBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        indicationsBox.Font = new Font("Segoe UI", 10F);
        indicationsBox.Location = new Point(20, 412);
        indicationsBox.Multiline = true;
        indicationsBox.Name = "indicationsBox";
        indicationsBox.ScrollBars = ScrollBars.Vertical;
        indicationsBox.Size = new Size(436, 62);
        indicationsBox.TabIndex = 5;
        // 
        // contraindicationsBoxLabel
        // 
        contraindicationsBoxLabel.AutoSize = true;
        contraindicationsBoxLabel.Font = new Font("Segoe UI", 9.4F, FontStyle.Bold);
        contraindicationsBoxLabel.ForeColor = Color.FromArgb(37, 58, 54);
        contraindicationsBoxLabel.Location = new Point(20, 488);
        contraindicationsBoxLabel.Name = "contraindicationsBoxLabel";
        contraindicationsBoxLabel.Size = new Size(162, 21);
        contraindicationsBoxLabel.TabIndex = 7;
        contraindicationsBoxLabel.Text = "Противопоказания";
        // 
        // contraindicationsBox
        // 
        contraindicationsBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        contraindicationsBox.Font = new Font("Segoe UI", 10F);
        contraindicationsBox.Location = new Point(20, 512);
        contraindicationsBox.Multiline = true;
        contraindicationsBox.Name = "contraindicationsBox";
        contraindicationsBox.ScrollBars = ScrollBars.Vertical;
        contraindicationsBox.Size = new Size(436, 62);
        contraindicationsBox.TabIndex = 6;
        // 
        // instructionsBoxLabel
        // 
        instructionsBoxLabel.AutoSize = true;
        instructionsBoxLabel.Font = new Font("Segoe UI", 9.4F, FontStyle.Bold);
        instructionsBoxLabel.ForeColor = Color.FromArgb(37, 58, 54);
        instructionsBoxLabel.Location = new Point(20, 588);
        instructionsBoxLabel.Name = "instructionsBoxLabel";
        instructionsBoxLabel.Size = new Size(237, 21);
        instructionsBoxLabel.TabIndex = 8;
        instructionsBoxLabel.Text = "Инструкция по применению";
        // 
        // instructionsBox
        // 
        instructionsBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        instructionsBox.Font = new Font("Segoe UI", 10F);
        instructionsBox.Location = new Point(20, 612);
        instructionsBox.Multiline = true;
        instructionsBox.Name = "instructionsBox";
        instructionsBox.ScrollBars = ScrollBars.Vertical;
        instructionsBox.Size = new Size(436, 62);
        instructionsBox.TabIndex = 7;
        // 
        // addButton
        // 
        addButton.BackColor = Color.White;
        addButton.FlatAppearance.BorderSize = 0;
        addButton.FlatStyle = FlatStyle.Flat;
        addButton.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
        addButton.ForeColor = Color.FromArgb(21, 52, 47);
        addButton.Location = new Point(20, 692);
        addButton.Name = "addButton";
        addButton.Size = new Size(104, 38);
        addButton.TabIndex = 8;
        addButton.Text = "Добавить";
        addButton.UseVisualStyleBackColor = false;
        addButton.Click += AddButton_Click;
        // 
        // saveButton
        // 
        saveButton.BackColor = Color.FromArgb(8, 109, 98);
        saveButton.FlatAppearance.BorderSize = 0;
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
        saveButton.ForeColor = Color.White;
        saveButton.Location = new Point(132, 692);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(112, 38);
        saveButton.TabIndex = 8;
        saveButton.Text = "Сохранить";
        saveButton.UseVisualStyleBackColor = false;
        saveButton.Click += SaveButton_Click;
        // 
        // deleteButton
        // 
        deleteButton.BackColor = Color.FromArgb(255, 248, 248);
        deleteButton.FlatAppearance.BorderSize = 0;
        deleteButton.FlatStyle = FlatStyle.Flat;
        deleteButton.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
        deleteButton.ForeColor = Color.FromArgb(139, 49, 59);
        deleteButton.Location = new Point(252, 692);
        deleteButton.Name = "deleteButton";
        deleteButton.Size = new Size(104, 38);
        deleteButton.TabIndex = 8;
        deleteButton.Text = "Удалить";
        deleteButton.UseVisualStyleBackColor = false;
        deleteButton.Click += DeleteButton_Click;
        // 
        // clearButton
        // 
        clearButton.BackColor = Color.White;
        clearButton.FlatAppearance.BorderSize = 0;
        clearButton.FlatStyle = FlatStyle.Flat;
        clearButton.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
        clearButton.ForeColor = Color.FromArgb(21, 52, 47);
        clearButton.Location = new Point(20, 738);
        clearButton.Name = "clearButton";
        clearButton.Size = new Size(104, 38);
        clearButton.TabIndex = 8;
        clearButton.Text = "Очистить";
        clearButton.UseVisualStyleBackColor = false;
        clearButton.Click += ClearButton_Click;
        // 
        // instructionButton
        // 
        instructionButton.BackColor = Color.FromArgb(225, 241, 236);
        instructionButton.FlatAppearance.BorderSize = 0;
        instructionButton.FlatStyle = FlatStyle.Flat;
        instructionButton.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
        instructionButton.ForeColor = Color.FromArgb(21, 52, 47);
        instructionButton.Location = new Point(132, 738);
        instructionButton.Name = "instructionButton";
        instructionButton.Size = new Size(224, 38);
        instructionButton.TabIndex = 9;
        instructionButton.Text = "Открыть инструкцию";
        instructionButton.UseVisualStyleBackColor = false;
        instructionButton.Click += InstructionButton_Click;
        // 
        // noticeLabel
        // 
        noticeLabel.AutoSize = true;
        noticeLabel.Font = new Font("Segoe UI", 8.2F);
        noticeLabel.ForeColor = Color.FromArgb(82, 104, 97);
        noticeLabel.Location = new Point(20, 790);
        noticeLabel.Name = "noticeLabel";
        noticeLabel.Size = new Size(262, 19);
        noticeLabel.TabIndex = 10;
        noticeLabel.Text = "Данные хранятся в Microsoft SQL Server";
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(239, 244, 242);
        ClientSize = new Size(1280, 760);
        Controls.Add(mainSplit);
        Controls.Add(searchPanel);
        Controls.Add(headerPanel);
        Icon = (Icon)resources.GetObject("$this.Icon");
        MinimumSize = new Size(1000, 600);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Справочник лекаря";
        WindowState = FormWindowState.Maximized;
        Shown += MainForm_Shown;
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        searchPanel.ResumeLayout(false);
        searchPanel.PerformLayout();
        mainSplit.Panel1.ResumeLayout(false);
        mainSplit.Panel2.ResumeLayout(false);
        ((ISupportInitialize)mainSplit).EndInit();
        mainSplit.ResumeLayout(false);
        ((ISupportInitialize)grid).EndInit();
        editorPanel.ResumeLayout(false);
        editorPanel.PerformLayout();
        ResumeLayout(false);
    }
}
