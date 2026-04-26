using System.ComponentModel;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace ScrollCapturePdfTool.App;

public partial class Form1 : Form
{
    private const int HotkeyCaptureId = 1;
    private const int HotkeyStopId = 2;
    private const uint ModNoRepeat = 0x4000;
    private const int WmHotkey = 0x0312;
    private const int MouseEventWheel = 0x0800;

    private readonly BindingList<CaptureItem> captures = [];
    private Rectangle? captureRegion;
    private int captureIndex = 1;
    private string sessionDirectory = string.Empty;
    private CancellationTokenSource? autoCaptureCts;
    private Image? previewImage;
    private static readonly SizeF A4Portrait = new(595.28f, 841.89f);
    private static readonly SizeF A4Landscape = new(841.89f, 595.28f);
    private const double PdfMargin = 24d;

    public Form1()
    {
        InitializeComponent();
        Icon? appIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        if (appIcon is not null)
        {
            Icon = appIcon;
        }

        lstCaptures.DataSource = captures;
        CreateNewSessionDirectory();
        cmbScrollMethod.SelectedIndex = 0;
        UpdateRegionText();
        UpdateStatus("准备就绪。先点“选择区域”，框住网页内容区域。");
        UpdateButtonStates();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        RegisterHotKey(Handle, HotkeyCaptureId, ModNoRepeat, Keys.F8);
        RegisterHotKey(Handle, HotkeyStopId, ModNoRepeat, Keys.F9);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        UnregisterHotKey(Handle, HotkeyCaptureId);
        UnregisterHotKey(Handle, HotkeyStopId);
        autoCaptureCts?.Cancel();
        previewImage?.Dispose();
        base.OnFormClosed(e);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WmHotkey)
        {
            int id = m.WParam.ToInt32();

            if (id == HotkeyCaptureId && autoCaptureCts is null && btnStartManual.Enabled == false && btnStop.Enabled)
            {
                _ = CaptureCurrentAsync("manual-hotkey");
            }
            else if (id == HotkeyStopId)
            {
                StopActiveSession();
            }
        }

