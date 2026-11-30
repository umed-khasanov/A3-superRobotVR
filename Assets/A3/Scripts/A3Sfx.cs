using System;
using UnityEngine;

// Procedural sound effects (no audio files needed): shoot, break, hurt, clank, start.
public static class A3Sfx
{
    const int Rate = 44100;
    static AudioClip shoot, boom, hurt, clank, start, click;
    static System.Random rng = new System.Random(7);

    static float Noise() { return (float)(rng.NextDouble() * 2.0 - 1.0); }

    static AudioClip Make(string name, float dur, Func<float, float> f)
    {
        int n = (int)(dur * Rate);
        var d = new float[n];
        for (int i = 0; i < n; i++) d[i] = Mathf.Clamp(f(i / (float)Rate), -1f, 1f);
        var c = AudioClip.Create(name, n, 1, Rate, false);
        c.SetData(d, 0);
        return c;
    }

    static void Build()
    {
        if (shoot != null) return;

        // laser "pew": fast downward sweep
        float ph = 0f;
        shoot = Make("sfx_shoot", 0.28f, t =>
        {
            float freq = Mathf.Lerp(1500f, 260f, Mathf.Clamp01(t / 0.25f));
            ph += 2f * Mathf.PI * freq / Rate;
            float s = Mathf.Sin(ph) + 0.4f * Mathf.Sign(Mathf.Sin(ph * 0.5f));
            return s * 0.35f * Mathf.Exp(-t * 9f);
        });

        // robot break: noise crash + low thump + metal pings
        float lp = 0f, ph2 = 0f;
        boom = Make("sfx_break", 0.9f, t =>
        {
            lp += (Noise() - lp) * 0.35f;                                   // soft noise
            float crash = lp * Mathf.Exp(-t * 5f) * 1.2f;
            ph2 += 2f * Mathf.PI * Mathf.Lerp(130f, 38f, Mathf.Clamp01(t / 0.4f)) / Rate;
            float thump = Mathf.Sin(ph2) * Mathf.Exp(-t * 7f) * 0.9f;
            float ping = (Mathf.Sin(2f * Mathf.PI * 980f * t) + 0.7f * Mathf.Sin(2f * Mathf.PI * 1630f * t)) * Mathf.Exp(-t * 14f) * 0.25f;
            float rattle = Noise() * Mathf.Exp(-t * 3f) * ((Mathf.Sin(t * 70f) > 0.6f) ? 0.35f : 0f);
            return (crash + thump + ping + rattle) * 0.7f;
        });

        // player hurt: low buzz
        hurt = Make("sfx_hurt", 0.35f, t =>
        {
            float saw = 2f * ((t * 110f) % 1f) - 1f;
            return (saw * 0.5f + Noise() * 0.25f) * Mathf.Exp(-t * 7f) * 0.8f;
        });

        // metal clank (parry / hit that does not kill)
        clank = Make("sfx_clank", 0.25f, t =>
        {
            float s = Mathf.Sin(2f * Mathf.PI * 1250f * t) + 0.6f * Mathf.Sin(2f * Mathf.PI * 2010f * t) + 0.4f * Mathf.Sin(2f * Mathf.PI * 3170f * t);
            return s * Mathf.Exp(-t * 22f) * 0.3f + Noise() * Mathf.Exp(-t * 60f) * 0.3f;
        });

        // button press
        click = Make("sfx_click", 0.1f, t => Mathf.Sin(2f * Mathf.PI * 700f * t) * Mathf.Exp(-t * 35f) * 0.6f);

        // GO! rising two-tone
        start = Make("sfx_start", 0.4f, t =>
        {
            float f = t < 0.15f ? 520f : 780f;
            float env = t < 0.15f ? Mathf.Exp(-(t) * 8f) : Mathf.Exp(-(t - 0.15f) * 7f);
            return (Mathf.Sin(2f * Mathf.PI * f * t) + 0.3f * Mathf.Sin(4f * Mathf.PI * f * t)) * env * 0.4f;
        });

        // Own files win: put clips named shoot / break / hurt / clank / click / start
        // into Assets/A3/Resources/A3Audio/ and they replace the generated ones.
        shoot = Own("shoot", shoot); boom = Own("break", boom); hurt = Own("hurt", hurt);
        clank = Own("clank", clank); click = Own("click", click); start = Own("start", start);
    }

