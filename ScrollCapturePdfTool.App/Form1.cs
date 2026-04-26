namespace ScrollCapturePdfTool.App;

public partial class Form1 : Form
{
    private bool suppressRestore;

    public Form1()
    {
        InitializeComponent();

        Icon? appIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        if (appIcon is not null)
        {
            Icon = appIcon;
        }
    }

    private async void btnStartSession_Click(object sender, EventArgs e)
    {
        suppressRestore = false;
        Hide();

        try
        {
            await Task.Delay(150);

            using RegionSelectionForm selector = new();
            if (selector.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            using CaptureSessionOverlay session = new(selector.SelectedRegion);
            session.SessionContinuing += (_, _) => suppressRestore = true;
            session.ShowDialog(this);
        }
        finally
        {
            bool shouldRestore = !suppressRestore;
            suppressRestore = false;

            if (shouldRestore)
            {
                Show();
                Activate();
            }
        }
    }
}
