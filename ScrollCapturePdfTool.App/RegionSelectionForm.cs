using System.Drawing.Drawing2D;

namespace ScrollCapturePdfTool.App;

public sealed class RegionSelectionForm : Form
{
    private readonly Rectangle virtualBounds = SystemInformation.VirtualScreen;
    private readonly Bitmap background;
    private Point selectionStart;
    private Point selectionEnd;
    private bool selecting;

    public Rectangle SelectedRegion { get; private set; }

    public RegionSelectionForm()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Bounds = virtualBounds;
        DoubleBuffered = true;
        TopMost = true;
        ShowInTaskbar = false;
        Cursor = Cursors.Cross;
        KeyPreview = true;

        background = new Bitmap(virtualBounds.Width, virtualBounds.Height);
        using Graphics graphics = Graphics.FromImage(background);
        graphics.CopyFromScreen(virtualBounds.Location, Point.Empty, virtualBounds.Size);

        MouseDown += RegionSelectionForm_MouseDown;
        MouseMove += RegionSelectionForm_MouseMove;
        MouseUp += RegionSelectionForm_MouseUp;
        KeyDown += RegionSelectionForm_KeyDown;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            background.Dispose();
        }

        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.DrawImageUnscaled(background, 0, 0);

        using SolidBrush overlayBrush = new(Color.FromArgb(140, 0, 0, 0));
        e.Graphics.FillRectangle(overlayBrush, ClientRectangle);

        Rectangle selection = GetSelectionRectangle();
        if (selection.Width > 0 && selection.Height > 0)
        {
            e.Graphics.DrawImage(background, selection, selection, GraphicsUnit.Pixel);

            using Pen borderPen = new(Color.DeepSkyBlue, 2);
            e.Graphics.DrawRectangle(borderPen, selection);

            string text = $"{selection.Width} x {selection.Height}";
            using SolidBrush textBrush = new(Color.FromArgb(220, 0, 0, 0));
            using SolidBrush foregroundBrush = new(Color.White);
            SizeF textSize = e.Graphics.MeasureString(text, Font);
            RectangleF textRect = new(selection.Left, Math.Max(0, selection.Top - textSize.Height - 8), textSize.Width + 12, textSize.Height + 6);
            e.Graphics.FillRectangle(textBrush, textRect);
            e.Graphics.DrawString(text, Font, foregroundBrush, textRect.Left + 6, textRect.Top + 3);
        }
    }

    private void RegionSelectionForm_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        selecting = true;
        selectionStart = e.Location;
        selectionEnd = e.Location;
        Invalidate();
    }

    private void RegionSelectionForm_MouseMove(object? sender, MouseEventArgs e)
    {
        if (!selecting)
        {
            return;
        }

        selectionEnd = e.Location;
        Invalidate();
    }

    private void RegionSelectionForm_MouseUp(object? sender, MouseEventArgs e)
    {
        if (!selecting)
        {
            return;
        }

        selecting = false;
        selectionEnd = e.Location;

        Rectangle selection = GetSelectionRectangle();
        if (selection.Width < 10 || selection.Height < 10)
        {
            Invalidate();
            return;
        }

        SelectedRegion = new Rectangle(selection.X + virtualBounds.X, selection.Y + virtualBounds.Y, selection.Width, selection.Height);
        DialogResult = DialogResult.OK;
        Close();
    }

    private void RegionSelectionForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    private Rectangle GetSelectionRectangle()
    {
        int x = Math.Min(selectionStart.X, selectionEnd.X);
        int y = Math.Min(selectionStart.Y, selectionEnd.Y);
        int width = Math.Abs(selectionStart.X - selectionEnd.X);
        int height = Math.Abs(selectionStart.Y - selectionEnd.Y);
        return new Rectangle(x, y, width, height);
    }
}
