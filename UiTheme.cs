using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace SpravochnikLekarya;

internal static class UiTheme
{
    internal static readonly Color Canvas = Color.FromArgb(239, 244, 242);
    internal static readonly Color Surface = Color.White;
    internal static readonly Color Navy = Color.FromArgb(21, 52, 47);
    internal static readonly Color Teal = Color.FromArgb(8, 109, 98);
    internal static readonly Color SoftTeal = Color.FromArgb(225, 241, 236);
    internal static readonly Color Text = Color.FromArgb(37, 58, 54);
    internal static readonly Color Muted = Color.FromArgb(82, 104, 97);
    internal static readonly Color Border = Color.FromArgb(213, 225, 221);

    private static readonly Color Field = Color.FromArgb(250, 252, 251);
    private static readonly Color GridHeader = Color.FromArgb(233, 241, 238);
    private static readonly Color AlternateRow = Color.FromArgb(247, 250, 249);
    private static readonly Color SelectedRow = Color.FromArgb(203, 234, 225);
    private static readonly Color Danger = Color.FromArgb(150, 45, 57);
    private static readonly Font GridFont = new("Segoe UI", 9.5F);
    private static readonly Font GridHeaderFont = new("Segoe UI Semibold", 9.5F);
    private static readonly Lazy<Image?> MedicalHeroImage = new(LoadHeroImage);

    public static void Apply(Form form)
    {
        form.SuspendLayout();
        form.BackColor = Canvas;
        form.ForeColor = Text;
        StyleChildren(form);
        form.ResumeLayout(true);
    }

    public static void ApplyHeader(Panel panel)
    {
        bool isLogin = panel.FindForm() is LoginForm;
        panel.BackColor = isLogin ? Color.FromArgb(9, 34, 39) : Surface;
        if (isLogin)
            panel.Paint += PaintLoginArtwork;
        else
            panel.Paint += PaintBottomBorder;

        foreach (Control control in panel.Controls)
        {
            if (control is not Label label)
                continue;

            bool isSubtitle = label.Name.Contains("subtitle", StringComparison.OrdinalIgnoreCase);
            label.ForeColor = isLogin
                ? isSubtitle ? Color.FromArgb(214, 235, 231) : Color.White
                : isSubtitle ? Muted : Navy;

            if (label.Name == "userLabel")
            {
                label.BackColor = SoftTeal;
                label.Padding = new Padding(panel.LogicalToDeviceUnits(10), 0,
                    panel.LogicalToDeviceUnits(10), 0);
            }
        }
    }

