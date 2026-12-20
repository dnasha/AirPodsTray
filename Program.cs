using Windows.Devices.Bluetooth.Advertisement;
using Windows.Storage.Streams;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var app = new AirPodsApplicationContext();
        Application.Run(app);
    }
}

internal sealed class AirPodsApplicationContext : ApplicationContext
{
    private const string Prompt = "Click to check AirPods battery";
    private readonly ContextMenuStrip menu = new();
    private readonly NotifyIcon tray;
    private readonly System.Windows.Forms.Timer timeout = new() { Interval = 15000 };
    private readonly Control dispatcher = new();
    private BluetoothLEAdvertisementWatcher? active;

    public AirPodsApplicationContext()
    {
        // The watcher raises events on background threads.
        _ = dispatcher.Handle;
        menu.Items.Add("Exit", null, (_, _) => ExitThread());
        tray = new NotifyIcon {
            Text = Prompt, ContextMenuStrip = menu, Visible = true,
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? SystemIcons.Information
        };
        tray.MouseClick += (_, e) => { if (e.Button == MouseButtons.Left) Scan(); };
        timeout.Tick += (_, _) => Finish("No compatible signal found. Open the case nearby and try again.", false);
    }

    private void Scan()
    {
        if (active != null) return;
        try
        {
            active = new BluetoothLEAdvertisementWatcher();
            active.AdvertisementFilter.Advertisement.ManufacturerData.Add(
                new BluetoothLEManufacturerData { CompanyId = 0x004C });
            active.Received += Received;
            tray.Text = "Scanning for AirPods...";
            active.Start();
            timeout.Start();
        }
        catch (Exception)
        {
            Finish("Unable to scan. Check that Bluetooth is enabled.", false);
        }
    }

    private void Received(BluetoothLEAdvertisementWatcher sender, BluetoothLEAdvertisementReceivedEventArgs args)
    {
        foreach (var section in args.Advertisement.ManufacturerData)
        {
            if (section.CompanyId != 0x004C || section.Data.Length < 27) continue;
            using var reader = DataReader.FromBuffer(section.Data);
            var data = new byte[27];
            reader.ReadBytes(data);
            if (BatteryStatus.Decode(data) is not { } status) continue;
            try
            {
                dispatcher.BeginInvoke((Action)(() => {
                    if (ReferenceEquals(active, sender)) Finish(status.ToString(), true);
                }));
            }
            catch (InvalidOperationException) when (dispatcher.IsDisposed || dispatcher.Disposing) { }
            return;
        }
    }

    private void StopScan()
    {
        timeout.Stop();
        var watcher = active;
        active = null;
        if (watcher == null) return;
        watcher.Received -= Received;
        if (watcher.Status == BluetoothLEAdvertisementWatcherStatus.Started) watcher.Stop();
    }

    private void Finish(string message, bool success)
    {
        if (active == null && success) return;
        StopScan();
        tray.Text = success ? message : Prompt;
        tray.ShowBalloonTip(5000, "AirPods Battery", message, success ? ToolTipIcon.Info : ToolTipIcon.Warning);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !dispatcher.IsDisposed)
        {
            StopScan();
            tray.Dispose();
            menu.Dispose();
            timeout.Dispose();
            dispatcher.Dispose();
        }
        base.Dispose(disposing);
    }
}
