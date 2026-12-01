#nullable enable
#pragma warning disable CS8600 // Resource casts emitted by the Windows Forms designer.

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SpravochnikLekarya;

partial class LoginForm
{
    private IContainer? components = null;
    private Panel headerPanel = null!;
    private Label titleLabel = null!;
    private Label subtitleLabel = null!;
    private Panel authPanel = null!;
    private Panel loginCardPanel = null!;
    private Label authTitleLabel = null!;
    private Label authDescriptionLabel = null!;
    private Label loginLabel = null!;
    private Label passwordLabel = null!;
    private TextBox loginBox = null!;
    private TextBox passwordBox = null!;
    private Button loginButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        ComponentResourceManager resources = new ComponentResourceManager(typeof(LoginForm));
        headerPanel = new Panel();
        subtitleLabel = new Label();
        titleLabel = new Label();
        authPanel = new Panel();
        loginCardPanel = new Panel();
        authTitleLabel = new Label();
        authDescriptionLabel = new Label();
        loginLabel = new Label();
        passwordLabel = new Label();
        loginBox = new TextBox();
        passwordBox = new TextBox();
        loginButton = new Button();
        headerPanel.SuspendLayout();
        authPanel.SuspendLayout();
        loginCardPanel.SuspendLayout();
        SuspendLayout();
        //
        // headerPanel — авторская медицинская иллюстрация
        //
        headerPanel.BackColor = Color.FromArgb(15, 45, 43);
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Controls.Add(subtitleLabel);
        headerPanel.Dock = DockStyle.Left;
        headerPanel.Location = new Point(0, 0);
        headerPanel.Name = "headerPanel";
        headerPanel.Size = new Size(465, 540);
        headerPanel.TabIndex = 0;
        //
        // titleLabel
        //
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 33F, FontStyle.Bold);
        titleLabel.ForeColor = Color.White;
        titleLabel.Location = new Point(40, 111);
        titleLabel.Name = "titleLabel";
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Справочник\nлекаря";
        //
        // subtitleLabel
        //
        subtitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        subtitleLabel.ForeColor = Color.FromArgb(206, 229, 222);
        subtitleLabel.Location = new Point(43, 237);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(350, 48);
        subtitleLabel.TabIndex = 1;
        subtitleLabel.Text = "Единая база медицинских препаратов\nи справочной информации";
        //
        // authPanel
        //
        authPanel.BackColor = Color.FromArgb(243, 248, 246);
        authPanel.Controls.Add(loginCardPanel);
        authPanel.Dock = DockStyle.Fill;
        authPanel.Location = new Point(465, 0);
        authPanel.Name = "authPanel";
        authPanel.Size = new Size(495, 540);
        authPanel.TabIndex = 1;
        //
        // loginCardPanel
        //
        loginCardPanel.BackColor = Color.White;
        loginCardPanel.Controls.Add(authTitleLabel);
        loginCardPanel.Controls.Add(authDescriptionLabel);
        loginCardPanel.Controls.Add(loginLabel);
        loginCardPanel.Controls.Add(loginBox);
        loginCardPanel.Controls.Add(passwordLabel);
        loginCardPanel.Controls.Add(passwordBox);
        loginCardPanel.Controls.Add(loginButton);
        loginCardPanel.Location = new Point(51, 88);
        loginCardPanel.Name = "loginCardPanel";
        loginCardPanel.Size = new Size(392, 364);
        loginCardPanel.TabIndex = 0;
        //
        // authTitleLabel
        //
        authTitleLabel.AutoSize = true;
        authTitleLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        authTitleLabel.ForeColor = Color.FromArgb(15, 45, 43);
        authTitleLabel.Location = new Point(32, 30);
        authTitleLabel.Name = "authTitleLabel";
        authTitleLabel.TabIndex = 1;
        authTitleLabel.Text = "Вход в систему";
        //
        // authDescriptionLabel
        //
        authDescriptionLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        authDescriptionLabel.ForeColor = Color.FromArgb(79, 100, 96);
        authDescriptionLabel.Location = new Point(34, 82);
        authDescriptionLabel.Name = "authDescriptionLabel";
        authDescriptionLabel.Size = new Size(324, 40);
        authDescriptionLabel.TabIndex = 2;
        authDescriptionLabel.Text = "Введите данные учётной записи для продолжения.";
        //
        // loginLabel
        //
        loginLabel.AutoSize = true;
        loginLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        loginLabel.ForeColor = Color.FromArgb(32, 52, 49);
        loginLabel.Location = new Point(34, 132);
        loginLabel.Name = "loginLabel";
        loginLabel.Size = new Size(51, 21);
        loginLabel.TabIndex = 3;
        loginLabel.Text = "Логин";
        //
        // loginBox
        //
        loginBox.Font = new Font("Segoe UI", 11F);
        loginBox.AccessibleName = "Логин";
        loginBox.Location = new Point(34, 155);
        loginBox.MaxLength = 50;
        loginBox.Name = "loginBox";
        loginBox.PlaceholderText = "Введите логин";
        loginBox.Size = new Size(324, 30);
        loginBox.TabIndex = 0;
        //
        // passwordLabel
        //
        passwordLabel.AutoSize = true;
        passwordLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        passwordLabel.ForeColor = Color.FromArgb(32, 52, 49);
        passwordLabel.Location = new Point(34, 204);
        passwordLabel.Name = "passwordLabel";
        passwordLabel.Size = new Size(62, 21);
        passwordLabel.TabIndex = 5;
        passwordLabel.Text = "Пароль";
        //
        // passwordBox
        //
        passwordBox.Font = new Font("Segoe UI", 11F);
        passwordBox.AccessibleName = "Пароль";
        passwordBox.Location = new Point(34, 227);
        passwordBox.Name = "passwordBox";
        passwordBox.PlaceholderText = "Введите пароль";
        passwordBox.Size = new Size(324, 30);
        passwordBox.TabIndex = 1;
        passwordBox.UseSystemPasswordChar = true;
        //
        // loginButton
        //
        loginButton.BackColor = Color.FromArgb(0, 104, 93);
        loginButton.Cursor = Cursors.Hand;
        loginButton.FlatAppearance.BorderSize = 0;
        loginButton.FlatStyle = FlatStyle.Flat;
        loginButton.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        loginButton.ForeColor = Color.White;
        loginButton.Location = new Point(34, 284);
        loginButton.Name = "loginButton";
        loginButton.Size = new Size(324, 46);
        loginButton.TabIndex = 2;
        loginButton.Text = "Войти в справочник";
        loginButton.UseVisualStyleBackColor = false;
        loginButton.Click += LoginClick;
        //
        // LoginForm
        //
        AcceptButton = loginButton;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(243, 248, 246);
        ClientSize = new Size(960, 540);
        Controls.Add(authPanel);
        Controls.Add(headerPanel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Icon = (Icon)resources.GetObject("$this.Icon");
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Справочник лекаря — авторизация";
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        loginCardPanel.ResumeLayout(false);
        loginCardPanel.PerformLayout();
        authPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}