    static AudioClip Own(string name, AudioClip fallback)
    {
        var c = Resources.Load<AudioClip>("A3Audio/" + name);
        return c != null ? c : fallback;
    }

    static void Play(AudioClip clip, Vector3 pos, float volume, float pitchVar)
    {
        var go = new GameObject("SFX_" + clip.name);
        go.transform.position = pos;
        var src = go.AddComponent<AudioSource>();
        src.clip = clip;
        src.volume = volume;
        src.pitch = 1f + UnityEngine.Random.Range(-pitchVar, pitchVar);
        src.spatialBlend = 1f;
        src.minDistance = 2f;
        src.maxDistance = 40f;
        src.rolloffMode = AudioRolloffMode.Linear;
        src.Play();
        UnityEngine.Object.Destroy(go, clip.length / Mathf.Max(0.1f, src.pitch) + 0.1f);
    }

    public static void Shoot(Vector3 p) { Build(); Play(shoot, p, 0.7f, 0.12f); }
    public static void Break(Vector3 p) { Build(); Play(boom, p, 1f, 0.1f); }
    public static void Hurt(Vector3 p)  { Build(); Play(hurt, p, 1f, 0.05f); }
    public static void Clank(Vector3 p) { Build(); Play(clank, p, 0.8f, 0.15f); }
    public static void Click(Vector3 p) { Build(); Play(click, p, 0.8f, 0.02f); }
    public static void Go(Vector3 p)    { Build(); Play(start, p, 0.9f, 0.02f); }

    // ---- background music: 16 s loop, Am - F - C - G, bass + pad + plucked arpeggio ----
    static AudioClip music;
    public static AudioClip Music()
    {
        if (music != null) return music;
        var own = Resources.Load<AudioClip>("A3Audio/music");
        if (own != null) { music = own; return music; }
        const float bpm = 112f;
        float beat = 60f / bpm;
        float[][] chords =
        {
            new[] { 220.00f, 261.63f, 329.63f },   // Am
            new[] { 174.61f, 220.00f, 261.63f },   // F
            new[] { 261.63f, 329.63f, 392.00f },   // C
            new[] { 196.00f, 246.94f, 293.66f },   // G
        };
        float[] roots = { 55.00f, 43.65f, 65.41f, 49.00f };
        int bars = 8;
        float dur = bars * 4f * beat;
        music = Make("music_loop", dur, t =>
        {
            float b = t / beat;                       // beats elapsed
            int bar = Mathf.Min((int)(b / 4f), bars - 1);
            int ci = (bar / 2) % 4;
            var ch = chords[ci];

            // bass: one note per beat
            float bt = (b % 1f) * beat;
            float bass = Mathf.Sin(2f * Mathf.PI * roots[ci] * t) * Mathf.Exp(-bt * 4f) * 0.5f;

            // pad: soft chord, slow swell per bar
            float barPos = (b % 4f) / 4f;
            float padEnv = 0.5f - 0.5f * Mathf.Cos(2f * Mathf.PI * barPos);
            float pad = 0f;
            for (int i = 0; i < 3; i++) pad += Mathf.Sin(2f * Mathf.PI * ch[i] * 0.5f * t);
            pad *= 0.06f * padEnv;

            // arpeggio: 8th notes, plucked
            int step = (int)(b * 2f);
            float st = (b * 2f % 1f) * beat * 0.5f;
            float f = ch[step % 3] * ((step % 8) >= 4 ? 2f : 1f);
            float arp = (Mathf.Sin(2f * Mathf.PI * f * t) + 0.3f * Mathf.Sin(4f * Mathf.PI * f * t)) * Mathf.Exp(-st * 9f) * 0.22f;

            return (bass + pad + arp) * 0.8f;
        });
        return music;
    }
}
