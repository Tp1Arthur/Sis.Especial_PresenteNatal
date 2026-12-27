using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

partial class Program
{
    const int W = 78, H = 23, Taxa = 22050;
    const int Vermelho = 91, Verde = 32, Amarelo = 93, Azul = 94,
              Magenta = 95, Ciano = 96, Branco = 97, Cinza = 90, Marrom = 33;

    static readonly char[,] tela = new char[H, W];
    static readonly int[,] cor = new int[H, W];
    static readonly Random rnd = new Random();
    static readonly double[] neveX = new double[55], neveY = new double[55];
    static Process? som;
    static volatile bool sair;
    static int fogos; // quadros restantes de fogos
    static int cartao; // quadros restantes do cartão
    static bool nevasca, presepio;
    static int surpresa, tempoSurpresa; // presente aberto
    static string nome = "você";

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.CancelKeyPress += (s, e) => { e.Cancel = true; sair = true; };

        Console.Write("Para quem é o presente? ");
        string digitado = (Console.ReadLine() ?? "").Trim();
        if (digitado != "") nome = digitado.Length > 20 ? digitado.Substring(0, 20) : digitado;
        Console.WriteLine($"Embrulhando o presente de {nome}...");
        string wav = Path.Combine(Path.GetTempPath(), "natal_v5.wav");
        CriarMusica(wav);

        Console.Clear();
        Console.CursorVisible = false;
        try
        {
            Caixa(0, 8);
            Escrever(20, 16, "Você ganhou um presente! Aperte ENTER para abrir", Amarelo);
            Renderizar();
            while (!sair && Console.ReadKey(true).Key != ConsoleKey.Enter) { }

            TocarMusica(wav);
            Abrir();
            Titulo();

            for (int i = 0; i < neveX.Length; i++)
            {
                neveX[i] = rnd.Next(W);
                neveY[i] = rnd.Next(H - 3);
            }

            bool musica = true;
            cartao = 70;
            for (int q = 0; !sair; q++)
            {
                if (Console.KeyAvailable)
                {
                    var tecla = Console.ReadKey(true).Key;
                    if (tecla == ConsoleKey.Q) break;
                    if (tecla == ConsoleKey.F) fogos = 24;
                    if (tecla == ConsoleKey.C) { cartao = 70; pagina = -1; tempoVerso = 0; }
                    if (tecla == ConsoleKey.N) nevasca = !nevasca;
                    if (tecla == ConsoleKey.P) presepio = !presepio;
                    if (tecla == ConsoleKey.H) AvancarHistoria();
                    if (tecla == ConsoleKey.V) SortearVersiculo();
                    int caixa = tecla switch
                    {
                        ConsoleKey.D1 or ConsoleKey.NumPad1 => 1,
                        ConsoleKey.D2 or ConsoleKey.NumPad2 => 2,
                        ConsoleKey.D3 or ConsoleKey.NumPad3 => 3,
                        _ => 0
                    };
                    if (caixa > 0) { surpresa = caixa; tempoSurpresa = 60; cartao = 0; pagina = -1; tempoVerso = 0; }
                    if (tecla == ConsoleKey.M)
                    {
                        musica = !musica;
                        if (!musica) PararMusica(); else TocarMusica(wav);
                    }
                }
                if (musica && som != null && som.HasExited && som.ExitCode == 0) TocarMusica(wav);
                if (presepio) Presepio(q); else Cena(q);
                if (cartao > 0) Cartao();
                if (tempoSurpresa > 0) Surpresa();
                Textos();
                Escrever(22, 1, "[1-3] [P]resépio [H]istória [V]ersículo [C]artão [N]eve [F]ogos [M]som [Q]sair", Cinza);
                Renderizar();
                Thread.Sleep(180);
            }
        }
        finally
        {
            PararMusica();
            Console.Write("\u001b[0m");
            Console.CursorVisible = true;
            Console.Clear();
            Console.WriteLine($"Feliz Natal e um ótimo Ano Novo, {nome}!");
        }
    }
}
