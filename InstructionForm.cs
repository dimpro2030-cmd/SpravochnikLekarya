using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace SpravochnikLekarya;

public partial class InstructionForm : Form
{
    private sealed record LeafletSection(string Heading, string Body);

    private readonly MedicineInstructionData data;
    private readonly PrintDocument printDocument = new();
    private readonly Font printTitleFont = new("Times New Roman", 15F, FontStyle.Bold);
    private readonly Font printSubtitleFont = new("Times New Roman", 9F, FontStyle.Regular);
    private readonly Font printHeadingFont = new("Times New Roman", 10F, FontStyle.Bold);
    private readonly Font printBodyFont = new("Times New Roman", 9F, FontStyle.Regular);
    private readonly List<LeafletSection> leftSections = new();
    private readonly List<LeafletSection> rightSections = new();
    private readonly List<LeafletSection> allPrintSections;
    private int printSectionIndex;
    private int printCharOffset;
    private bool printHeadingPending = true;

    // Пустой конструктор нужен для открытия формы в Visual Studio Designer.
    public InstructionForm() : this(new MedicineInstructionData { Name = "Название препарата" })
    {
    }

    public InstructionForm(MedicineInstructionData instructionData)
    {
        data = instructionData ?? throw new ArgumentNullException(nameof(instructionData));
        InitializeComponent();
        UiTheme.Apply(this);
        UiTheme.ApplyHeader(headerPanel);

        Text = "Листок-вкладыш — " + data.Name;
        titleLabel.Text = data.Name;
        subtitleLabel.Text = BuildSubtitle();

        BuildSections();
        RenderColumn(leftColumnBox, leftSections);
        RenderColumn(rightColumnBox, rightSections);
        allPrintSections = leftSections.Concat(rightSections).ToList();

        printDocument.DocumentName = "Листок-вкладыш — " + data.Name;
        printDocument.BeginPrint += (_, _) => ResetPrintCursor();
        printDocument.QueryPageSettings += (_, e) =>
        {
            e.PageSettings.Landscape = false;
            e.PageSettings.Margins = new Margins(55, 55, 55, 55);
            e.PageSettings.PaperSize = e.PageSettings.PrinterSettings.PaperSizes.Cast<PaperSize>()
                .FirstOrDefault(size => size.Kind == PaperKind.A4) ?? new PaperSize("A4", 827, 1169);
        };
        printDocument.PrintPage += PrintDocument_PrintPage;
    }

    private string BuildSubtitle()
    {
        var parts = new List<string> { "ЛИСТОК-ВКЛАДЫШ" };
        if (!string.IsNullOrWhiteSpace(data.ActiveIngredient))
            parts.Add("Состав: " + data.ActiveIngredient);
        if (!string.IsNullOrWhiteSpace(data.Category))
            parts.Add("Категория: " + data.Category);
        return string.Join("     |     ", parts);
    }

    private void BuildSections()
    {
        leftSections.Clear();
        rightSections.Clear();

        leftSections.Add(new LeafletSection("1. НАЗВАНИЕ, СОСТАВ И ФОРМА",
            "Наименование: " + Value(data.Name) + "\n" +
            "Действующее вещество: " + Value(data.ActiveIngredient) + "\n" +
            "Лекарственная форма: " + Value(data.PharmaceuticalForm) + "\n" +
            "Полный состав: " + Value(data.CompositionFull)));

        leftSections.Add(new LeafletSection("2. ЧТО ПРЕДСТАВЛЯЕТ СОБОЙ ЭТА ЗАПИСЬ",
            Value(data.Description)));

        leftSections.Add(new LeafletSection("3. НАЗНАЧЕНИЕ / ОБЛАСТЬ ПРИМЕНЕНИЯ",
            Value(data.Indications)));

        leftSections.Add(new LeafletSection("4. ЧТО НЕОБХОДИМО УЧЕСТЬ",
            "Противопоказания и ограничения:\n" + Value(data.Contraindications) +
            "\n\nДополнительные предупреждения:\n" + Value(data.Precautions)));

        rightSections.Add(new LeafletSection("5. ПОРЯДОК ПРИМЕНЕНИЯ",
            Value(data.Instructions)));

        rightSections.Add(new LeafletSection("6. ВОЗМОЖНЫЕ НЕЖЕЛАТЕЛЬНЫЕ ЯВЛЕНИЯ",
            Value(data.SideEffects)));

        rightSections.Add(new LeafletSection("7. УСЛОВИЯ ХРАНЕНИЯ",
            Value(data.StorageConditions)));

        rightSections.Add(new LeafletSection("8. УПАКОВКА И ДОПОЛНИТЕЛЬНЫЕ СВЕДЕНИЯ",
            Value(data.PackageContents)));

        rightSections.Add(new LeafletSection("9. ИСТОЧНИК ИНФОРМАЦИИ",
            Value(data.InformationSource)));    }

