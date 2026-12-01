#nullable enable
#pragma warning disable CS8600 // Resource casts emitted by the Windows Forms designer.

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SpravochnikLekarya;

partial class InstructionForm
{
    private IContainer? components = null;
    private Panel headerPanel = null!;
    private Label titleLabel = null!;
    private Label subtitleLabel = null!;
    private Panel paperPanel = null!;
    private TableLayoutPanel columnsLayout = null!;
    private RichTextBox leftColumnBox = null!;
    private RichTextBox rightColumnBox = null!;
    private Panel columnDivider = null!;
    private Panel bottomPanel = null!;
    private Button previewButton = null!;
    private Button printButton = null!;
    private Button savePdfButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            DisposeCustomResources();
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        ComponentResourceManager resources = new ComponentResourceManager(typeof(InstructionForm));
        headerPanel = new Panel();
        subtitleLabel = new Label();
        titleLabel = new Label();
        paperPanel = new Panel();
        columnsLayout = new TableLayoutPanel();
        leftColumnBox = new RichTextBox();
        columnDivider = new Panel();
        rightColumnBox = new RichTextBox();
        bottomPanel = new Panel();
        savePdfButton = new Button();
        previewButton = new Button();
        printButton = new Button();
        headerPanel.SuspendLayout();
        paperPanel.SuspendLayout();
        columnsLayout.SuspendLayout();
        bottomPanel.SuspendLayout();
        SuspendLayout();
        // 
        // headerPanel
        // 
        headerPanel.BackColor = Color.White;
        headerPanel.Controls.Add(subtitleLabel);
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Location = new Point(0, 0);
        headerPanel.Name = "headerPanel";
        headerPanel.Padding = new Padding(32, 10, 32, 10);
        headerPanel.Size = new Size(1040, 98);
        headerPanel.TabIndex = 2;
        // 
        // subtitleLabel
        // 
        subtitleLabel.AutoEllipsis = true;
        subtitleLabel.Dock = DockStyle.Top;
        subtitleLabel.Font = new Font("Segoe UI", 9.5F);
        subtitleLabel.ForeColor = Color.FromArgb(82, 104, 97);
        subtitleLabel.Location = new Point(32, 56);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(976, 26);
        subtitleLabel.TabIndex = 0;
        subtitleLabel.Text = "ЛИСТОК-ВКЛАДЫШ ";
        subtitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // titleLabel
        // 
        titleLabel.AutoEllipsis = true;
        titleLabel.Dock = DockStyle.Top;
        titleLabel.Font = new Font("Segoe UI Semibold", 23F);
        titleLabel.ForeColor = Color.FromArgb(21, 52, 47);
        titleLabel.Location = new Point(32, 10);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(976, 46);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "Название препарата";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // paperPanel
        // 
        paperPanel.BackColor = Color.White;
        paperPanel.BorderStyle = BorderStyle.FixedSingle;
        paperPanel.Controls.Add(columnsLayout);
        paperPanel.Dock = DockStyle.Fill;
        paperPanel.Location = new Point(0, 98);
        paperPanel.Name = "paperPanel";
        paperPanel.Padding = new Padding(32, 24, 32, 24);
        paperPanel.Size = new Size(1040, 552);
        paperPanel.TabIndex = 0;
        // 
        // columnsLayout
        // 
        columnsLayout.BackColor = Color.White;
        columnsLayout.ColumnCount = 3;
        columnsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        columnsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 1F));
        columnsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        columnsLayout.Controls.Add(leftColumnBox, 0, 0);
        columnsLayout.Controls.Add(columnDivider, 1, 0);
        columnsLayout.Controls.Add(rightColumnBox, 2, 0);
        columnsLayout.Dock = DockStyle.Fill;
        columnsLayout.Location = new Point(33, 25);
        columnsLayout.Margin = new Padding(0);
        columnsLayout.Name = "columnsLayout";
        columnsLayout.RowCount = 1;
        columnsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        columnsLayout.Size = new Size(974, 502);
        columnsLayout.TabIndex = 0;
        // 
        // leftColumnBox
        // 
        leftColumnBox.BackColor = Color.White;
        leftColumnBox.BorderStyle = BorderStyle.None;
        leftColumnBox.Dock = DockStyle.Fill;
        leftColumnBox.Font = new Font("Segoe UI", 9.5F);
        leftColumnBox.Location = new Point(0, 0);
        leftColumnBox.Margin = new Padding(0, 0, 20, 0);
        leftColumnBox.Name = "leftColumnBox";
        leftColumnBox.ReadOnly = true;
        leftColumnBox.ScrollBars = RichTextBoxScrollBars.Vertical;
        leftColumnBox.Size = new Size(466, 502);
        leftColumnBox.TabIndex = 0;
        leftColumnBox.Text = "";
        // 
        // columnDivider
        // 
        columnDivider.BackColor = Color.FromArgb(213, 225, 221);
        columnDivider.Dock = DockStyle.Fill;
        columnDivider.Location = new Point(486, 0);
        columnDivider.Margin = new Padding(0);
        columnDivider.Name = "columnDivider";
        columnDivider.Size = new Size(1, 502);
        columnDivider.TabIndex = 1;
        // 
        // rightColumnBox
        // 
        rightColumnBox.BackColor = Color.White;
        rightColumnBox.BorderStyle = BorderStyle.None;
        rightColumnBox.Dock = DockStyle.Fill;
        rightColumnBox.Font = new Font("Segoe UI", 9.5F);
        rightColumnBox.Location = new Point(507, 0);
        rightColumnBox.Margin = new Padding(20, 0, 0, 0);
        rightColumnBox.Name = "rightColumnBox";
        rightColumnBox.ReadOnly = true;
        rightColumnBox.ScrollBars = RichTextBoxScrollBars.Vertical;
        rightColumnBox.Size = new Size(467, 502);
        rightColumnBox.TabIndex = 2;
        rightColumnBox.Text = "";
        // 
        // bottomPanel
        // 
        bottomPanel.BackColor = Color.FromArgb(239, 244, 242);
        bottomPanel.Controls.Add(savePdfButton);
        bottomPanel.Controls.Add(previewButton);
        bottomPanel.Controls.Add(printButton);
        bottomPanel.Dock = DockStyle.Bottom;
        bottomPanel.Location = new Point(0, 650);
        bottomPanel.Name = "bottomPanel";
        bottomPanel.Padding = new Padding(32, 14, 32, 14);
        bottomPanel.Size = new Size(1040, 70);
        bottomPanel.TabIndex = 1;
        // 
        // savePdfButton
        // 
        savePdfButton.BackColor = Color.White;
        savePdfButton.FlatAppearance.BorderSize = 0;
        savePdfButton.FlatStyle = FlatStyle.Flat;
        savePdfButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        savePdfButton.ForeColor = Color.FromArgb(21, 52, 47);
        savePdfButton.Location = new Point(352, 14);
        savePdfButton.Name = "savePdfButton";
        savePdfButton.Size = new Size(150, 42);
        savePdfButton.TabIndex = 3;
        savePdfButton.Text = "Сохранить PDF";
        savePdfButton.UseVisualStyleBackColor = false;
        savePdfButton.Click += SavePdfButton_Click;
        // 
        // previewButton
        // 
        previewButton.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        previewButton.BackColor = Color.White;
        previewButton.FlatAppearance.BorderSize = 0;
        previewButton.FlatStyle = FlatStyle.Flat;
        previewButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        previewButton.Location = new Point(32, 14);
        previewButton.Name = "previewButton";
        previewButton.Size = new Size(168, 42);
        previewButton.TabIndex = 1;
        previewButton.Text = "Предпросмотр";
        previewButton.UseVisualStyleBackColor = false;
        previewButton.Click += PreviewButton_Click;
        // 
        // printButton
        // 
        printButton.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        printButton.BackColor = Color.FromArgb(8, 109, 98);
        printButton.FlatAppearance.BorderSize = 0;
        printButton.FlatStyle = FlatStyle.Flat;
        printButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        printButton.ForeColor = Color.White;
        printButton.Location = new Point(212, 14);
        printButton.Name = "printButton";
        printButton.Size = new Size(128, 42);
        printButton.TabIndex = 2;
        printButton.Text = "Печать";
        printButton.UseVisualStyleBackColor = false;
        printButton.Click += PrintButton_Click;
        // 
        // InstructionForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(239, 244, 242);
        ClientSize = new Size(1040, 720);
        Controls.Add(paperPanel);
        Controls.Add(bottomPanel);
        Controls.Add(headerPanel);
        Icon = (Icon)resources.GetObject("$this.Icon");
        MinimumSize = new Size(860, 620);
        Name = "InstructionForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Листок-вкладыш";
        headerPanel.ResumeLayout(false);
        paperPanel.ResumeLayout(false);
        columnsLayout.ResumeLayout(false);
        bottomPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}
