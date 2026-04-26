namespace ScrollCapturePdfTool.App;

partial class Form1
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblTitle = null!;
    private Label lblDescription = null!;
    private Button btnStartSession = null!;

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
        lblTitle = new Label();
        lblDescription = new Label();
        btnStartSession = new Button();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 134);
        lblTitle.Location = new Point(28, 24);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(296, 31);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Scroll Capture PDF Tool";
        // 
        // lblDescription
        // 
        lblDescription.Location = new Point(31, 69);
        lblDescription.Name = "lblDescription";
        lblDescription.Size = new Size(513, 69);
        lblDescription.TabIndex = 1;
        lblDescription.Text = "点击下方按钮后先框选网页区域，然后进入常驻截图界面。选区会持续显示，手动滚动、自动滚动、截图和导出 PDF 操作都会围绕选区进行。";
        // 
        // btnStartSession
        // 
        btnStartSession.BackColor = Color.FromArgb(33, 123, 244);
        btnStartSession.FlatStyle = FlatStyle.Flat;
        btnStartSession.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 134);
        btnStartSession.ForeColor = Color.White;
        btnStartSession.Location = new Point(31, 148);
        btnStartSession.Name = "btnStartSession";
        btnStartSession.Size = new Size(220, 46);
        btnStartSession.TabIndex = 2;
        btnStartSession.Text = "开始框选截图会话";
        btnStartSession.UseVisualStyleBackColor = false;
        btnStartSession.Click += btnStartSession_Click;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(582, 228);
        Controls.Add(btnStartSession);
        Controls.Add(lblDescription);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Scroll Capture PDF Tool";
        ResumeLayout(false);
        PerformLayout();
    }
}
