using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

partial class Program
{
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
}