    private static string Value(string? value)
        => string.IsNullOrWhiteSpace(value)
            ? "Сведения не внесены в учебную базу. Для реального препарата этот раздел заполняется по официальному листку-вкладышу производителя."
            : value.Trim();

    private static void RenderColumn(RichTextBox box, IEnumerable<LeafletSection> sections)
    {
        box.Clear();
        box.SelectionStart = 0;
        box.SelectionLength = 0;
        using var headingFont = new Font("Segoe UI Semibold", 10F);
        using var bodyFont = new Font("Segoe UI", 10F);

        foreach (var section in sections)
        {
            box.SelectionStart = box.TextLength;
            box.SelectionLength = 0;
            box.SelectionFont = headingFont;
            box.SelectionColor = UiTheme.Teal;
            box.AppendText(section.Heading + Environment.NewLine);

            box.SelectionStart = box.TextLength;
            box.SelectionLength = 0;
            box.SelectionFont = bodyFont;
            box.SelectionColor = UiTheme.Text;
            box.AppendText(section.Body + Environment.NewLine + Environment.NewLine);
        }
        box.SelectionStart = 0;
        box.SelectionLength = 0;
    }

    private void PreviewButton_Click(object? sender, EventArgs e)
    {
        try
        {
            if (!printDocument.PrinterSettings.IsValid)
            {
                MessageBox.Show(this, "Выберите принтер по умолчанию в параметрах Windows.",
                    "Предпросмотр", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var preview = new PrintPreviewDialog
            {
                Document = printDocument,
                Width = 1100,
                Height = 850
            };
            preview.ShowDialog(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Не удалось открыть предпросмотр:\n" + ex.Message,
                "Предпросмотр", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PrintButton_Click(object? sender, EventArgs e)
    {
        try
        {
            using var dialog = new PrintDialog
            {
                Document = printDocument,
                UseEXDialog = true,
                AllowSomePages = false
            };
            if (dialog.ShowDialog(this) == DialogResult.OK)
                printDocument.Print();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Ошибка печати:\n" + ex.Message,
                "Печать", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ResetPrintCursor()
    {
        printSectionIndex = 0;
        printCharOffset = 0;
        printHeadingPending = true;
    }

    private void PrintDocument_PrintPage(object? sender, PrintPageEventArgs e)
    {
        if (e.Graphics is null) return;

        Graphics graphics = e.Graphics;
        Rectangle bounds = e.MarginBounds;
        using var black = new SolidBrush(Color.Black);
        using var muted = new SolidBrush(Color.FromArgb(75, 75, 75));
        using var rulePen = new Pen(Color.FromArgb(120, 130, 140), 0.7F);
        using var format = new StringFormat(StringFormatFlags.LineLimit);

        float headerY = bounds.Top;
        graphics.DrawString(data.Name, printTitleFont, black,
            new RectangleF(bounds.Left, headerY, bounds.Width, 30), format);
        headerY += 32;
        graphics.DrawString(BuildSubtitle(), printSubtitleFont, muted,
            new RectangleF(bounds.Left, headerY, bounds.Width, 24), format);
        headerY += 28;
        graphics.DrawLine(rulePen, bounds.Left, headerY, bounds.Right, headerY);

        float contentTop = headerY + 16;
        float contentBottom = bounds.Bottom;
        float gap = 22;
        float columnWidth = (bounds.Width - gap) / 2F;
        float leftX = bounds.Left;
        float rightX = bounds.Left + columnWidth + gap;

        // Вертикальный разделитель двух колонок.
        graphics.DrawLine(rulePen, bounds.Left + columnWidth + gap / 2F, contentTop,
            bounds.Left + columnWidth + gap / 2F, contentBottom);

        var start = (printSectionIndex, printCharOffset, printHeadingPending);
        DrawPrintColumn(graphics, leftX, columnWidth, contentTop, contentBottom, black, format);
        DrawPrintColumn(graphics, rightX, columnWidth, contentTop, contentBottom, black, format);

        e.HasMorePages = printSectionIndex < allPrintSections.Count;
        if (e.HasMorePages && start == (printSectionIndex, printCharOffset, printHeadingPending))
            throw new InvalidOperationException("Слишком мало места для печати текста. Проверьте формат бумаги и поля.");
    }

    private void DrawPrintColumn(Graphics graphics, float x, float width, float top, float bottom,
        Brush brush, StringFormat format)
    {
        float y = top;
        while (printSectionIndex < allPrintSections.Count && y < bottom - 12)
        {
            LeafletSection section = allPrintSections[printSectionIndex];

            if (printHeadingPending)
            {
                SizeF headingSize = graphics.MeasureString(section.Heading, printHeadingFont,
                    new SizeF(width, bottom - y), format);
                if (y + headingSize.Height + 4 > bottom)
                    break;

                graphics.DrawString(section.Heading, printHeadingFont, brush,
                    new RectangleF(x, y, width, headingSize.Height + 3), format);
                y += headingSize.Height + 5;
                printHeadingPending = false;
            }

            string body = section.Body;
            if (printCharOffset >= body.Length)
            {
                AdvancePrintSection();
                continue;
            }

            string remaining = body.Substring(printCharOffset);
            float availableHeight = bottom - y;
            if (availableHeight < printBodyFont.GetHeight(graphics) * 1.2F)
                break;

            SizeF layout = new(width, availableHeight);
            graphics.MeasureString(remaining, printBodyFont, layout, format,
                out int charsFitted, out _);
            if (charsFitted <= 0)
                break;

            string chunk = remaining.Substring(0, charsFitted);
            SizeF measured = graphics.MeasureString(chunk, printBodyFont, new SizeF(width, availableHeight), format);
            graphics.DrawString(chunk, printBodyFont, brush,
                new RectangleF(x, y, width, availableHeight), format);
            y += measured.Height + 7;
            printCharOffset += charsFitted;

            if (printCharOffset >= body.Length)
                AdvancePrintSection();
            else
                break; // продолжить этот раздел в следующей колонке или на следующей странице
        }
    }

    private void AdvancePrintSection()
    {
        printSectionIndex++;
        printCharOffset = 0;
        printHeadingPending = true;
    }

    // Вызывается из единственного Dispose, расположенного в Designer-файле.
    private void DisposeCustomResources()
    {
        printDocument.Dispose();
        printTitleFont.Dispose();
        printSubtitleFont.Dispose();
        printHeadingFont.Dispose();
        printBodyFont.Dispose();
    }

    private void SavePdfButton_Click(object? sender, EventArgs e)
    {
        using var saveDialog = new SaveFileDialog
        {
            Title = "Сохранить инструкцию в PDF",
            Filter = "PDF-файл (*.pdf)|*.pdf",
            DefaultExt = "pdf",
            AddExtension = true,
            FileName = MakeSafeFileName(data.Name) + ".pdf",
            OverwritePrompt = true
        };

        if (saveDialog.ShowDialog(this) != DialogResult.OK)
            return;

        const string printerName = "Microsoft Print to PDF";

        var pdfPrinter = new PrinterSettings
        {
            PrinterName = printerName
        };

        if (!pdfPrinter.IsValid)
        {
            MessageBox.Show(this,
                "Принтер Microsoft Print to PDF отсутствует. Проверьте параметры Windows.",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        PrinterSettings oldSettings = printDocument.PrinterSettings;

        try
        {
            pdfPrinter.PrintToFile = true;
            pdfPrinter.PrintFileName = saveDialog.FileName;
            printDocument.PrinterSettings = pdfPrinter;

            printDocument.Print();

            MessageBox.Show(this,
                "Документ отправлен на сохранение в PDF:\n" +
                saveDialog.FileName,
                "Сохранение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this,
                "Ошибка сохранения PDF: " + ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            printDocument.PrinterSettings = oldSettings;
        }
    }

    private static string MakeSafeFileName(string value)
    {
        foreach (char c in Path.GetInvalidFileNameChars())
            value = value.Replace(c, '_');

        return string.IsNullOrWhiteSpace(value)
            ? "Инструкция"
            : value.Trim();
    }
}
