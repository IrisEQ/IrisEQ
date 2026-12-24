using NAudio.Dsp;
namespace IrisEQ;

public class FxOptions
{
    public string Voice { get; set; } = "None";
    public HashSet<string> On { get; set; } = new() { "Limiter" };
    public float Pitch { get; set; } = 5;     // semitones for Deep / High
    public float Delay { get; set; } = 300;   // echo, ms
    public float Room { get; set; } = 50;     // reverb size: room -> hall -> cave
    public bool Has(string n) { lock (On) return On.Contains(n); }
}

// One instance per audio channel.
class Effects
{
    readonly int rate; readonly FxOptions o;
    readonly float[] shift = new float[8192], echo, chorus = new float[4096];
    readonly float[][] combs, passes;
    readonly Spectral denoise = new(false), whisper = new(true);
    readonly BiQuadFilter high, low, under, ess;
    int w, e, c, r; double phase, t; float env, gate, essEnv, comp;

    public Effects(int sampleRate, FxOptions options)
    {
        rate = sampleRate; o = options;
        echo = new float[rate];
        combs = new[] { 1557, 1617, 1491, 1422 }.Select(n => new float[n * rate / 44100]).ToArray();
        passes = new[] { 225, 556 }.Select(n => new float[n * rate / 44100]).ToArray();
        high = BiQuadFilter.HighPassFilter(rate, 400, 0.9f);
        low = BiQuadFilter.LowPassFilter(rate, 3200, 0.9f);
        under = BiQuadFilter.LowPassFilter(rate, 600, 1.2f);
        ess = BiQuadFilter.HighPassFilter(rate, 5500, 0.7f);
    }

    static float Tap(float[] b, int write, double delay)
    {
        double p = (write - delay + b.Length * 2) % b.Length; int i = (int)p; float f = (float)(p - i);
        return b[i] * (1 - f) + b[(i + 1) % b.Length] * f;
    }

    // Two crossfaded moving read heads over a short delay line.
    float Shift(float x, double semitones)
    {
        const double size = 2048;
        shift[w] = x;
        phase = (phase + (1 - Math.Pow(2, semitones / 12)) / size + 1) % 1;
        double p2 = (phase + 0.5) % 1;
        float y = Tap(shift, w, phase * size) * (float)Math.Sin(Math.PI * phase) * (float)Math.Sin(Math.PI * phase)
                + Tap(shift, w, p2 * size) * (float)Math.Sin(Math.PI * p2) * (float)Math.Sin(Math.PI * p2);
        w = (w + 1) % shift.Length;
        return y;
    }

    public float Process(float x)
    {
        t += 1.0 / rate;
        if (o.Has("Noise suppression")) x = denoise.Process(x);
        env = Math.Max(Math.Abs(x), env * 0.999f);
        gate += ((env > 0.015f ? 1 : 0) - gate) * 0.002f;
        if (o.Has("Noise gate")) x *= gate;
        float s = ess.Transform(x);
        essEnv = Math.Max(Math.Abs(s), essEnv * 0.995f);
        if (o.Has("De-esser") && essEnv > 0.08f) x -= s * (1 - 0.08f / essEnv);

        float Sin(double hz) => (float)Math.Sin(2 * Math.PI * hz * t);
        x = o.Voice switch
        {
            "Deep" => Shift(x, -o.Pitch),
            "High" => Shift(x, o.Pitch),
            "Robot" => x * Sin(60) * 1.6f,
            "Alien" => Shift(x, 3 + 2 * Sin(6)),
            "Whisper" => whisper.Process(x) * 1.5f,
            "Radio" => MathF.Tanh(low.Transform(high.Transform(x)) * 5) * 0.5f,
            "Telephone" => low.Transform(high.Transform(x)),
            "Megaphone" => MathF.Tanh(high.Transform(x) * 12) * 0.7f,
            "Underwater" => under.Transform(x) * (1 + 0.35f * Sin(3)),
            _ => x
        };

        chorus[c] = x;
        if (o.Has("Chorus")) x = (x + Tap(chorus, c, rate * (0.018 + 0.004 * Sin(0.8))) + Tap(chorus, c, rate * (0.027 + 0.005 * Sin(1.3)))) * 0.5f;
        c = (c + 1) % chorus.Length;

        float old = Tap(echo, e, Math.Clamp(o.Delay * rate / 1000, 1, rate - 2));
        echo[e] = o.Has("Echo") ? x + old * 0.4f : 0;
        e = (e + 1) % echo.Length;
        if (o.Has("Echo")) x += old * 0.5f;

        float wet = 0, feedback = o.Has("Reverb") ? 0.7f + o.Room * 0.0027f : 0;
        foreach (var b in combs) { int i = r % b.Length; float y = b[i]; b[i] = o.Has("Reverb") ? x + y * feedback : 0; wet += y * 0.25f; }
        foreach (var b in passes) { int i = r % b.Length; float y = b[i]; b[i] = wet + y * 0.5f; wet = y - wet * 0.5f; }
        r = (r + 1) % int.MaxValue;
        if (o.Has("Reverb")) x += wet * 0.35f;

        comp = Math.Max(Math.Abs(x), comp * 0.9995f);
        if (o.Has("Compressor")) x *= (comp > 0.2f ? MathF.Pow(0.2f / comp, 0.6f) : 1) * 1.6f;
        return x;
    }

    // Applied after the volume slider.
    public float Limit(float x) => o.Has("Limiter") && Math.Abs(x) > 0.8f
        ? MathF.Sign(x) * (0.8f + 0.19f * MathF.Tanh((Math.Abs(x) - 0.8f) / 0.19f)) : x;
}

// Short-time FFT: either subtracts the steady noise floor, or randomizes phase (whisper).
class Spectral
{
    const int N = 512, Hop = 128;
    readonly bool whisper; readonly Random random = new();
    readonly float[] input = new float[N], output = new float[N], floor = new float[N];
    readonly Complex[] bins = new Complex[N];
    int pos;
    public Spectral(bool whisper) { this.whisper = whisper; Array.Fill(floor, 1f); }

    public float Process(float x)
    {
        input[N - Hop + pos] = x;
        float result = output[pos];
        if (++pos < Hop) return result;
        pos = 0;
        for (int i = 0; i < N; i++) { bins[i].X = input[i] * (float)FastFourierTransform.HannWindow(i, N); bins[i].Y = 0; }
        FastFourierTransform.FFT(true, 9, bins);
        for (int i = 0; i <= N / 2; i++)
        {
            float m = MathF.Sqrt(bins[i].X * bins[i].X + bins[i].Y * bins[i].Y);
            if (whisper)
            {
                float a = (float)(random.NextDouble() * Math.Tau);
                bins[i].X = m * MathF.Cos(a); bins[i].Y = m * MathF.Sin(a);
            }
            else
            {
                floor[i] = m < floor[i] ? m : floor[i] * 1.004f + 1e-9f;
                float g = m > 0 ? Math.Max(0.1f, 1 - 2 * floor[i] / m) : 0;
                bins[i].X *= g; bins[i].Y *= g;
            }
            if (i > 0 && i < N / 2) { bins[N - i].X = bins[i].X; bins[N - i].Y = -bins[i].Y; }
        }
        FastFourierTransform.FFT(false, 9, bins);
        Array.Copy(output, Hop, output, 0, N - Hop); Array.Clear(output, N - Hop, Hop);
        for (int i = 0; i < N; i++) output[i] += bins[i].X * (float)FastFourierTransform.HannWindow(i, N) / 1.5f;
        Array.Copy(input, Hop, input, 0, N - Hop);
        return result;
    }
}
