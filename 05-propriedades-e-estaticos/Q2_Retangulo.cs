//ATIVIDADE 5 QUESTÃO 2

using System;

class Retangulo
{
    private double altura;
    private double base_;
    private static int count;

    public Retangulo(double altura, double base_)
    {
        this.altura = altura;
        this.base_ = base_;
        count++;
    }

    public double Altura
    {
        get {return altura;}

        set
        {
            if (value>0)
            {altura = value;}
        }
    }
     public double Base
    {
        get {return base_;}

        
        set
        {
            if (value>0)
            {base_ = value;}
        }
    }

    public double Area => altura * base_;

    public static int Count
    {
        get { return count;}
    }

    public static bool ConfereRetangulo(Retangulo r1, Retangulo r2)
    {
        if (r1.Altura == r2.Altura && r1.Base == r2.Base)
        {   
            return true;
        }
        else
        {
            return false;
        }
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Digite a base: ");
        double base1 = double.Parse(Console.ReadLine() ?? "1");
        Console.Write("Digite a altura: ");
        double altura1 = double.Parse(Console.ReadLine() ?? "1");
        Retangulo r1 = new Retangulo(altura1, base1);

        Console.Write("Digite a base: ");
        double base2 = double.Parse(Console.ReadLine() ?? "1");
        Console.Write("Digite a altura: ");
        double altura2 = double.Parse(Console.ReadLine() ?? "1");
        Retangulo r2 = new Retangulo(altura2, base2);

        Console.WriteLine($"Retângulo 1: Base={r1.Base}, Altura={r1.Altura}, Área={r1.Area}");
        Console.WriteLine($"Retângulo 2: Base={r2.Base}, Altura={r2.Altura}, Área={r2.Area}");

        Console.WriteLine($"\nNúmero de retângulos criados: {Retangulo.Count}");

        if (Retangulo.ConfereRetangulo(r1, r2))
            Console.WriteLine("Os retângulos são iguais");
        else
            Console.WriteLine("Os retângulos são diferentes");
    }
}