        base.WndProc(ref m);
    }

    private async void btnSelectRegion_Click(object sender, EventArgs e)
    {
        WindowState = FormWindowState.Minimized;
        await Task.Delay(250);

        using RegionSelectionForm selector = new();
        if (selector.ShowDialog() == DialogResult.OK)
        {
            captureRegion = selector.SelectedRegion;
            UpdateRegionText();
            UpdateStatus("区域已锁定。现在可以单张截取、手动滚动后按 F8 连续截取，或启动自动滚动。");
        }

        WindowState = FormWindowState.Normal;
        Activate();
        UpdateButtonStates();
    }

    private async void btnCaptureNow_Click(object sender, EventArgs e)
    {
        await CaptureCurrentAsync("single");
    }

    private void btnStartManual_Click(object sender, EventArgs e)
    {
        if (!EnsureCaptureRegion())
        {
            return;
        }

        autoCaptureCts?.Cancel();
        btnStartManual.Enabled = false;
        btnStartAuto.Enabled = false;
        btnStop.Enabled = true;
        UpdateStatus("手动连续截屏已启动。切回网页，滚动后按 F8 截图；按 F9 停止。");
        WindowState = FormWindowState.Minimized;
    }

    private async void btnStartAuto_Click(object sender, EventArgs e)
    {
        if (!EnsureCaptureRegion())
        {
            return;
        }

        if (autoCaptureCts is not null)
        {
            return;
        }

        autoCaptureCts = new CancellationTokenSource();
        btnStartManual.Enabled = false;
        btnStartAuto.Enabled = false;
        btnStop.Enabled = true;

        int countdownSeconds = (int)nudCountdown.Value;
        int captureCount = (int)nudCaptureCount.Value;
        int intervalMs = (int)nudIntervalMs.Value;

        UpdateStatus($"自动模式将在 {countdownSeconds} 秒后开始。请把目标网页切到前台。");
        WindowState = FormWindowState.Minimized;

        try
        {
            await Task.Delay(TimeSpan.FromSeconds(countdownSeconds), autoCaptureCts.Token);

            for (int i = 0; i < captureCount; i++)
            {
                await CaptureCurrentAsync($"auto-{i + 1}", autoCaptureCts.Token);

                if (i == captureCount - 1)
                {
                    break;
                }

                PerformAutoScroll();
                await Task.Delay(intervalMs, autoCaptureCts.Token);
            }

            UpdateStatus($"自动模式完成，共保存 {captures.Count} 张截图。");
        }
        catch (OperationCanceledException)
        {
            UpdateStatus("自动截屏已停止。");
        }
        finally
        {
            autoCaptureCts?.Dispose();
            autoCaptureCts = null;
            WindowState = FormWindowState.Normal;
            Activate();
            UpdateButtonStates();
        }
    }

    private void btnStop_Click(object sender, EventArgs e)
    {
        StopActiveSession();
    }

    private void btnRemoveSelected_Click(object sender, EventArgs e)
    {
        if (lstCaptures.SelectedItem is not CaptureItem item)
        {
            return;
        }

        int index = captures.IndexOf(item);
        captures.Remove(item);

        if (File.Exists(item.FilePath))
        {
            File.Delete(item.FilePath);
        }

        if (captures.Count == 0)
        {
            ShowPreview(null);
        }
        else
        {
            lstCaptures.SelectedIndex = Math.Max(0, index - 1);
        }

        UpdateStatus("已删除选中截图。");
        UpdateButtonStates();
    }

    private void btnMoveUp_Click(object sender, EventArgs e)
    {
        MoveSelectedCapture(-1);
    }

    private void btnMoveDown_Click(object sender, EventArgs e)
    {
        MoveSelectedCapture(1);
    }

    private async void btnExportPdf_Click(object sender, EventArgs e)
    {
        if (captures.Count == 0)
        {
            MessageBox.Show(this, "还没有截图可导出。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using SaveFileDialog saveDialog = new()
        {
            Filter = "PDF 文件|*.pdf",
            FileName = $"captures_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
        };

        if (saveDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            string[] imagePaths = captures.Select(x => x.FilePath).ToArray();
            await Task.Run(() => ExportCapturesToPdf(saveDialog.FileName, imagePaths));
            UpdateStatus("PDF 导出完成。");
            MessageBox.Show(this, $"PDF 已导出到：{saveDialog.FileName}", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"PDF 导出失败：{ex.Message}", "导出失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void lstCaptures_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (lstCaptures.SelectedItem is CaptureItem item && File.Exists(item.FilePath))
        {
            using FileStream stream = File.OpenRead(item.FilePath);
            using Image temp = Image.FromStream(stream);
            ShowPreview(new Bitmap(temp));
        }
        else
        {
            ShowPreview(null);
        }

        UpdateButtonStates();
    }

    private async Task CaptureCurrentAsync(string reason, CancellationToken cancellationToken = default)
    {
        if (!EnsureCaptureRegion())
        {
            return;
        }

        await Task.Delay(120, cancellationToken);

        Rectangle region = captureRegion!.Value;
        using Bitmap bitmap = new(region.Width, region.Height);
        using (Graphics graphics = Graphics.FromImage(bitmap))
        {
            graphics.CopyFromScreen(region.Location, Point.Empty, region.Size, CopyPixelOperation.SourceCopy);
        }

        string filePath = Path.Combine(sessionDirectory, $"{captureIndex:000}_{reason}_{DateTime.Now:HHmmss_fff}.png");
        bitmap.Save(filePath, ImageFormat.Png);

        CaptureItem item = new(captureIndex, filePath, DateTime.Now, region);
        captures.Add(item);
        captureIndex++;

        lstCaptures.SelectedItem = item;
        UpdateStatus($"已保存截图 {item.Index}。");
        UpdateButtonStates();
    }

    private bool EnsureCaptureRegion()
    {
        if (captureRegion.HasValue)
        {
            return true;
        }

        MessageBox.Show(this, "请先点击“选择区域”框出要截取的网页区域。", "需要先选区", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return false;
    }

    private void PerformAutoScroll()
    {
        if (!captureRegion.HasValue)
        {
            return;
        }

        Rectangle region = captureRegion.Value;
        Point regionCenter = new(region.Left + region.Width / 2, region.Top + region.Height / 2);
        Point previousCursor = Cursor.Position;
        Cursor.Position = regionCenter;

        if (cmbScrollMethod.SelectedIndex == 0)
        {
            int wheelSteps = (int)nudWheelSteps.Value;
            mouse_event(MouseEventWheel, 0, 0, -120 * wheelSteps, UIntPtr.Zero);
        }
        else
        {
            SendKeys.SendWait("{PGDN}");
        }

        Cursor.Position = previousCursor;
    }

    private void StopActiveSession()
    {
        autoCaptureCts?.Cancel();

        if (btnStop.Enabled && autoCaptureCts is null)
        {
            UpdateStatus("手动连续截屏已停止。");
        }

        WindowState = FormWindowState.Normal;
        Activate();
        UpdateButtonStates();
    }

    private void UpdateRegionText()
    {
        lblRegion.Text = captureRegion.HasValue
            ? $"当前区域: X={captureRegion.Value.X}, Y={captureRegion.Value.Y}, W={captureRegion.Value.Width}, H={captureRegion.Value.Height}"
            : "当前区域: 未选择";
    }

    private void UpdateStatus(string text)
    {
        lblStatus.Text = $"状态: {text}";
    }

    private void UpdateButtonStates()
    {
        bool manualRunning = btnStartManual.Enabled == false && autoCaptureCts is null && btnStop.Enabled;
        bool autoRunning = autoCaptureCts is not null;
        bool sessionRunning = manualRunning || autoRunning;

        btnSelectRegion.Enabled = !autoRunning;
        btnCaptureNow.Enabled = captureRegion.HasValue && !sessionRunning;
        btnStartManual.Enabled = captureRegion.HasValue && !sessionRunning;
        btnStartAuto.Enabled = captureRegion.HasValue && !sessionRunning;
        btnStop.Enabled = sessionRunning;
        btnExportPdf.Enabled = captures.Count > 0 && !autoRunning;
        btnRemoveSelected.Enabled = lstCaptures.SelectedItem is CaptureItem && !sessionRunning;
        btnMoveUp.Enabled = lstCaptures.SelectedItem is CaptureItem selectedUp && captures.IndexOf(selectedUp) > 0 && !sessionRunning;
        btnMoveDown.Enabled = lstCaptures.SelectedItem is CaptureItem selectedDown && captures.IndexOf(selectedDown) < captures.Count - 1 && !sessionRunning;
    }

    private void MoveSelectedCapture(int direction)
    {
        if (lstCaptures.SelectedItem is not CaptureItem item)
        {
            return;
        }

        int oldIndex = captures.IndexOf(item);
        int newIndex = oldIndex + direction;
        if (newIndex < 0 || newIndex >= captures.Count)
        {
            return;
        }

        captures.RemoveAt(oldIndex);
        captures.Insert(newIndex, item);
        lstCaptures.SelectedItem = item;
        UpdateButtonStates();
    }

    private void ShowPreview(Image? image)
    {
        previewImage?.Dispose();
        previewImage = image;
        picPreview.Image = previewImage;
    }

    private void CreateNewSessionDirectory()
    {
        string appDataRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ScrollCapturePdfTool");
        sessionDirectory = Path.Combine(appDataRoot, "Sessions", DateTime.Now.ToString("yyyyMMdd_HHmmss"));
        Directory.CreateDirectory(sessionDirectory);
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
            page.Width = PdfSharp.Drawing.XUnit.FromPoint(pageSize.Width);
            page.Height = PdfSharp.Drawing.XUnit.FromPoint(pageSize.Height);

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

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, Keys vk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    [DllImport("user32.dll")]
    private static extern void mouse_event(int dwFlags, int dx, int dy, int dwData, UIntPtr dwExtraInfo);
}

public sealed record CaptureItem(int Index, string FilePath, DateTime CapturedAt, Rectangle Region)
{
    public override string ToString()
    {
        return $"{Index:000}  {CapturedAt:HH:mm:ss}  {Path.GetFileName(FilePath)}";
    }
}