    private static void StyleChildren(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            switch (control)
            {
                case SplitContainer split:
                    split.BackColor = Canvas;
                    break;
                case Panel panel:
                    StylePanel(panel);
                    break;
                case DataGridView grid:
                    ApplyGrid(grid);
                    break;
                case TextBox textBox:
                    textBox.BackColor = Field;
                    textBox.ForeColor = Text;
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                    break;
                case ComboBox comboBox:
                    comboBox.BackColor = Field;
                    comboBox.ForeColor = Text;
                    comboBox.FlatStyle = FlatStyle.Flat;
                    break;
                case RichTextBox richTextBox:
                    richTextBox.BackColor = Surface;
                    richTextBox.ForeColor = Text;
                    break;
                case Button button:
                    ApplyButton(button);
                    break;
                case CheckBox checkBox:
                    checkBox.ForeColor = Text;
                    break;
                case Label label:
                    label.ForeColor = LabelColor(label.Name);
                    break;
            }

            StyleChildren(control);
        }
    }

    private static void StylePanel(Panel panel)
    {
        switch (panel.Name)
        {
            case "editorPanel":
            case "paperPanel":
            case "loginCardPanel":
                panel.BackColor = Surface;
                panel.BorderStyle = BorderStyle.None;
                panel.Paint += PaintFrame;
                break;
            case "searchPanel":
            case "bottomPanel":
                panel.BackColor = Canvas;
                if (panel.Name == "searchPanel")
                    panel.Paint += PaintBottomBorder;
                break;
            case "authPanel":
                panel.BackColor = Canvas;
                break;
            case "columnDivider":
                panel.BackColor = Border;
                break;
        }
    }

    private static Color LabelColor(string name)
    {
        if (name.Contains("title", StringComparison.OrdinalIgnoreCase))
            return Navy;

        return name == "authDescriptionLabel" ||
               name.Contains("subtitle", StringComparison.OrdinalIgnoreCase) ||
               name.Contains("help", StringComparison.OrdinalIgnoreCase) ||
               name.Contains("notice", StringComparison.OrdinalIgnoreCase) ||
               name.Contains("count", StringComparison.OrdinalIgnoreCase)
            ? Muted
            : Text;
    }

    private static void ApplyGrid(DataGridView grid)
    {
        int horizontalPadding = grid.LogicalToDeviceUnits(9);
        var cellPadding = new Padding(horizontalPadding, 0, horizontalPadding, 0);

        grid.EnableHeadersVisualStyles = false;
        grid.BackgroundColor = Surface;
        grid.BorderStyle = BorderStyle.None;
        grid.GridColor = Border;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersDefaultCellStyle.BackColor = GridHeader;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Navy;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = GridHeader;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Navy;
        grid.ColumnHeadersDefaultCellStyle.Font = GridHeaderFont;
        grid.ColumnHeadersDefaultCellStyle.Padding = cellPadding;
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        grid.ColumnHeadersHeight = grid.LogicalToDeviceUnits(42);
        grid.DefaultCellStyle.BackColor = Surface;
        grid.DefaultCellStyle.ForeColor = Text;
        grid.DefaultCellStyle.SelectionBackColor = SelectedRow;
        grid.DefaultCellStyle.SelectionForeColor = Navy;
        grid.DefaultCellStyle.Font = GridFont;
        grid.DefaultCellStyle.Padding = cellPadding;
        grid.AlternatingRowsDefaultCellStyle.BackColor = AlternateRow;
        grid.RowTemplate.Height = grid.LogicalToDeviceUnits(36);
        grid.RowHeadersVisible = false;
        grid.Paint += PaintFrame;
    }

    private static void ApplyButton(Button button)
    {
        bool primary = button.Name is "loginButton" or "searchButton" or "saveButton" or "printButton"
            || (button.Name == "addButton" && button.FindForm() is UsersForm);
        bool danger = button.Name is "deleteButton" or "deleteCategoryButton";
        bool featured = button.Name == "instructionButton";

        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = primary || featured ? 0 : 1;
        button.FlatAppearance.BorderColor = danger ? Color.FromArgb(224, 181, 187) : Border;
        button.Cursor = Cursors.Hand;
        button.UseVisualStyleBackColor = false;
        button.BackColor = primary ? Teal : featured ? SoftTeal : Surface;
        button.ForeColor = primary ? Color.White : danger ? Danger : featured ? Teal : Navy;
        button.FlatAppearance.MouseOverBackColor = primary ? Color.FromArgb(6, 91, 82)
            : danger ? Color.FromArgb(251, 236, 238) : SoftTeal;
        button.FlatAppearance.MouseDownBackColor = primary ? Color.FromArgb(4, 76, 69)
            : danger ? Color.FromArgb(245, 217, 222) : SelectedRow;
    }

    private static void PaintFrame(object? sender, PaintEventArgs e)
    {
        var bounds = ((Control)sender!).ClientRectangle;
        if (bounds.Width < 2 || bounds.Height < 2)
            return;

        using var pen = new Pen(Border);
        e.Graphics.DrawRectangle(pen, 0, 0, bounds.Width - 1, bounds.Height - 1);
    }

    private static void PaintBottomBorder(object? sender, PaintEventArgs e)
    {
        var bounds = ((Control)sender!).ClientRectangle;
        if (bounds.Width == 0 || bounds.Height == 0)
            return;

        using var pen = new Pen(Border);
        e.Graphics.DrawLine(pen, 0, bounds.Height - 1, bounds.Width - 1, bounds.Height - 1);
    }

    private static void PaintLoginArtwork(object? sender, PaintEventArgs e)
    {
        var panel = (Panel)sender!;
        var bounds = panel.ClientRectangle;
        if (bounds.Width == 0 || bounds.Height == 0)
            return;

        if (MedicalHeroImage.Value is Image image)
        {
            float scale = Math.Max((float)bounds.Width / image.Width, (float)bounds.Height / image.Height);
            float width = image.Width * scale;
            float height = image.Height * scale;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.DrawImage(image, new RectangleF(bounds.Right - width, bounds.Bottom - height, width, height));
        }

        using var shade = new LinearGradientBrush(bounds, panel.BackColor, panel.BackColor,
            LinearGradientMode.Vertical)
        {
            InterpolationColors = new ColorBlend
            {
                Colors =
                [
                    Color.FromArgb(176, panel.BackColor),
                    Color.FromArgb(166, panel.BackColor),
                    Color.FromArgb(24, panel.BackColor)
                ],
                Positions = [0F, 0.54F, 1F]
            }
        };
        e.Graphics.FillRectangle(shade, bounds);
    }

    private static Image? LoadHeroImage()
    {
        try
        {
            using Stream? stream = typeof(UiTheme).Assembly.GetManifestResourceStream(
                "SpravochnikLekarya.Assets.medical_hero.png");
            if (stream is null)
                return null;

            using Image source = Image.FromStream(stream);
            return new Bitmap(source);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }
}
