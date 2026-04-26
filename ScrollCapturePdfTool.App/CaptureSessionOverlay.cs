using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace ScrollCapturePdfTool.App;

public sealed class CaptureSessionOverlay : Form
{
    private const int MouseEventWheel = 0x0800;
    private const double PdfMargin = 24d;
    private static readonly SizeF A4Portrait = new(595.28f, 841.89f);
    private static readonly SizeF A4Landscape = new(841.89f, 595.28f);

    private readonly List<CaptureItem> captures = [];
    private readonly string sessionDirectory;
    private readonly FloatingToolbarForm toolbar;
    private CancellationTokenSource? autoCaptureCts;
    private int captureIndex = 1;
    private Rectangle captureRegion;
    private bool draggingRegion;
    private Point dragCursorStart;
    private Rectangle dragRegionStart;
    public event EventHandler? SessionContinuing;

    public CaptureSessionOverlay(Rectangle initialRegion)
    {
        captureRegion = initialRegion;
        sessionDirectory = CreateNewSessionDirectory();

        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        Bounds = captureRegion;
        TopMost = true;
        DoubleBuffered = true;
        BackColor = Color.Lime;
        TransparencyKey = Color.Lime;

        toolbar = new FloatingToolbarForm();
        toolbar.CaptureRequested += async (_, _) => await CaptureCurrentAsync("manual");
        toolbar.AutoCaptureRequested += async (_, e) => await StartAutoCaptureAsync(e);
        toolbar.StopRequested += (_, _) => StopAutoCapture();
        toolbar.ExportRequested += async (_, _) => await ExportAndExitAsync();
        toolbar.ExitRequested += (_, _) => Close();
        toolbar.ReselectRequested += async (_, _) => await ReselectRegionAsync();
        toolbar.ManualModeRequested += (_, _) => toolbar.SetStatus("手动模式：滚动网页后点击“截图当前区域”。");

        MouseDown += CaptureSessionOverlay_MouseDown;
        MouseMove += CaptureSessionOverlay_MouseMove;
        MouseUp += CaptureSessionOverlay_MouseUp;
        Shown += CaptureSessionOverlay_Shown;
        FormClosed += CaptureSessionOverlay_FormClosed;
    }

    private void CaptureSessionOverlay_Shown(object? sender, EventArgs e)
    {
        toolbar.Show(this);
        UpdateOverlayBounds();
        toolbar.SetStatus("已进入截图会话。拖动蓝框可移动区域。");
        toolbar.SetCaptureCount(0);
    }

    private void CaptureSessionOverlay_FormClosed(object? sender, FormClosedEventArgs e)
    {
        autoCaptureCts?.Cancel();
        toolbar.Close();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Rectangle borderRect = new(1, 1, Math.Max(0, Width - 3), Math.Max(0, Height - 3));
        using Pen borderPen = new(Color.FromArgb(47, 142, 255), 3);
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        e.Graphics.DrawRectangle(borderPen, borderRect);

        DrawHandles(e.Graphics);
        DrawSizeBadge(e.Graphics);
    }

    private void DrawHandles(Graphics graphics)
    {
        int size = 14;
        int half = size / 2;
        Point[] points =
        [
            new(0, 0),
            new(Width / 2, 0),
            new(Width - 1, 0),
            new(0, Height / 2),
            new(Width - 1, Height / 2),
            new(0, Height - 1),
            new(Width / 2, Height - 1),
            new(Width - 1, Height - 1)
        ];

        using SolidBrush fill = new(Color.FromArgb(47, 142, 255));
        using Pen outline = new(Color.White, 2);

        foreach (Point point in points)
        {
            Rectangle rect = new(point.X - half, point.Y - half, size, size);
            graphics.FillEllipse(fill, rect);
            graphics.DrawEllipse(outline, rect);
        }
    }

