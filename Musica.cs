using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

partial class Program
{
    // ---------- Música: Jingle Bells, We Wish, Noite Feliz e Deck the Halls ----------
    static void CriarMusica(string caminho)
    {
        var mix = new List<float>();

        Musica(mix, 0.19, true,
            "E5:2 E5:2 E5:4 E5:2 E5:2 E5:4 E5:2 G5:2 C5:3 D5:1 E5:8 " +
            "F5:2 F5:2 F5:3 F5:1 F5:2 E5:2 E5:2 E5:1 E5:1 E5:2 D5:2 D5:2 E5:2 D5:4 G5:4 " +
            "E5:2 E5:2 E5:4 E5:2 E5:2 E5:4 E5:2 G5:2 C5:3 D5:1 E5:8 " +
            "F5:2 F5:2 F5:3 F5:1 F5:2 E5:2 E5:2 E5:1 E5:1 G5:2 G5:2 F5:2 D5:2 C5:8",
            "C3:8 C3:8 C3:8 C3:8 F3:8 C3:8 G2:8 G2:8 C3:8 C3:8 C3:8 C3:8 F3:8 C3:8 G2:8 C3:8");

        Musica(mix, 0.19, false,
            "G4:2 C5:2 C5:1 D5:1 C5:1 B4:1 A4:2 A4:2 A4:2 D5:2 D5:1 E5:1 D5:1 C5:1 B4:2 G4:2 G4:2 " +
            "E5:2 E5:1 F5:1 E5:1 D5:1 C5:2 A4:2 G4:1 G4:1 A4:2 D5:2 B4:2 C5:6",
            "R:2 C3:6 F3:6 D3:6 G2:6 E3:6 A2:6 G2:6 C3:6");

        Musica(mix, 0.27, false,
            "G4:3 A4:1 G4:2 E4:6 G4:3 A4:1 G4:2 E4:6 D5:4 D5:2 B4:6 C5:4 C5:2 G4:6 " +
            "A4:4 A4:2 C5:3 B4:1 A4:2 G4:3 A4:1 G4:2 E4:6 A4:4 A4:2 C5:3 B4:1 A4:2 G4:3 A4:1 G4:2 E4:6 " +
            "D5:4 D5:2 F5:3 D5:1 B4:2 C5:6 E5:6 C5:2 G4:2 E4:2 G4:3 F4:1 D4:2 C4:12",
            "C3:12 C3:12 G2:12 C3:12 F3:12 C3:12 F3:12 C3:12 G2:12 C3:12 C3:6 G2:6 C3:12");

        Musica(mix, 0.18, true,
            "G5:3 F5:1 E5:2 D5:2 C5:2 D5:2 E5:2 C5:2 D5:1 E5:1 F5:1 D5:1 E5:3 D5:1 C5:2 B4:2 C5:4 " +
            "G5:3 F5:1 E5:2 D5:2 C5:2 D5:2 E5:2 C5:2 D5:1 E5:1 F5:1 D5:1 E5:3 D5:1 C5:2 B4:2 C5:4 " +
            "D5:3 E5:1 F5:2 D5:2 E5:3 F5:1 G5:2 D5:2 E5:1 F#5:1 G5:2 A5:1 B5:1 C6:2 B5:2 A5:2 G5:4 " +
            "G5:3 F5:1 E5:2 D5:2 C5:2 D5:2 E5:2 C5:2 A5:1 A5:1 A5:1 A5:1 G5:3 F5:1 E5:2 D5:2 C5:4",
            "C3:8 C3:8 G2:8 C3:8 C3:8 C3:8 G2:8 C3:8 G2:8 C3:8 C3:8 G2:8 C3:8 C3:8 F3:8 C3:8");

        Musica(mix, 0.19, true,
            "G4:2 E5:2 D5:2 C5:2 G4:6 G4:1 G4:1 G4:2 E5:2 D5:2 C5:2 A4:8 " +
            "A4:2 F5:2 E5:2 D5:2 B4:8 G5:2 G5:2 F5:2 D5:2 E5:8",
            "C3:8 C3:8 C3:8 F3:8 F3:8 G2:8 G2:8 C3:8");

        Musica(mix, 0.22, false,
            "C6:4 B5:3 A5:1 G5:6 F5:2 E5:4 D5:4 C5:6 G5:2 A5:6 A5:2 B5:6 B5:2 C6:8",
            "C3:8 C3:8 G2:8 C3:8 F3:8 G2:8 C3:8");

        Musica(mix, 0.21, false,
            "E5:2 E5:2 F5:2 G5:2 G5:2 F5:2 E5:2 D5:2 C5:2 C5:2 D5:2 E5:2 E5:3 D5:1 D5:4 " +
            "E5:2 E5:2 F5:2 G5:2 G5:2 F5:2 E5:2 D5:2 C5:2 C5:2 D5:2 E5:2 D5:3 C5:1 C5:4",
            "C3:8 G2:8 C3:8 G2:8 C3:8 G2:8 C3:8 C3:8");

        Musica(mix, 0.23, false,
            "G4:2 C5:3 C5:1 C5:2 E5:2 D5:3 C5:1 D5:2 E5:2 C5:3 C5:1 E5:2 G5:2 A5:6 A5:2 " +
            "G5:3 E5:1 E5:2 C5:2 D5:3 C5:1 D5:2 E5:2 C5:3 A4:1 A4:2 G4:2 C5:8",
            "R:2 C3:8 G2:8 C3:8 F3:8 C3:8 G2:8 F3:8 C3:8");

        // Normaliza o volume e grava WAV 16 bits
        float pico = 0.01f;
        foreach (float v in mix) pico = Math.Max(pico, Math.Abs(v));

        using var w = new BinaryWriter(File.Create(caminho));
        int tamanho = mix.Count * 2;
        w.Write(Encoding.ASCII.GetBytes("RIFF"));
        w.Write(36 + tamanho);
        w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
        w.Write(16);
        w.Write((short)1);
        w.Write((short)1);
        w.Write(Taxa);
        w.Write(Taxa * 2);
        w.Write((short)2);
        w.Write((short)16);
        w.Write(Encoding.ASCII.GetBytes("data"));
        w.Write(tamanho);
        foreach (float v in mix) w.Write((short)(v / pico * 26000));
    }

