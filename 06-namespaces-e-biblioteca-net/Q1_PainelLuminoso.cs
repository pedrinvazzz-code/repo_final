//Atividade 7

using System;
using System.Threading;

class PontoLuminoso
{
    private int coorx;
    private int coory;

    public int CoordenadaX
    {
        get { return coorx;}
        set { coorx =value;}
    }

    public int CoordenadaY
    {
        get { return coory;}
        set { coory = value;}
    }

    public void Brilhar()
    {
    Console.SetCursorPosition(coorx, coory);
    Console.Write("+");
    }
}

class PainelLuminoso
{
    private PontoLuminoso[] pontos;
    private int altura;
    private int largura;
    private Random rng;
    private ConsoleColor cor;

    public PainelLuminoso(int numPontos,  int largura, int altura, ConsoleColor cor)
    {
        this.altura = altura;
        this.largura = largura;
        this.cor = cor;
        pontos = new PontoLuminoso[numPontos];
        rng = new Random();

        for (int i =0; i < numPontos; i++)
        {
        pontos[i] = new PontoLuminoso();    
        }
    }

    public void Distribuir()
    {
        for (int i = 0; i < pontos.Length; i++)
        {
            pontos[i].CoordenadaX = rng.Next(largura);
            pontos[i].CoordenadaY = rng.Next(altura);
        }
    }
    public void Exibir()
    {
     Console.ForegroundColor = cor;
        for (int i = 0; i < pontos.Length; i++)
        {
            pontos[i].Brilhar();
        }
    }
}

class Program
{
    static void Main()
    {
        int largura = Console.WindowWidth;
        int altura = Console.WindowHeight;
        PainelLuminoso painel1 = new PainelLuminoso(25, largura, altura, ConsoleColor.White);
        PainelLuminoso painel2 = new PainelLuminoso(25, largura, altura, ConsoleColor.Green);
        PainelLuminoso painel3 = new PainelLuminoso(25, largura, altura, ConsoleColor.Blue);
        PainelLuminoso painel4 = new PainelLuminoso(25, largura, altura, ConsoleColor.Red);

        while (true)
        {
            painel1.Distribuir();
            painel2.Distribuir();
            painel3.Distribuir();
            painel4.Distribuir();

            Console.Clear();

            painel1.Exibir();
            painel2.Exibir();
            painel3.Exibir();
            painel4.Exibir();

            Thread.Sleep(500);
        }
    }
}