    private void DrawSizeBadge(Graphics graphics)
    {
        string text = $"{captureRegion.X}, {captureRegion.Y}   {captureRegion.Width} x {captureRegion.Height} px";
        using Font font = new("Microsoft YaHei UI", 12, FontStyle.Bold);
        SizeF textSize = graphics.MeasureString(text, font);
        RectangleF badgeRect = new(16, 10, textSize.Width + 18, textSize.Height + 10);
        using GraphicsPath path = RoundedRectangle(badgeRect, 12);
        using SolidBrush background = new(Color.FromArgb(220, 18, 18, 18));
        using SolidBrush foreground = new(Color.White);
        graphics.FillPath(background, path);
        graphics.DrawString(text, font, foreground, badgeRect.Left + 9, badgeRect.Top + 5);
    }

    private async Task CaptureCurrentAsync(string reason, CancellationToken cancellationToken = default)
    {
        HideOverlayChrome();

        try
        {
            await Task.Delay(120, cancellationToken);

            using Bitmap bitmap = new(captureRegion.Width, captureRegion.Height);
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.CopyFromScreen(captureRegion.Location, Point.Empty, captureRegion.Size, CopyPixelOperation.SourceCopy);
            }

            string filePath = Path.Combine(sessionDirectory, $"{captureIndex:000}_{reason}_{DateTime.Now:HHmmss_fff}.png");
            bitmap.Save(filePath, ImageFormat.Png);

            CaptureItem item = new(captureIndex, filePath, DateTime.Now, captureRegion);
            captures.Add(item);
            captureIndex++;

            toolbar.SetCaptureCount(captures.Count);
            toolbar.SetStatus($"已保存第 {item.Index} 张截图。");
        }
        finally
        {
            ShowOverlayChrome();
        }
    }

    private async Task StartAutoCaptureAsync(AutoCaptureRequest request)
    {
        if (autoCaptureCts is not null)
        {
            return;
        }

        autoCaptureCts = new CancellationTokenSource();
        toolbar.SetAutoState(true);
        toolbar.SetStatus($"自动模式将在 {request.CountdownSeconds} 秒后开始。");

        try
        {
            await Task.Delay(TimeSpan.FromSeconds(request.CountdownSeconds), autoCaptureCts.Token);

            for (int i = 0; i < request.CaptureCount; i++)
            {
                await CaptureCurrentAsync($"auto-{i + 1}", autoCaptureCts.Token);

                if (i == request.CaptureCount - 1)
                {
                    break;
                }

                PerformAutoScroll(request);
                await Task.Delay(request.IntervalMilliseconds, autoCaptureCts.Token);
            }

            toolbar.SetStatus($"自动模式完成，共 {captures.Count} 张截图。");
        }
        catch (OperationCanceledException)
        {
            toolbar.SetStatus("自动模式已停止。");
        }
        finally
        {
            autoCaptureCts?.Dispose();
            autoCaptureCts = null;
            toolbar.SetAutoState(false);
        }
    }

    private void StopAutoCapture()
    {
        autoCaptureCts?.Cancel();
    }

    private void PerformAutoScroll(AutoCaptureRequest request)
    {
        Point regionCenter = new(captureRegion.Left + captureRegion.Width / 2, captureRegion.Top + captureRegion.Height / 2);
        Point previousCursor = Cursor.Position;
        Cursor.Position = regionCenter;

        if (request.UsePageDown)
        {
            SendKeys.SendWait("{PGDN}");
        }
        else
        {
            mouse_event(MouseEventWheel, 0, 0, -120 * request.WheelSteps, UIntPtr.Zero);
        }

        Cursor.Position = previousCursor;
    }

    private async Task ExportAndExitAsync()
    {
        if (captures.Count == 0)
        {
            MessageBox.Show(this, "还没有截图可导出。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        toolbar.Hide();

        try
        {
            using SaveFileDialog saveDialog = new()
            {
                Filter = "PDF 文件|*.pdf",
                FileName = $"captures_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
            };

            if (saveDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            await Task.Run(() => ExportCapturesToPdf(saveDialog.FileName, captures.Select(x => x.FilePath).ToArray()));

            MessageBox.Show(this, $"PDF 已导出到：{saveDialog.FileName}", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        finally
        {
            if (!IsDisposed)
            {
                toolbar.Show(this);
                UpdateOverlayBounds();
            }
        }
    }

    private async Task ReselectRegionAsync()
    {
        SessionContinuing?.Invoke(this, EventArgs.Empty);

        toolbar.Hide();
        Hide();

        try
        {
            await Task.Delay(120);
            using RegionSelectionForm selector = new();
            if (selector.ShowDialog() == DialogResult.OK)
            {
                using CaptureSessionOverlay nextSession = new(selector.SelectedRegion);
                foreach (CaptureItem item in captures)
                {
                    nextSession.ImportCapture(item);
                }

                nextSession.captureIndex = captureIndex;
                nextSession.toolbar.SetCaptureCount(captures.Count);
                nextSession.toolbar.SetStatus("已更新截图区域。");
                nextSession.ShowDialog();
            }
        }
        finally
        {
            Close();
        }
    }

    private void CaptureSessionOverlay_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        draggingRegion = true;
        dragCursorStart = Cursor.Position;
        dragRegionStart = captureRegion;
    }

    private void CaptureSessionOverlay_MouseMove(object? sender, MouseEventArgs e)
    {
        if (!draggingRegion)
        {
            return;
        }

        Point cursorNow = Cursor.Position;
        int dx = cursorNow.X - dragCursorStart.X;
        int dy = cursorNow.Y - dragCursorStart.Y;
        captureRegion = new Rectangle(dragRegionStart.X + dx, dragRegionStart.Y + dy, captureRegion.Width, captureRegion.Height);
        UpdateOverlayBounds();
    }

    private void CaptureSessionOverlay_MouseUp(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            draggingRegion = false;
        }
    }

    private void UpdateOverlayBounds()
    {
        Bounds = captureRegion;
        Invalidate();
        toolbar.UpdateForRegion(captureRegion);
    }

    private void HideOverlayChrome()
    {
        toolbar.Hide();
        Opacity = 0;
    }

    private void ShowOverlayChrome()
    {
        Opacity = 1;
        if (!IsDisposed)
        {
            toolbar.Show(this);
            UpdateOverlayBounds();
        }
    }

    private void ImportCapture(CaptureItem item)
    {
        captures.Add(item);
    }

    private static string CreateNewSessionDirectory()
    {
        string appDataRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ScrollCapturePdfTool");
        string directory = Path.Combine(appDataRoot, "Sessions", DateTime.Now.ToString("yyyyMMdd_HHmmss"));
        Directory.CreateDirectory(directory);
        return directory;
    }

    private static GraphicsPath RoundedRectangle(RectangleF bounds, float radius)
    {
        float diameter = radius * 2;
        GraphicsPath path = new();
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    private static void ExportCapturesToPdf(string outputPath, IReadOnlyList<string> imagePaths)
    {
        string? outputDirectory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(outputDirectory))
        {
            Directory.CreateDirectory(outputDirectory);
        }

        using PdfDocument document = new();

        foreach (string imagePath in imagePaths)
        {
            using XImage image = XImage.FromFile(imagePath);
            SizeF pageSize = image.PointWidth >= image.PointHeight ? A4Landscape : A4Portrait;
            PdfPage page = document.AddPage();
            page.Width = XUnit.FromPoint(pageSize.Width);
            page.Height = XUnit.FromPoint(pageSize.Height);

            using XGraphics graphics = XGraphics.FromPdfPage(page);
            double maxWidth = page.Width.Point - PdfMargin * 2;
            double maxHeight = page.Height.Point - PdfMargin * 2;
            double scale = Math.Min(maxWidth / image.PointWidth, maxHeight / image.PointHeight);
            double width = image.PointWidth * scale;
            double height = image.PointHeight * scale;
            double x = (page.Width.Point - width) / 2;
            double y = (page.Height.Point - height) / 2;
            graphics.DrawImage(image, x, y, width, height);
        }

        document.Save(outputPath);
    }

    [DllImport("user32.dll")]
    private static extern void mouse_event(int dwFlags, int dx, int dy, int dwData, UIntPtr dwExtraInfo);
}

public sealed class FloatingToolbarForm : Form
{
    private readonly Label lblTitle;
    private readonly Label lblStatus;
    private readonly ToolTip toolTip;
    private readonly Panel card;
    private readonly FlowLayoutPanel actionBar;
    private readonly Panel settingsPanel;
    private readonly Button btnCapture;
    private readonly Button btnManual;
    private readonly Button btnAuto;
    private readonly Button btnStop;
    private readonly Button btnExport;
    private readonly Button btnReselect;
    private readonly Button btnExit;
    private readonly Button btnSettings;
    private readonly ComboBox cmbScrollMethod;
    private readonly NumericUpDown nudCount;
    private readonly NumericUpDown nudInterval;
    private readonly NumericUpDown nudWheelSteps;
    private readonly NumericUpDown nudCountdown;
    private bool settingsExpanded;

    public event EventHandler? CaptureRequested;
    public event EventHandler? ManualModeRequested;
    public event EventHandler<AutoCaptureRequest>? AutoCaptureRequested;
    public event EventHandler? StopRequested;
    public event EventHandler? ExportRequested;
    public event EventHandler? ExitRequested;
    public event EventHandler? ReselectRequested;

    public FloatingToolbarForm()
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        TopMost = true;
        BackColor = Color.FromArgb(245, 247, 250);
        Width = 620;
        Height = 102;
        Padding = new Padding(0);

        toolTip = new ToolTip
        {
            InitialDelay = 150,
            ReshowDelay = 100,
            AutoPopDelay = 6000,
            ShowAlways = true
        };

        card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(14)
        };
        Controls.Add(card);

        lblTitle = new Label
        {
            AutoSize = true,
            Font = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Bold),
            Text = "截图会话"
        };
        card.Controls.Add(lblTitle);

        lblStatus = new Label
        {
            Location = new Point(14, 30),
            Size = new Size(660, 18),
            Text = "准备就绪"
        };
        card.Controls.Add(lblStatus);

        actionBar = new FlowLayoutPanel
        {
            Location = new Point(14, 54),
            Size = new Size(590, 34),
            WrapContents = false,
            AutoSize = false,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        card.Controls.Add(actionBar);

        btnCapture = CreateIconButton("\uE114", "截图当前区域");
        btnManual = CreateIconButton("\uE122", "手动模式");
        btnAuto = CreateIconButton("\uE768", "开始自动");
        btnStop = CreateIconButton("\uE15B", "停止自动");
        btnExport = CreateIconButton("\uE898", "导出 PDF");
        btnReselect = CreateIconButton("\uE14C", "重新选区");
        btnSettings = CreateIconButton("\uE713", "显示或隐藏自动参数");
        btnExit = CreateIconButton("\uE711", "退出截图会话");

        btnCapture.Click += (_, _) => CaptureRequested?.Invoke(this, EventArgs.Empty);
        btnManual.Click += (_, _) => ManualModeRequested?.Invoke(this, EventArgs.Empty);
        btnAuto.Click += (_, _) => AutoCaptureRequested?.Invoke(this, BuildAutoRequest());
        btnStop.Click += (_, _) => StopRequested?.Invoke(this, EventArgs.Empty);
        btnExport.Click += (_, _) => ExportRequested?.Invoke(this, EventArgs.Empty);
        btnReselect.Click += (_, _) => ReselectRequested?.Invoke(this, EventArgs.Empty);
        btnSettings.Click += (_, _) => ToggleSettings();
        btnExit.Click += (_, _) => ExitRequested?.Invoke(this, EventArgs.Empty);

        actionBar.Controls.AddRange([btnCapture, btnManual, btnAuto, btnStop, btnExport, btnReselect, btnSettings, btnExit]);

        settingsPanel = new Panel
        {
            Location = new Point(14, 92),
            Size = new Size(590, 0),
            Visible = false
        };
        card.Controls.Add(settingsPanel);

        Label lblMethod = CreateSettingsLabel("滚动方式", 0, 8);
        Label lblCount = CreateSettingsLabel("张数", 138, 8);
        Label lblInterval = CreateSettingsLabel("间隔 ms", 228, 8);
        Label lblWheel = CreateSettingsLabel("滚轮步数", 342, 8);
        Label lblCountdown = CreateSettingsLabel("倒计时 s", 454, 8);

        cmbScrollMethod = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(0, 30),
            Size = new Size(124, 25)
        };
        cmbScrollMethod.Items.AddRange(["鼠标滚轮", "PageDown"]);
        cmbScrollMethod.SelectedIndex = 0;

        nudCount = CreateNumeric(138, 30, 72, 8, 1, 500);
        nudInterval = CreateNumeric(228, 30, 96, 1200, 100, 10000);
        nudWheelSteps = CreateNumeric(342, 30, 86, 4, 1, 20);
        nudCountdown = CreateNumeric(454, 30, 86, 3, 1, 30);

        settingsPanel.Controls.AddRange([lblMethod, lblCount, lblInterval, lblWheel, lblCountdown, cmbScrollMethod, nudCount, nudInterval, nudWheelSteps, nudCountdown]);

        SetAutoState(false);
    }

    public void UpdateForRegion(Rectangle region)
    {
        int top = region.Bottom + 14;
        int left = region.Left;
        Rectangle screen = SystemInformation.VirtualScreen;

        if (left + Width > screen.Right - 10)
        {
            left = screen.Right - Width - 10;
        }

        if (left < screen.Left + 10)
        {
            left = screen.Left + 10;
        }

        if (top + Height > screen.Bottom - 10)
        {
            top = Math.Max(screen.Top + 10, region.Top - Height - 14);
        }

        Location = new Point(left, top);
    }

    public void SetStatus(string status)
    {
        lblStatus.Text = status;
    }

    public void SetCaptureCount(int count)
    {
        lblTitle.Text = $"截图会话  已捕获 {count} 张";
    }

    public void SetAutoState(bool running)
    {
        btnAuto.Enabled = !running;
        btnStop.Enabled = running;
        btnCapture.Enabled = !running;
        btnReselect.Enabled = !running;
        btnSettings.Enabled = !running;
    }

    public void HideForCapture()
    {
        Opacity = 0.01;
    }

    public void ShowAfterCapture()
    {
        Opacity = 1;
    }

    private AutoCaptureRequest BuildAutoRequest()
    {
        return new AutoCaptureRequest(
            (int)nudCount.Value,
            (int)nudInterval.Value,
            (int)nudWheelSteps.Value,
            (int)nudCountdown.Value,
            cmbScrollMethod.SelectedIndex == 1);
    }

    private void ToggleSettings()
    {
        settingsExpanded = !settingsExpanded;
        settingsPanel.Visible = settingsExpanded;
        settingsPanel.Height = settingsExpanded ? 66 : 0;
        Height = settingsExpanded ? 168 : 102;
    }

    private Button CreateIconButton(string glyph, string hint)
    {
        Button button = new()
        {
            Text = glyph,
            Size = new Size(42, 34),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(248, 249, 252),
            Margin = new Padding(0, 0, 8, 0),
            Font = new Font("Segoe MDL2 Assets", 13f, FontStyle.Regular)
        };
        button.FlatAppearance.BorderColor = Color.FromArgb(224, 228, 234);
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(233, 240, 255);
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 232, 255);
        toolTip.SetToolTip(button, hint);
        return button;
    }

    private static Label CreateSettingsLabel(string text, int x, int y)
    {
        return new Label
        {
            AutoSize = true,
            Location = new Point(x, y),
            Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular),
            ForeColor = Color.FromArgb(90, 98, 111),
            Text = text
        };
    }

    private static NumericUpDown CreateNumeric(int x, int y, int width, decimal value, decimal min, decimal max)
    {
        return new NumericUpDown
        {
            Location = new Point(x, y),
            Size = new Size(width, 23),
            Minimum = min,
            Maximum = max,
            Value = value
        };
    }
}

public sealed record CaptureItem(int Index, string FilePath, DateTime CapturedAt, Rectangle Region);

public sealed record AutoCaptureRequest(
    int CaptureCount,
    int IntervalMilliseconds,
    int WheelSteps,
    int CountdownSeconds,
    bool UsePageDown);
