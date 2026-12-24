using System.Diagnostics;
using System.Text.Json;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using NAudio.CoreAudioApi;
using Windows.UI;

namespace IrisEQ;

public class Settings
{
    public string Mic { get; set; }
    public float[] Gains { get; set; } = new float[9];
    public bool EqOn { get; set; } = true;
    public bool Linked { get; set; }
    public FxOptions Fx { get; set; } = new();
    public int Theme { get; set; }
    public bool? Dark { get; set; } // null = the palette's usual mode
    public string ListenDevice { get; set; }
    public double Volume { get; set; } = 100;
    public double ListenVolume { get; set; } = 100;
}

public sealed partial class MainWindow : Window
{
    static readonly string Dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "IrisEQ");
    static readonly string FilePath = Path.Combine(Dir, "settings.json");
    static readonly (string Name, float[] Gains)[] PresetList =
    {
        ("Flat",      new float[] { 0,0,0,0,0,0,0,0,0 }),
        ("Clear",     new float[] { -6,-4,-2,0,1,3,4,3,1 }),
        ("Podcast",   new float[] { -3,2,3,-1,0,2,3,1,0 }),
        ("Warm",      new float[] { 1,4,3,1,0,-1,-2,-2,-3 }),
        ("Deep",      new float[] { 5,6,4,1,-1,-1,0,0,0 }),
        ("Bright",    new float[] { -2,-2,-1,0,1,3,5,5,4 }),
        ("De-mud",    new float[] { -2,-2,-5,-4,0,1,2,1,0 }),
        ("Less hiss", new float[] { 0,0,0,0,0,0,-2,-7,-10 })
    };

    readonly Slider[] sliders = new Slider[9];
    readonly Engine engine = new();
    readonly Settings s = Load();
    bool busy = true;
    readonly Microsoft.UI.Xaml.Shapes.Rectangle[] bars = new Microsoft.UI.Xaml.Shapes.Rectangle[48];
    readonly DispatcherTimer meter = new() { Interval = TimeSpan.FromMilliseconds(40) };

    public MainWindow()
    {
        InitializeComponent();
        Title = "IrisEQ";
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(DragArea);
        ((OverlappedPresenter)AppWindow.Presenter).SetBorderAndTitleBar(true, false); // own window buttons
        AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "IrisEQ Icon 4 mic.ico"));
        var scale = GetDpiForWindow(WinRT.Interop.WindowNative.GetWindowHandle(this)) / 96.0;
        AppWindow.Resize(new((int)(580 * scale), (int)(780 * scale)));

        for (int i = 0; i < 9; i++)
        {
            int band = i;
            Bands.ColumnDefinitions.Add(new ColumnDefinition());
            var cell = new Grid();
            cell.RowDefinitions.Add(new RowDefinition());
            cell.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            sliders[i] = new Slider { Orientation = Orientation.Vertical, Minimum = -12, Maximum = 12, StepFrequency = 0.5, Value = s.Gains[i], HorizontalAlignment = HorizontalAlignment.Center, Height = 220, TickFrequency = 6, TickPlacement = Microsoft.UI.Xaml.Controls.Primitives.TickPlacement.Outside };
            sliders[i].ValueChanged += (_, e) => Changed(band, (float)(e.NewValue - e.OldValue));
            var f = Engine.Freqs[i];
            var label = new TextBlock { Text = f < 1000 ? $"{f} Hz" : $"{f / 1000} kHz", FontSize = 12, Margin = new(0, 8, 0, 0), HorizontalAlignment = HorizontalAlignment.Center };
            Grid.SetRow(label, 1);
            cell.Children.Add(sliders[i]);
            cell.Children.Add(label);
            Grid.SetColumn(cell, i);
            Bands.Children.Add(cell);
        }
        Preset.Items.Add("Custom");
        foreach (var p in PresetList) Preset.Items.Add(p.Name);
        Preset.SelectionChanged += (_, _) => { if (!busy && Preset.SelectedIndex > 0) Apply(PresetList[Preset.SelectedIndex - 1].Gains); };
        for (int i = 0; i < Palettes.Length; i++)
        {
            int index = i;
            var dot = new Button { Style = (Style)Application.Current.Resources["Dot"], Background = new SolidColorBrush(Rgb(Palettes[i].Light[8])) };
            ToolTipService.SetToolTip(dot, Palettes[i].Name);
            Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(dot, Palettes[i].Name + " colors");
            dot.Click += (_, _) => { s.Theme = index; SetTheme(index); Save(); };
            Themes.Children.Add(dot);
        }
        var mode = new Button { Content = new FontIcon { Glyph = "\uE793", FontSize = 16 }, Background = new SolidColorBrush(Colors.Transparent), BorderThickness = new(0), Padding = new(6) };
        ToolTipService.SetToolTip(mode, "Light or dark mode");
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(mode, "Light or dark mode");
        mode.Click += (_, _) => { s.Dark = Root.RequestedTheme != ElementTheme.Dark; SetTheme(s.Theme); Save(); };
        Themes.Children.Add(mode);
        SetTheme(Math.Clamp(s.Theme, 0, Palettes.Length - 1));

        var accent = (Brush)((ResourceDictionary)Application.Current.Resources.ThemeDictionaries["Default"])["Accent"];
        for (int i = 0; i < bars.Length; i++)
        {
            bars[i] = new() { Height = 2, RadiusX = 2, RadiusY = 2, Fill = accent, Margin = new(1, 0, 1, 0), VerticalAlignment = VerticalAlignment.Center };
            Meter.ColumnDefinitions.Add(new ColumnDefinition());
            Grid.SetColumn(bars[i], i);
            Meter.Children.Add(bars[i]);
        }
        meter.Tick += (_, _) => UpdateMeter();
        meter.Start();

        MicVolume.Value = s.Volume;
        ListenVolume.Value = s.ListenVolume;
        MicVolume.ValueChanged += (_, _) => Update();
        ListenVolume.ValueChanged += (_, _) => Update();

        engine.Fx = s.Fx;
        BuildEffects();
        Pages.SelectionChanged += (_, _) => ShowPage();
        Pages.SelectedItem = Pages.Items[0];
        EqOn.IsOn = s.EqOn;
        Linked.IsChecked = s.Linked;
        EqOn.Toggled += (_, _) => Update();
        Linked.Click += (_, _) => Update();
        LoadMics();
        LoadOutputs();
        Mics.SelectionChanged += (_, _) => { if (!busy) { Update(); if (engine.Running) Start(); } };
        engine.Failed += m => DispatcherQueue.TryEnqueue(() => Stop("Audio stopped: " + m));
        Closed += (_, _) => { meter.Stop(); Save(); engine.Stop(); };
        Listen.Toggled += (_, _) => ApplyListen();
        Outputs.SelectionChanged += (_, _) => { if (!busy) { Update(); ApplyListen(); Save(); } };
        engine.ListenFailed += m => DispatcherQueue.TryEnqueue(() => ListenError(m));
        busy = false;
        Update();
    }

    // Speakers and headphones only: playing into the cable would double the mic.
    void LoadOutputs()
    {
        var devices = new MMDeviceEnumerator();
        var outputs = devices.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active)
            .Where(d => !d.FriendlyName.Contains("CABLE") && !d.FriendlyName.Contains("VB-Audio") && !d.FriendlyName.StartsWith("IrisEQ")).ToList();
        var standard = devices.HasDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia)
            ? devices.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia).ID : null;
        Outputs.ItemsSource = outputs;
        Outputs.SelectedItem = outputs.FirstOrDefault(d => d.ID == s.ListenDevice)
            ?? outputs.FirstOrDefault(d => d.ID == standard) ?? outputs.FirstOrDefault();
    }

    void ApplyListen()
    {
        try
        {
            engine.Listen(Listen.IsOn ? Outputs.SelectedItem as MMDevice : null);
            if (Listen.IsOn && !engine.Running) Status.Text = "Press Start to hear yourself.";
        }
        catch (Exception ex) { ListenError(ex.Message); }
    }

    void ListenError(string message)
    {
        Listen.IsOn = false;
        Status.Text = "Live listen failed: " + message;
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern uint GetDpiForWindow(IntPtr hwnd);

    static Color Rgb(uint c) => ColorHelper.FromArgb(255, (byte)(c >> 16), (byte)(c >> 8), (byte)c);

    // Colors: background, card, track, chip, muted text, outline, text, off knob, accent 1, accent 2, text on accent.
    static readonly (string Name, uint[] Light, uint[] Dark)[] Palettes =
    {
        ("Peach",
            new uint[] { 0xF6E8DF, 0xFFF7F2, 0xEBD5CF, 0xF6E3DB, 0x6F6D93, 0xC9B9C2, 0x3E3C6E, 0x8B89AB, 0xFE979B, 0xFEAE97, 0x3E3C6E },
            new uint[] { 0x1E1D33, 0x2A2946, 0x45436B, 0x36345A, 0xB9B3CF, 0x5C5983, 0xF6E8DF, 0xA8A3C4, 0xFE979B, 0xFEAE97, 0x2C2A52 }),
        ("Violet",
            new uint[] { 0xEFEFFB, 0xFBFBFF, 0xD9DAF2, 0xE5E6F8, 0x63668A, 0xBFC1E0, 0x23244A, 0x8A8DB5, 0x6C5CFF, 0x3DB5FF, 0xFFFFFF },
            new uint[] { 0x14151B, 0x1F212B, 0x3A3E4D, 0x2A2D38, 0xA3A7B7, 0x4A4F60, 0xF1F2F7, 0xA9ABB4, 0x6C5CFF, 0x3DB5FF, 0xFFFFFF }),
        ("Orange",
            new uint[] { 0xF7EEE6, 0xFFF9F4, 0xE9D8C9, 0xF1E4D8, 0x80695A, 0xCDB8A8, 0x4A3428, 0xA48C7C, 0xE09B72, 0xEDB890, 0x3A2114 },
            new uint[] { 0x1B1714, 0x26211D, 0x473C34, 0x332C26, 0xB9A89B, 0x5F5248, 0xF6ECE3, 0xAD9D91, 0xD9966F, 0xE8B48E, 0x2E1A0F }),
        ("Mint",
            new uint[] { 0xEAF5EF, 0xF8FFFB, 0xCCE4D8, 0xDDEFE5, 0x52766A, 0xAFCBBE, 0x163C30, 0x6F9486, 0x2FBF71, 0x3DE0C0, 0x0B2A20 },
            new uint[] { 0x101A16, 0x182520, 0x2C443A, 0x213129, 0x93B5A7, 0x3E5C50, 0xE6F7EF, 0x8FA89E, 0x2FBF71, 0x3DE0C0, 0x06221A })
    };

    void SetTheme(int index)
    {
        index = Math.Clamp(index, 0, Palettes.Length - 1);
        bool dark = s.Dark ?? index is 1 or 2;
        var c = dark ? Palettes[index].Dark : Palettes[index].Light;
        var theme = (ResourceDictionary)Application.Current.Resources.ThemeDictionaries["Default"];
        void Paint(string key, uint color) => ((SolidColorBrush)theme[key]).Color = Rgb(color);
        string[] keys = { "IrisBg", "IrisCard", "IrisTrack", "IrisChip", "IrisMuted", "IrisOutline", "IrisInk", "IrisKnobOff" };
        for (int i = 0; i < keys.Length; i++) Paint(keys[i], c[i]);
        Paint("IrisOnAccent", c[10]);
        Paint("TextFillColorPrimaryBrush", c[6]);
        Paint("DefaultTextForegroundThemeBrush", c[6]);
        var accent = (LinearGradientBrush)theme["Accent"];
        for (int i = 0; i < 2; i++) accent.GradientStops[i].Color = Rgb(c[8 + i]);
        foreach (var suffix in new[] { "", "Light1", "Light2", "Light3", "Dark1", "Dark2", "Dark3" })
            Application.Current.Resources["SystemAccentColor" + suffix] = Rgb(c[8]);
        Root.RequestedTheme = dark ? ElementTheme.Light : ElementTheme.Dark; // flip to re-read the colors
        Root.RequestedTheme = dark ? ElementTheme.Dark : ElementTheme.Light;
    }

    // The scrollbar fades in while scrolling or with the pointer near it, then fades out.
    void Scroller_Loaded(object sender, RoutedEventArgs e)
    {
        var bar = Find(Scroller);
        if (bar == null) return;
        bar.OpacityTransition = new ScalarTransition { Duration = TimeSpan.FromMilliseconds(300) };
        bar.Opacity = 0;
        bool near = false;
        var idle = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(900) };
        idle.Tick += (_, _) => { idle.Stop(); if (!near) bar.Opacity = 0; };
        void Show() { bar.Opacity = 1; idle.Stop(); idle.Start(); }
        Scroller.ViewChanged += (_, _) => Show();
        Scroller.PointerMoved += (_, a) =>
        {
            near = a.GetCurrentPoint(Scroller).Position.X > Scroller.ActualWidth - 32;
            if (near) Show(); else if (!idle.IsEnabled) bar.Opacity = 0;
        };
        Scroller.PointerExited += (_, _) => { near = false; Show(); };
    }

    static Microsoft.UI.Xaml.Controls.Primitives.ScrollBar Find(DependencyObject parent)
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is Microsoft.UI.Xaml.Controls.Primitives.ScrollBar { Name: "VerticalScrollBar" } bar) return bar;
            if (Find(child) is { } found) return found;
        }
        return null;
    }

    static MMDevice Cable() => new MMDeviceEnumerator().EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active)
        .FirstOrDefault(d => d.FriendlyName.Contains("CABLE Input"));

    void LoadMics()
    {
        var mics = new MMDeviceEnumerator().EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active).ToList();
        var renamed = mics.Any(d => d.FriendlyName.StartsWith("IrisEQ"));
        mics.RemoveAll(d => d.FriendlyName.StartsWith("IrisEQ") || d.FriendlyName.Contains("CABLE Output"));
        Mics.ItemsSource = mics;
        Mics.SelectedItem = mics.FirstOrDefault(d => d.ID == s.Mic) ?? mics.FirstOrDefault();
        bool cable = Cable() != null;
        GetCable.Visibility = cable ? Visibility.Collapsed : Visibility.Visible;
        CreateMic.Visibility = cable && !renamed ? Visibility.Visible : Visibility.Collapsed;
        Output.Text = renamed ? "Output: IrisEQ (virtual mic)" : cable ? "Output: CABLE Output (not renamed yet)" : "Output: no virtual cable found";
        Status.Text = !cable ? "Audio driver missing. Run the IrisEQ installer and restart Windows."
            : !renamed ? "Press Create IrisEQ mic to finish setup."
            : "Ready. Pick IrisEQ as the mic in your other apps.";
    }

    void Refresh_Click(object sender, RoutedEventArgs e)
    {
        Stop(null);
        busy = true;
        LoadMics();
        LoadOutputs();
        busy = false;
    }

    async void CreateMic_Click(object sender, RoutedEventArgs e)
    {
        var device = new MMDeviceEnumerator().EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active)
            .FirstOrDefault(d => d.FriendlyName.Contains("CABLE Output"));
        if (device == null) { Status.Text = "CABLE Output not found. Enable it in Sound settings, then press Refresh."; return; }
        Stop(null);
        try
        {
            var p = Process.Start(new ProcessStartInfo(Environment.ProcessPath, $"--rename \"{device.ID}\"") { UseShellExecute = true, Verb = "runas" });
            await p.WaitForExitAsync();
            Refresh_Click(sender, e);
            if (p.ExitCode != 0)
            {
                Status.Text = "Windows blocked the rename. Rename CABLE Output to IrisEQ under Recording.";
                Process.Start(new ProcessStartInfo("control.exe", "mmsys.cpl,,1") { UseShellExecute = true });
            }
        }
        catch (System.ComponentModel.Win32Exception) { Status.Text = "Rename cancelled."; }
    }

    void Minimize_Click(object sender, RoutedEventArgs e) => ((OverlappedPresenter)AppWindow.Presenter).Minimize();

    void Maximize_Click(object sender, RoutedEventArgs e)
    {
        var p = (OverlappedPresenter)AppWindow.Presenter;
        if (p.State == OverlappedPresenterState.Maximized) p.Restore(); else p.Maximize();
    }

    void Close_Click(object sender, RoutedEventArgs e) => Close();

    // Scrolling input level: flat bars mean the mic is sending nothing.
    void UpdateMeter()
    {
        for (int i = 0; i < bars.Length - 1; i++) bars[i].Height = bars[i + 1].Height;
        float p = engine.Running ? engine.TakePeak() : 0;
        double db = p > 0 ? 20 * Math.Log10(p) : -60;
        bars[^1].Height = 2 + Math.Clamp((db + 60) / 60, 0, 1) * 34;
        MeterText.Text = !engine.Running ? "Press Start to see your input" : p > 0.003f ? "Receiving sound" : "No sound";
    }

    void ShowPage()
    {
        var i = Pages.Items.IndexOf(Pages.SelectedItem);
        FrameworkElement[] pages = { EqPage, FxPage, DevicePage };
        for (int n = 0; n < 3; n++) pages[n].Visibility = n == i ? Visibility.Visible : Visibility.Collapsed;
    }

    void BuildEffects()
    {
        void Title(string text) => FxPage.Children.Add(new TextBlock { Text = text, FontSize = 16, Margin = new(0, 8, 0, 0) });
        Title("Voice");
        var chips = new VariableSizedWrapGrid { Orientation = Orientation.Horizontal, ItemWidth = 104, ItemHeight = 40 };
        foreach (var name in "None,Deep,High,Robot,Alien,Whisper,Radio,Telephone,Megaphone,Underwater".Split(','))
        {
            var chip = new RadioButton { Content = name, GroupName = "voice", MinWidth = 0, IsChecked = s.Fx.Voice == name };
            chip.Checked += (_, _) => s.Fx.Voice = name;
            chips.Children.Add(chip);
        }
        FxPage.Children.Add(chips);
        void Range(string label, double min, double max, float value, Action<float> set)
        {
            var slider = new Slider { Header = label, Minimum = min, Maximum = max, Value = value };
            slider.ValueChanged += (_, e) => set((float)e.NewValue);
            FxPage.Children.Add(slider);
        }
        void Switches(string title, string names)
        {
            Title(title);
            foreach (var name in names.Split(','))
            {
                var box = new ToggleSwitch { OnContent = name, OffContent = name, IsOn = s.Fx.Has(name) };
                box.Toggled += (_, _) => { lock (s.Fx.On) { if (box.IsOn) s.Fx.On.Add(name); else s.Fx.On.Remove(name); } };
                FxPage.Children.Add(box);
            }
        }
        Range("Deep / High strength", 1, 12, s.Fx.Pitch, v => s.Fx.Pitch = v);
        Switches("Space", "Echo,Reverb,Chorus");
        Range("Echo delay (ms)", 50, 900, s.Fx.Delay, v => s.Fx.Delay = v);
        Range("Reverb size: room, hall, cave", 0, 100, s.Fx.Room, v => s.Fx.Room = v);
        Switches("Mic cleanup", "Noise gate,Noise suppression,Compressor,Limiter,De-esser");
    }

    void Changed(int band, float delta)
    {
        if (busy) return;
        if (Linked.IsChecked == true)
        {
            busy = true;
            if (band > 0) sliders[band - 1].Value += delta / 2;
            if (band < 8) sliders[band + 1].Value += delta / 2;
            busy = false;
        }
        Update();
    }

    void Apply(float[] gains)
    {
        busy = true;
        for (int i = 0; i < 9; i++) sliders[i].Value = gains[i];
        busy = false;
        Update();
    }

    void Update()
    {
        s.Mic = (Mics.SelectedItem as MMDevice)?.ID ?? s.Mic;
        s.Gains = sliders.Select(x => (float)x.Value).ToArray();
        s.ListenDevice = (Outputs.SelectedItem as MMDevice)?.ID ?? s.ListenDevice;
        s.Volume = MicVolume.Value;
        s.ListenVolume = ListenVolume.Value;
        engine.Volume = (float)s.Volume / 100;
        engine.ListenVolume = (float)s.ListenVolume / 100;
        MicVolumeText.Text = $"{s.Volume:0}%";
        ListenVolumeText.Text = $"{s.ListenVolume:0}%";
        s.EqOn = EqOn.IsOn;
        s.Linked = Linked.IsChecked == true;
        EqState.Text = s.EqOn ? "On" : "Off";
        var wasBusy = busy;
        busy = true;
        Preset.SelectedIndex = Array.FindIndex(PresetList, p => p.Gains.SequenceEqual(s.Gains)) + 1; // 0 = Custom
        busy = wasBusy;
        engine.SetGains(s.EqOn ? s.Gains : new float[9]);
    }

    void Start()
    {
        try
        {
            var output = Cable();
            if (Mics.SelectedItem is not MMDevice mic || output == null) { Stop("Select a mic and install VB-CABLE first."); return; }
            engine.Start(mic, output);
            Power.Content = "Stop";
            Status.Text = "Running. Your mic is going to IrisEQ.";
            ApplyListen();
            Save();
        }
        catch (Exception ex) { Stop("Could not start: " + ex.Message); }
    }

    void Stop(string message)
    {
        engine.Stop();
        Power.Content = "Start";
        if (message != null) Status.Text = message;
    }

    void Power_Click(object sender, RoutedEventArgs e)
    {
        if (engine.Running) Stop("Stopped."); else Start();
    }

    static Settings Load()
    {
        try
        {
            var x = JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath));
            if (x != null) x.Fx ??= new();
            return x?.Gains?.Length == 9 ? x : new();
        }
        catch { return new(); }
    }

    void Save()
    {
        try { Directory.CreateDirectory(Dir); File.WriteAllText(FilePath, JsonSerializer.Serialize(s)); }
        catch (IOException) { }
    }
}
