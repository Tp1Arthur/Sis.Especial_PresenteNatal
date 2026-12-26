using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

class Program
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
                    if (tecla == ConsoleKey.C) cartao = 70;
                    if (tecla == ConsoleKey.N) nevasca = !nevasca;
                    if (tecla == ConsoleKey.P) presepio = !presepio;
                    int caixa = tecla switch
                    {
                        ConsoleKey.D1 or ConsoleKey.NumPad1 => 1,
                        ConsoleKey.D2 or ConsoleKey.NumPad2 => 2,
                        ConsoleKey.D3 or ConsoleKey.NumPad3 => 3,
                        _ => 0
                    };
                    if (caixa > 0) { surpresa = caixa; tempoSurpresa = 60; cartao = 0; }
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
                Escrever(22, 1, "[1-3]presentes [P]presépio [C]cartão [N]neve [F]fogos [M]som [Q]sair", Cinza);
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

    // ---------- Desenho ----------
    static void Limpar()
    {
        for (int l = 0; l < H; l++)
            for (int c = 0; c < W; c++) { tela[l, c] = ' '; cor[l, c] = Branco; }
    }

    static void Escrever(int l, int c, string texto, int tom)
    {
        for (int i = 0; i < texto.Length; i++)
        {
            int x = c + i;
            if (l < 0 || l >= H || x < 0 || x >= W || texto[i] == ' ') continue;
            tela[l, x] = texto[i];
            cor[l, x] = tom;
        }
    }

    static void Sprite(int l, int c, int tom, params string[] linhas)
    {
        for (int i = 0; i < linhas.Length; i++) Escrever(l + i, c, linhas[i], tom);
    }

    static void Caixa(int subida, int topo)
    {
        Limpar();
        Sprite(topo - subida, 30, Amarelo,
            @"   __    __",
            @"  (  \  /  )",
            @"   \__\/__/");
        Sprite(topo + 3 - subida, 29, Vermelho,
            "+--------++--------+",
            "|________||________|");
        for (int i = 0; i < 6; i++)
        {
            Escrever(topo + 5 + i, 30, "|       ||       |", Vermelho);
            Escrever(topo + 5 + i, 38, "||", Amarelo);
        }
        Escrever(topo + 11, 30, "+-------++-------+", Vermelho);
    }

    static void Abrir()
    {
        for (int p = 0; p <= 12 && !sair; p++)
        {
            Caixa(p, 8);
            for (int i = 0; i < p * 9; i++)
                Escrever(rnd.Next(Math.Max(0, 12 - p), 13), rnd.Next(39 - p * 3, 40 + p * 3),
                         "*+.o"[rnd.Next(4)].ToString(), 91 + rnd.Next(6));
            Renderizar();
            Thread.Sleep(110);
        }
    }

    static void Titulo()
    {
        var fonte = new Dictionary<char, string>
        {
            ['F'] = "#####|#....|####.|#....|#....", ['E'] = "#####|#....|####.|#....|#####",
            ['L'] = "#....|#....|#....|#....|#####", ['I'] = "#####|..#..|..#..|..#..|#####",
            ['Z'] = "#####|...#.|..#..|.#...|#####", ['N'] = "#...#|##..#|#.#.#|#..##|#...#",
            ['A'] = ".###.|#...#|#####|#...#|#...#", ['T'] = "#####|..#..|..#..|..#..|..#.."
        };

        for (int q = 0; q < 34 && !sair; q++)
        {
            Limpar();
            for (int f = 0; f < 4; f++) // fogos de artifício
            {
                int raio = (q + f * 3) % 8;
                int cx = new[] { 10, 66, 16, 60 }[f], cy = new[] { 4, 5, 18, 17 }[f];
                for (int a = 0; a < 12; a++)
                    Escrever(cy + (int)Math.Round(Math.Sin(a * Math.PI / 6) * raio * 0.5),
                             cx + (int)Math.Round(Math.Cos(a * Math.PI / 6) * raio),
                             raio < 4 ? "*" : ".", 91 + (f + q / 8) % 6);
            }
            Palavra(fonte, "FELIZ", 7, 24, q % 8 < 4 ? Vermelho : Amarelo);
            Palavra(fonte, "NATAL", 13, 24, q % 8 < 4 ? Verde : Branco);
            Escrever(19, (W - nome.Length - 8) / 2, $"~ para {nome} ~", Ciano);
            Renderizar();
            Thread.Sleep(130);
        }
    }

    static void Palavra(Dictionary<char, string> fonte, string texto, int l, int c, int tom)
    {
        for (int k = 0; k < texto.Length; k++)
        {
            string[] linhas = fonte[texto[k]].Split('|');
            for (int i = 0; i < 5; i++)
                Escrever(l + i, c + k * 6, linhas[i].Replace('.', ' '), tom);
        }
    }

    static void Cena(int q)
    {
        Limpar();

        // Céu: estrelas e lua
        for (int i = 0; i < 24; i++)
            Escrever((i * 7) % 11, (i * 31 + 5) % W, (i + q / 3) % 6 == 0 ? "+" : ".", Cinza);
        Sprite(3, 68, Amarelo, "  _..", " /  /", "|  (", @" \  \_", "  `--'");

        // Aurora boreal
        for (int c = 0; c < W; c++)
        {
            if (c > 31 && c < 47) continue;
            int l = 2 + (int)Math.Round(Math.Sin(c / 11.0 + q / 8.0));
            int tom = new[] { Verde, 36, 35 }[((c + q) / 16) % 3];
            Escrever(l, c, "░", tom);
            if ((c + q / 2) % 3 == 0) Escrever(l + 1, c, "'", tom);
        }

        // Estrela cadente
        int cadente = q % 45;
        if (cadente < 8) Sprite(4 + cadente / 2, 24 - cadente * 2, Branco, "  .-'", "*'");

        // Trenó do Papai Noel cruzando o céu
        int x = (q * 2) % (W + 50) - 35;
        int sobe = (q / 4) % 2;
        Escrever(sobe, x + 18, @"}\/{    }\/{", Marrom);
        Escrever(sobe + 1, x + 18, @"(""o)~~~~(""o)", Marrom);
        Escrever(sobe + 2, x + 18, @" /\      /\", Marrom);
        Sprite(sobe, x, Vermelho, "     _<o)", " ___(__)__", @" \_______/~~~~~~~");
        Escrever(sobe + 1, x + 31, "*", Vermelho); // nariz do Rodolfo

        // Árvore em 4 andares, com festões, bolas e velas
        int linha = 4;
        for (int andar = 0; andar < 4; andar++)
            for (int i = 0; i < 3; i++, linha++)
            {
                int meia = 1 + andar * 2 + i * 2;
                for (int j = -meia; j <= meia; j++)
                {
                    bool claro = (linha * 3 + j * 5 + 100) % 4 == 0;
                    char s = claro ? '*' : '^';
                    int tom = claro ? 92 : Verde;
                    int festao = (j + linha * 3 + 60) % 13;

                    if (j == -meia) { s = '/'; tom = 92; }
                    else if (j == meia) { s = '\\'; tom = 92; }
                    else if (festao < 2) // festão dourado e vermelho
                    {
                        s = '~';
                        tom = (j + q / 2 + 100) % 6 < 3 ? Amarelo : Vermelho;
                    }
                    else if ((linha * 7 + j * 3 + 100) % 8 == 0) // bolas
                    {
                        s = "o@O"[(linha + j + 60) % 3];
                        tom = 91 + (linha + j + 60 + q / 3) % 6;
                    }
                    Escrever(linha, 39 + j, s.ToString(), tom);
                }

                if (i == 2) // velas acesas nas pontas de cada andar
                {
                    string chama = (q + andar) % 4 < 2 ? "'" : "*";
                    Escrever(linha - 1, 39 - meia, chama, Amarelo);
                    Escrever(linha - 1, 39 + meia, chama, Amarelo);
                    Escrever(linha, 39 - meia, "i", Branco);
                    Escrever(linha, 39 + meia, "i", Branco);
                }
            }

        // Estrela grande pulsando
        bool brilho = q % 6 < 3;
        Sprite(1, 37, brilho ? Amarelo : Branco,
            brilho ? @"\ | /" : "  |  ",
            "--@--",
            brilho ? @"/ | \" : "  |  ");

        Sprite(16, 37, Marrom, "|###|", "|###|");

        // Casa com janelas acesas e fumaça
        for (int i = 0; i < 4; i++)
            Escrever(11 - i, 15 + (i + q / 3) % 3, i < 2 ? "o" : ".", Cinza);
        Sprite(12, 3, Vermelho, "     ______|_|_", @"    /          \", @"   /____________\");
        Sprite(15, 3, Marrom, "   |  __    __  |", "   | |  |  |  | |", "   |____|__|____|");
        Escrever(16, 9, "[]", q % 8 < 4 ? Amarelo : Marrom);
        Escrever(16, 15, "[]", Amarelo);

        // Boneco de neve acenando
        Sprite(11, 64, Vermelho, "  _===_");
        Sprite(12, 64, Branco, "  (o.o)", q % 6 < 3 ? @"\ ( : ) /" : "/ ( : ) /",
                               "  ( : )", " (  :  )", "(_______)");

        // Três presentes com surpresa
        int[] pos = { 25, 31, 43 };
        int[] tons = { Azul, Magenta, Ciano };
        for (int i = 0; i < 3; i++)
            Sprite(16, pos[i], tons[i], @" _\/_", $"[_{i + 1}_]");
        Escrever(18, 0, new string('~', W), Branco);

        // Papai Noel
        Sprite(12, 53, Vermelho, "    __*", "  _/__\\");
        Sprite(14, 53, Branco, "  (o.o)", "  (~~~)");
        Sprite(16, 53, Vermelho, q % 8 < 4 ? " /|_#_|\\" : " \\|_#_|/", "   / \\");
        if (q % 24 < 12) Escrever(11, 53, "Ho ho ho!", Amarelo);

        // Pinheiro ao fundo
        Sprite(12, 21, Verde, "  *", "  ^", @" /^\", @"/^^^\");
        Sprite(16, 21, Marrom, "  |");

        // Moldura de pisca-pisca
        for (int i = 0; i < W; i += 3)
            Escrever(21, i, "o", 91 + (i / 3 + q / 2) % 6);
        for (int i = 3; i < 18; i += 2)
        {
            Escrever(i, 0, "o", 91 + (i + q / 2) % 6);
            Escrever(i, W - 1, "o", 91 + (i + q / 2 + 3) % 6);
        }

        // Presente caindo do trenó na chaminé
        int queda = q % 64 - 20;
        if (queda >= 0 && queda < 8) Escrever(3 + queda, 9, "[#]", Magenta);
        if (queda >= 8 && queda < 14) Escrever(9, 6, "* puf! *", Amarelo);

        // Passarinho no telhado e gato dormindo
        Escrever(11, 6, q % 10 < 5 ? ">o)" : ">o>", Vermelho);
        Escrever(17, 20, "=^.^=", Marrom);
        Escrever(16, 23, new[] { "z", " z", "  Z" }[q / 4 % 3], Cinza);

        // Pinguins desfilando
        for (int p = 0; p < 3; p++)
            Escrever(19, (q / 2 + p * 7) % (W + 10) - 5,
                     (q + p) % 4 < 2 ? "<(\")" : "(\")>", Ciano);

        // Coelho pulando e rena passeando
        int coelho = W - (q % (W + 20));
        Escrever(q % 4 < 2 ? 18 : 19, coelho, "(\\_/)", Branco);
        Escrever(19, (q / 3 + 45) % (W + 10) - 5, q % 6 < 3 ? "}:o)~/\\" : "}:o)~||", Marrom);

        // Fogos (tecla F)
        if (fogos > 0)
        {
            int raio = (24 - fogos) % 8 + 1;
            foreach (int cx in new[] { 14, 62 })
                for (int a = 0; a < 12; a++)
                    Escrever(6 + (int)Math.Round(Math.Sin(a * Math.PI / 6) * raio * 0.5),
                             cx + (int)Math.Round(Math.Cos(a * Math.PI / 6) * raio),
                             "*", 91 + (fogos / 8 + cx) % 6);
            fogos--;
        }

        // Neve caindo
        for (int i = 0; i < neveX.Length; i++)
        {
            neveY[i] += (0.25 + (i % 3) * 0.15) * (nevasca ? 2.5 : 1);
            neveX[i] = (neveX[i] + rnd.Next(-1, 2) * 0.4 + (nevasca ? 1.2 : 0) + W) % W;
            if (neveY[i] >= 18) { neveY[i] = 0; neveX[i] = rnd.Next(W); }
            int ly = (int)neveY[i], cx = (int)neveX[i];
            if (nevasca && tela[ly, (cx + 9) % W] == ' ') Escrever(ly, (cx + 9) % W, "'", Branco);
            if (tela[ly, cx] == ' ') Escrever(ly, cx, i % 3 == 0 ? "*" : ".", Branco);
        }

        // Letreiro
        string msg = "*** FELIZ NATAL! ***   Que sua casa se encha de paz, saúde e boa comida"
                   + "   ***   E que 2027 venha sem bugs!   ";
        var faixa = new StringBuilder();
        for (int i = 0; i < W; i++) faixa.Append(msg[(i + q) % msg.Length]);
        Escrever(20, 0, faixa.ToString(), q % 10 < 5 ? Vermelho : Verde);
        
    }

    static int larguraAnt, alturaAnt;

    static void Cartao()
    {
        Janela((70 - cartao) * 6,
            $"Querido(a) {nome},", "",
            "Que este Natal traga luz para a sua casa,",
            "abraços demorados e a mesa cheia.",
            "E que o ano novo compile seus sonhos",
            "sem nenhum erro. Feliz Natal!");
        cartao--;
    }

    static void Surpresa()
    {
        int t = (60 - tempoSurpresa) * 6;
        if (surpresa == 1)
            Janela(t, "Um panetone quentinho!", "          _.---._",
                      "        .' o  . o'.", "        |~~~~~~~~~|",
                      "        |_|_|_|_|_|", "Divida com quem você ama.");
        else if (surpresa == 2)
            Janela(t, "Um filhote de presente!", "           / \\__",
                      "          (    @\\___", "          /         O",
                      "         /   (_____/", "Au au! Ele já gostou de você.");
        else
            Janela(t, $"{nome}, um vale-abraço!", "",
                      "       .-\"\"-.   .-\"\"-.", "       '.    '.'    .'",
                      "         '.       .'", "           '.___.'   válido o ano todo");
        tempoSurpresa--;
    }

    static void Janela(int digitadas, params string[] texto)
    {
        for (int l = 5; l <= 14; l++)
            for (int c = 15; c <= 63; c++)
            {
                bool borda = l == 5 || l == 14 || c == 15 || c == 63;
                tela[l, c] = borda ? '*' : ' ';
                cor[l, c] = (l + c) % 2 == 0 ? Vermelho : Verde;
            }

        for (int i = 0; i < texto.Length && digitadas > 0; i++)
        {
            int n = Math.Min(digitadas, texto[i].Length);
            Escrever(7 + i, 19, texto[i].Substring(0, n), i == 0 ? Amarelo : Branco);
            digitadas -= n;
        }
    }

    static void Presepio(int q)
    {
        Limpar();
        for (int i = 0; i < 40; i++)
            Escrever((i * 5) % 12, (i * 29 + 3) % W, (i + q / 3) % 7 == 0 ? "+" : ".", Cinza);

        // Estrela de Belém
        Sprite(0, 34, q % 8 < 4 ? Amarelo : Branco,
            @"    \ | /", @"  '. \|/ .'", "----- @ -----", @"  .' /|\ '.", "     |||");

        // Estábulo
        for (int i = 0; i < 4; i++)
        {
            Escrever(6 + i, 36 - i * 5, "__/", Marrom);
            Escrever(6 + i, 41 + i * 5, "\\__", Marrom);
        }
        for (int l = 10; l < 18; l++)
        {
            Escrever(l, 22, "||", Marrom);
            Escrever(l, 56, "||", Marrom);
        }

        // Maria, José e o Menino Jesus
        Sprite(12, 27, Azul, "  .-.", " (^-^)", " /)_(\\", "/     \\", "/_____\\", "");
        Sprite(11, 47, Marrom, "  _   |", " (o_o)|", " /| |\\|", "/ | | |", "  | | |", " _/ \\_|");
        Sprite(13, 36, Amarelo, q % 8 < 4 ? " \\ ' /" : "  . .");
        Sprite(14, 36, Branco, "  (^)");
        Sprite(15, 35, Amarelo, "\\#####/", " \\###/", " _/ \\_");

        // Três reis magos com seus presentes
        int[] tons = { Vermelho, Magenta, Verde };
        for (int r = 0; r < 3; r++)
            Sprite(12, 1 + r * 7, tons[r], " www", "(o.o)", "/|=|\\", " |*|", "/___\\", " d b");

        // Boi, jumento e ovelhas
        Sprite(10, 61, Marrom, "  (__)", "  (oo)____", "   \\/     )\\", "     ||--||");
        Sprite(14, 61, Cinza, "  /)/)", "  (..)____", "   \"\\     )~", "     ||  ||");
        Escrever(19, 24, "@@@o", Branco);
        Escrever(19, 50, "o@@@", Branco);

        Escrever(18, 0, new string('~', W), Marrom);
        Escrever(20, 16, "Glória a Deus nas alturas e paz na terra!", q % 10 < 5 ? Amarelo : Branco);
    }

    static void Renderizar()
    {
        var sb = new StringBuilder();
        int largura = Console.WindowWidth, altura = Console.WindowHeight;
        if (largura != larguraAnt || altura != alturaAnt) // janela mudou: limpa
        {
            sb.Append("\u001b[0m\u001b[2J");
            larguraAnt = largura;
            alturaAnt = altura;
        }
        int esq = Math.Max(0, (largura - W) / 2) + 1;
        int topo = Math.Max(0, (altura - H) / 2) + 1;
        int atual = -1;
        for (int l = 0; l < H; l++)
        {
            sb.Append($"\u001b[{topo + l};{esq}H");
            for (int c = 0; c < W; c++)
            {
                if (cor[l, c] != atual)
                {
                    atual = cor[l, c];
                    sb.Append("\u001b[").Append(atual).Append('m');
                }
                sb.Append(tela[l, c]);
            }
        }
        Console.Write(sb.ToString());
    }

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
