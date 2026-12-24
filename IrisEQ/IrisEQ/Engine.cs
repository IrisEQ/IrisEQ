using NAudio.CoreAudioApi;
using NAudio.Dsp;
using NAudio.Wave;

namespace IrisEQ;

// Mic -> buffer -> 9 peaking filters -> virtual cable
public class Engine : ISampleProvider
{
    public static readonly int[] Freqs = { 62, 125, 250, 500, 1000, 2000, 4000, 8000, 16000 };
    public event Action<string> Failed;
    public bool Running => capture != null;
    public WaveFormat WaveFormat => source.WaveFormat;

    WasapiCapture capture;
    WasapiOut output;
    ISampleProvider source;
    volatile BiQuadFilter[][] filters;
    public FxOptions Fx = new();
    Effects[] fx;
    float[] gains = new float[9];
    public volatile float Volume = 1, ListenVolume = 1; // 0 to 2 (200%)
    volatile float peak;
    public float TakePeak() { var p = peak; peak = 0; return p; } // loudest raw input since last call
    WasapiOut monitor;                            // live listen
    volatile BufferedWaveProvider monitorBuffer;  // copy of the processed audio
    byte[] bytes = Array.Empty<byte>();
    public event Action<string> ListenFailed;

    public void Start(MMDevice mic, MMDevice cable)
    {
        Stop();
        capture = new WasapiCapture(mic, true, 20);
        var buffer = new BufferedWaveProvider(capture.WaveFormat) { DiscardOnBufferOverflow = true };
        source = buffer.ToSampleProvider();
        Build();
        fx = Enumerable.Range(0, WaveFormat.Channels).Select(_ => new Effects(WaveFormat.SampleRate, Fx)).ToArray();
        capture.DataAvailable += (_, e) =>
        {
            if (buffer.BufferedDuration.TotalMilliseconds > 120) buffer.ClearBuffer(); // limit delay
            buffer.AddSamples(e.Buffer, 0, e.BytesRecorded);
        };
        capture.RecordingStopped += (_, e) => { if (e.Exception != null) Failed?.Invoke(e.Exception.Message); };
        output = new WasapiOut(cable, AudioClientShareMode.Shared, true, 30);
        output.PlaybackStopped += (_, e) => { if (e.Exception != null) Failed?.Invoke(e.Exception.Message); };
        output.Init(this);
        capture.StartRecording();
        output.Play();
    }

    // Also plays the processed mic on a second device. Pass null to turn it off.
    public void Listen(MMDevice device)
    {
        monitorBuffer = null;
        monitor?.Dispose();
        monitor = null;
        if (device == null || !Running) return;
        var buffer = new BufferedWaveProvider(WaveFormat) { DiscardOnBufferOverflow = true };
        monitor = new WasapiOut(device, AudioClientShareMode.Shared, true, 30);
        monitor.PlaybackStopped += (_, e) => { if (e.Exception != null) ListenFailed?.Invoke(e.Exception.Message); };
        monitor.Init(buffer);
        monitor.Play();
        monitorBuffer = buffer;
    }

    public void SetGains(float[] value)
    {
        gains = (float[])value.Clone();
        if (source != null) Build();
    }

    void Build()
    {
        int rate = WaveFormat.SampleRate;
        filters = Enumerable.Range(0, WaveFormat.Channels).Select(_ => Freqs
            .Select((f, i) => f < rate / 2 ? BiQuadFilter.PeakingEQ(rate, f, 1.4f, gains[i]) : null)
            .Where(x => x != null).ToArray()).ToArray();
    }

    public int Read(float[] data, int offset, int count)
    {
        int read = source.Read(data, offset, count);
        var bank = filters;
        for (int n = 0; n < read; n++)
        {
            float x = data[offset + n];
            if (Math.Abs(x) > peak) peak = Math.Abs(x);
            foreach (var f in bank[n % bank.Length]) x = f.Transform(x);
            data[offset + n] = Math.Clamp(fx[n % fx.Length].Limit(fx[n % fx.Length].Process(x) * Volume), -1f, 1f);
        }
        var copy = monitorBuffer;
        if (copy != null && read > 0)
        {
            if (bytes.Length < read * 4) bytes = new byte[read * 4];
            for (int n = 0; n < read; n++) BitConverter.TryWriteBytes(bytes.AsSpan(n * 4), Math.Clamp(data[offset + n] * ListenVolume, -1f, 1f));
            if (copy.BufferedDuration.TotalMilliseconds > 120) copy.ClearBuffer(); // limit delay
            copy.AddSamples(bytes, 0, read * 4);
        }
        return read;
    }

    public void Stop()
    {
        Listen(null);
        output?.Dispose();
        capture?.Dispose();
        output = null;
        capture = null;
        source = null;
    }
}
