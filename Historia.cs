using System;

partial class Program
{
    static int pagina = -1;          // página da história (-1 = fechada)
    static int verso, tempoVerso;

    // Narrativa resumida de Lucas 1-2 e Mateus 1-2
    static readonly string[][] historia =
    {
        new[] { "1. O anúncio", "", "O anjo Gabriel visita Maria, em Nazaré,",
                "e diz que ela terá um filho: Jesus.", "", "(Lucas 1)" },
        new[] { "2. O sonho de José", "", "Um anjo aparece a José em sonho e pede",
                "que ele não tenha medo de receber Maria.", "", "(Mateus 1)" },
        new[] { "3. A viagem", "", "Por causa de um censo, José e Maria",
                "viajam de Nazaré até Belém.", "", "(Lucas 2)" },
        new[] { "4. O nascimento", "", "Sem lugar na hospedaria, o menino nasce",
                "e é deitado em uma manjedoura.", "", "(Lucas 2)" },
        new[] { "5. Os pastores", "", "Anjos anunciam a boa notícia no campo,",
                "e os pastores correm para ver o menino.", "", "(Lucas 2)" },
        new[] { "6. Os magos", "", "Guiados por uma estrela, magos do oriente",
                "levam ouro, incenso e mirra.", "", "(Mateus 2)" }
    };

    // Tradução de João Ferreira de Almeida
    static readonly string[][] versiculos =
    {
        new[] { "Lucas 2:11", "", "Pois, na cidade de Davi, vos nasceu hoje",
                "o Salvador, que é Cristo, o Senhor." },
        new[] { "Lucas 2:14", "", "Glória a Deus nas alturas, paz na terra,",
                "boa vontade para com os homens!" },
        new[] { "Isaías 9:6", "", "Porque um menino nos nasceu,",
                "um filho se nos deu..." },
        new[] { "João 3:16", "", "Porque Deus amou o mundo de tal maneira",
                "que deu o seu Filho unigênito, para que",
                "todo aquele que nele crê não pereça,",
                "mas tenha a vida eterna." }
    };

    static void AvancarHistoria()
    {
        pagina = pagina + 1 < historia.Length ? pagina + 1 : -1;
        presepio = pagina >= 0;
        cartao = tempoSurpresa = tempoVerso = 0;
    }

    static void SortearVersiculo()
    {
        verso = (verso + 1) % versiculos.Length;
        tempoVerso = 60;
        pagina = -1;
        cartao = tempoSurpresa = 0;
    }

    static void Textos()
    {
        if (pagina >= 0) Janela(1000, historia[pagina]);
        else if (tempoVerso > 0)
        {
            Janela(1000, versiculos[verso]);
            tempoVerso--;
        }
    }
}
