using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

partial class Program
{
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
}
