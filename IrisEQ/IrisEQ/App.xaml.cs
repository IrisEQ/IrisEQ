namespace IrisEQ;
public partial class App : Microsoft.UI.Xaml.Application
{
    Microsoft.UI.Xaml.Window window;
    public App() => InitializeComponent();
    protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs e)
    {
        // Elevated helper run: rename the cable's recording device, then quit.
        var args = Environment.GetCommandLineArgs();
        if (args.Length == 3 && args[1] == "--rename") Environment.Exit(VirtualMic.Rename(args[2]));
        if (args.Length == 2 && args[1] == "--setup-mic") Environment.Exit(VirtualMic.Setup()); // run by the installer
        (window = new MainWindow()).Activate();
    }
}
