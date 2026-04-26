namespace ScrollCapturePdfTool.App;

partial class Form1
{
    private System.ComponentModel.IContainer components = null!;
    private Button btnSelectRegion = null!;
    private Button btnCaptureNow = null!;
    private Button btnStartManual = null!;
    private Button btnStartAuto = null!;
    private Button btnStop = null!;
    private Button btnExportPdf = null!;
    private Button btnRemoveSelected = null!;
    private Button btnMoveUp = null!;
    private Button btnMoveDown = null!;
    private Label lblRegion = null!;
    private Label lblStatus = null!;
    private Label lblCaptureCount = null!;
    private Label lblInterval = null!;
    private Label lblWheel = null!;
    private Label lblCountdown = null!;
    private Label lblScrollMethod = null!;
    private NumericUpDown nudCaptureCount = null!;
    private NumericUpDown nudIntervalMs = null!;
    private NumericUpDown nudWheelSteps = null!;
    private NumericUpDown nudCountdown = null!;
    private ComboBox cmbScrollMethod = null!;
    private ListBox lstCaptures = null!;
    private PictureBox picPreview = null!;
    private GroupBox grpSession = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        btnSelectRegion = new Button();
        btnCaptureNow = new Button();
        btnStartManual = new Button();
        btnStartAuto = new Button();
        btnStop = new Button();
        btnExportPdf = new Button();
        btnRemoveSelected = new Button();
        btnMoveUp = new Button();
        btnMoveDown = new Button();
        lblRegion = new Label();
        lblStatus = new Label();
        lblCaptureCount = new Label();
        lblInterval = new Label();
        lblWheel = new Label();
        lblCountdown = new Label();
        lblScrollMethod = new Label();
        nudCaptureCount = new NumericUpDown();
        nudIntervalMs = new NumericUpDown();
        nudWheelSteps = new NumericUpDown();
        nudCountdown = new NumericUpDown();
        cmbScrollMethod = new ComboBox();
        lstCaptures = new ListBox();
        picPreview = new PictureBox();
        grpSession = new GroupBox();
        ((System.ComponentModel.ISupportInitialize)nudCaptureCount).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudIntervalMs).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudWheelSteps).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudCountdown).BeginInit();
        ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
        grpSession.SuspendLayout();
        SuspendLayout();
        // 
        // btnSelectRegion
        // 
        btnSelectRegion.Location = new Point(16, 16);
        btnSelectRegion.Name = "btnSelectRegion";
        btnSelectRegion.Size = new Size(132, 34);
        btnSelectRegion.TabIndex = 0;
        btnSelectRegion.Text = "选择区域";
        btnSelectRegion.UseVisualStyleBackColor = true;
        btnSelectRegion.Click += btnSelectRegion_Click;
        // 
        // btnCaptureNow
        // 
        btnCaptureNow.Location = new Point(156, 16);
        btnCaptureNow.Name = "btnCaptureNow";
        btnCaptureNow.Size = new Size(132, 34);
        btnCaptureNow.TabIndex = 1;
        btnCaptureNow.Text = "截取当前画面";
        btnCaptureNow.UseVisualStyleBackColor = true;
        btnCaptureNow.Click += btnCaptureNow_Click;
        // 
        // btnStartManual
        // 
        btnStartManual.Location = new Point(16, 56);
        btnStartManual.Name = "btnStartManual";
        btnStartManual.Size = new Size(132, 34);
        btnStartManual.TabIndex = 2;
        btnStartManual.Text = "手动连续截屏";
        btnStartManual.UseVisualStyleBackColor = true;
        btnStartManual.Click += btnStartManual_Click;
        // 
        // btnStartAuto
        // 
        btnStartAuto.Location = new Point(156, 56);
        btnStartAuto.Name = "btnStartAuto";
        btnStartAuto.Size = new Size(132, 34);
        btnStartAuto.TabIndex = 3;
        btnStartAuto.Text = "自动滚动截屏";
        btnStartAuto.UseVisualStyleBackColor = true;
        btnStartAuto.Click += btnStartAuto_Click;
        // 
        // btnStop
        // 
        btnStop.Location = new Point(296, 56);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(110, 34);
        btnStop.TabIndex = 4;
        btnStop.Text = "停止 (F9)";
        btnStop.UseVisualStyleBackColor = true;
        btnStop.Click += btnStop_Click;
        // 
        // btnExportPdf
        // 
        btnExportPdf.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExportPdf.Location = new Point(974, 16);
        btnExportPdf.Name = "btnExportPdf";
        btnExportPdf.Size = new Size(150, 34);
        btnExportPdf.TabIndex = 5;
        btnExportPdf.Text = "导出 PDF";
        btnExportPdf.UseVisualStyleBackColor = true;
        btnExportPdf.Click += btnExportPdf_Click;
        // 
        // btnRemoveSelected
        // 
        btnRemoveSelected.Location = new Point(16, 640);
        btnRemoveSelected.Name = "btnRemoveSelected";
        btnRemoveSelected.Size = new Size(120, 32);
        btnRemoveSelected.TabIndex = 6;
        btnRemoveSelected.Text = "删除选中";
        btnRemoveSelected.UseVisualStyleBackColor = true;
        btnRemoveSelected.Click += btnRemoveSelected_Click;
        // 
        // btnMoveUp
        // 
        btnMoveUp.Location = new Point(142, 640);
        btnMoveUp.Name = "btnMoveUp";
        btnMoveUp.Size = new Size(100, 32);
        btnMoveUp.TabIndex = 7;
        btnMoveUp.Text = "上移";
        btnMoveUp.UseVisualStyleBackColor = true;
        btnMoveUp.Click += btnMoveUp_Click;
        // 
        // btnMoveDown
        // 
        btnMoveDown.Location = new Point(248, 640);
        btnMoveDown.Name = "btnMoveDown";
        btnMoveDown.Size = new Size(100, 32);
        btnMoveDown.TabIndex = 8;
        btnMoveDown.Text = "下移";
        btnMoveDown.UseVisualStyleBackColor = true;
        btnMoveDown.Click += btnMoveDown_Click;
        // 
        // lblRegion
        // 
        lblRegion.AutoEllipsis = true;
        lblRegion.Location = new Point(16, 100);
        lblRegion.Name = "lblRegion";
        lblRegion.Size = new Size(1108, 24);
        lblRegion.TabIndex = 9;
        lblRegion.Text = "当前区域: 未选择";
        // 
        // lblStatus
        // 
        lblStatus.AutoEllipsis = true;
        lblStatus.Location = new Point(16, 124);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(1108, 24);
        lblStatus.TabIndex = 10;
        lblStatus.Text = "状态:";
        // 
        // lblCaptureCount
        // 
        lblCaptureCount.AutoSize = true;
        lblCaptureCount.Location = new Point(18, 31);
        lblCaptureCount.Name = "lblCaptureCount";
        lblCaptureCount.Size = new Size(69, 17);
        lblCaptureCount.TabIndex = 11;
        lblCaptureCount.Text = "自动张数";
        // 
        // lblInterval
        // 
        lblInterval.AutoSize = true;
        lblInterval.Location = new Point(18, 67);
        lblInterval.Name = "lblInterval";
        lblInterval.Size = new Size(97, 17);
        lblInterval.TabIndex = 12;
        lblInterval.Text = "滚动后等待 ms";
        // 
        // lblWheel
        // 
        lblWheel.AutoSize = true;
        lblWheel.Location = new Point(258, 31);
        lblWheel.Name = "lblWheel";
        lblWheel.Size = new Size(81, 17);
        lblWheel.TabIndex = 13;
        lblWheel.Text = "滚轮步数/次";
        // 
        // lblCountdown
        // 
        lblCountdown.AutoSize = true;
        lblCountdown.Location = new Point(258, 67);
        lblCountdown.Name = "lblCountdown";
        lblCountdown.Size = new Size(69, 17);
        lblCountdown.TabIndex = 14;
        lblCountdown.Text = "开始倒计时";
        // 
        // lblScrollMethod
        // 
        lblScrollMethod.AutoSize = true;
        lblScrollMethod.Location = new Point(500, 31);
        lblScrollMethod.Name = "lblScrollMethod";
        lblScrollMethod.Size = new Size(81, 17);
        lblScrollMethod.TabIndex = 15;
        lblScrollMethod.Text = "自动滚动方式";
        // 
        // nudCaptureCount
        // 
        nudCaptureCount.Location = new Point(122, 29);
        nudCaptureCount.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
        nudCaptureCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudCaptureCount.Name = "nudCaptureCount";
        nudCaptureCount.Size = new Size(100, 23);
        nudCaptureCount.TabIndex = 16;
        nudCaptureCount.Value = new decimal(new int[] { 8, 0, 0, 0 });
        // 
        // nudIntervalMs
        // 
        nudIntervalMs.Increment = new decimal(new int[] { 100, 0, 0, 0 });
        nudIntervalMs.Location = new Point(122, 65);
        nudIntervalMs.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        nudIntervalMs.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
        nudIntervalMs.Name = "nudIntervalMs";
        nudIntervalMs.Size = new Size(100, 23);
        nudIntervalMs.TabIndex = 17;
        nudIntervalMs.Value = new decimal(new int[] { 1200, 0, 0, 0 });
        // 
        // nudWheelSteps
        // 
        nudWheelSteps.Location = new Point(362, 29);
        nudWheelSteps.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
        nudWheelSteps.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudWheelSteps.Name = "nudWheelSteps";
        nudWheelSteps.Size = new Size(100, 23);
        nudWheelSteps.TabIndex = 18;
        nudWheelSteps.Value = new decimal(new int[] { 4, 0, 0, 0 });
        // 
        // nudCountdown
        // 
        nudCountdown.Location = new Point(362, 65);
        nudCountdown.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
        nudCountdown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudCountdown.Name = "nudCountdown";
        nudCountdown.Size = new Size(100, 23);
        nudCountdown.TabIndex = 19;
        nudCountdown.Value = new decimal(new int[] { 3, 0, 0, 0 });
        // 
        // cmbScrollMethod
        // 
        cmbScrollMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbScrollMethod.FormattingEnabled = true;
        cmbScrollMethod.Items.AddRange(new object[] { "鼠标滚轮", "PageDown" });
        cmbScrollMethod.Location = new Point(599, 28);
        cmbScrollMethod.Name = "cmbScrollMethod";
        cmbScrollMethod.Size = new Size(150, 25);
        cmbScrollMethod.TabIndex = 20;
        // 
        // lstCaptures
        // 
        lstCaptures.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        lstCaptures.FormattingEnabled = true;
        lstCaptures.ItemHeight = 17;
        lstCaptures.Location = new Point(16, 286);
        lstCaptures.Name = "lstCaptures";
        lstCaptures.Size = new Size(332, 344);
        lstCaptures.TabIndex = 21;
        lstCaptures.SelectedIndexChanged += lstCaptures_SelectedIndexChanged;
        // 
        // picPreview
        // 
        picPreview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        picPreview.BackColor = Color.FromArgb(245, 245, 245);
        picPreview.BorderStyle = BorderStyle.FixedSingle;
        picPreview.Location = new Point(365, 286);
        picPreview.Name = "picPreview";
        picPreview.Size = new Size(759, 386);
        picPreview.SizeMode = PictureBoxSizeMode.Zoom;
        picPreview.TabIndex = 22;
        picPreview.TabStop = false;
        // 
        // grpSession
        // 
        grpSession.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpSession.Controls.Add(lblCaptureCount);
        grpSession.Controls.Add(nudCaptureCount);
        grpSession.Controls.Add(lblInterval);
        grpSession.Controls.Add(nudIntervalMs);
        grpSession.Controls.Add(lblWheel);
        grpSession.Controls.Add(nudWheelSteps);
        grpSession.Controls.Add(lblCountdown);
        grpSession.Controls.Add(nudCountdown);
        grpSession.Controls.Add(lblScrollMethod);
        grpSession.Controls.Add(cmbScrollMethod);
        grpSession.Location = new Point(16, 156);
        grpSession.Name = "grpSession";
        grpSession.Size = new Size(1108, 110);
        grpSession.TabIndex = 23;
        grpSession.TabStop = false;
        grpSession.Text = "自动模式参数";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1140, 689);
        Controls.Add(grpSession);
        Controls.Add(picPreview);
        Controls.Add(lstCaptures);
        Controls.Add(lblStatus);
        Controls.Add(lblRegion);
        Controls.Add(btnMoveDown);
        Controls.Add(btnMoveUp);
        Controls.Add(btnRemoveSelected);
        Controls.Add(btnExportPdf);
        Controls.Add(btnStop);
        Controls.Add(btnStartAuto);
        Controls.Add(btnStartManual);
        Controls.Add(btnCaptureNow);
        Controls.Add(btnSelectRegion);
        MinimumSize = new Size(1156, 728);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Scroll Capture PDF Tool";
        ((System.ComponentModel.ISupportInitialize)nudCaptureCount).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudIntervalMs).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudWheelSteps).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudCountdown).EndInit();
        ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
        grpSession.ResumeLayout(false);
        grpSession.PerformLayout();
        ResumeLayout(false);
    }
}