    static void Musica(List<float> mix, double colcheia, bool guizos, string melodia, string baixo)
    {
        int inicio = mix.Count;
        Voz(mix, inicio, colcheia, melodia, 1.0, true);
        Voz(mix, inicio, colcheia, baixo, 0.55, false);

        if (guizos) // chocalho de trenó a cada tempo
            for (int p = inicio; p < mix.Count; p += (int)(colcheia * 2 * Taxa))
                for (int i = 0; i < 1500 && p + i < mix.Count; i++)
                    mix[p + i] += (float)((rnd.NextDouble() - 0.5) * 0.25 * Math.Exp(-i / 300.0));

        for (int i = 0; i < Taxa; i++) mix.Add(0); // pausa entre músicas
    }

    static void Voz(List<float> mix, int pos, double colcheia, string notas, double volume, bool sino)
    {
        foreach (string nota in notas.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] p = nota.Split(':');
            int n = (int)(int.Parse(p[1]) * colcheia * Taxa);
            if (p[0] != "R")
            {
                int semitom = "C D EF G A B".IndexOf(p[0][0]);
                int midi = 12 * (p[0][^1] - '0' + 1) + semitom
                         + (p[0].Contains('#') ? 1 : 0);
                double f = 440 * Math.Pow(2, (midi - 69) / 12.0);
                int cauda = n + Taxa / 4; // a nota ressoa um pouco
                while (mix.Count < pos + cauda) mix.Add(0);

                for (int i = 0; i < cauda; i++)
                {
                    double t = (double)i / Taxa, a = 2 * Math.PI * f * t;
                    double env = Math.Min(1, t / 0.01) * Math.Exp(-t * 3)
                               * Math.Min(1, (cauda - i) / 500.0);
                    double onda = Math.Sin(a);
                    if (sino) onda += 0.4 * Math.Sin(2 * a) * Math.Exp(-t * 4)
                                    + 0.2 * Math.Sin(3 * a) * Math.Exp(-t * 6);
                    mix[pos + i] += (float)(onda * env * volume);
                }
            }
            pos += n;
        }
    }

    static void TocarMusica(string caminho)
    {
        try
        {
            var info = new ProcessStartInfo { UseShellExecute = false };
            if (OperatingSystem.IsWindows())
            {
                info.FileName = "powershell";
                info.Arguments = $"-NoProfile -c (New-Object Media.SoundPlayer '{caminho}').PlaySync()";
            }
            else
            {
                info.FileName = OperatingSystem.IsMacOS() ? "afplay" : "aplay";
                if (info.FileName == "aplay") info.ArgumentList.Add("-q");
                info.ArgumentList.Add(caminho);
                info.RedirectStandardError = true;
            }
            som = Process.Start(info);
        }
        catch { som = null; } // sem player de áudio: segue sem som
    }

    static void PararMusica()
    {
        try { if (som != null && !som.HasExited) som.Kill(); }
        catch (InvalidOperationException) { }
        som = null;
    }
}
