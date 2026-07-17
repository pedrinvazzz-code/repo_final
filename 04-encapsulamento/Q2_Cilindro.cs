//ATIVIDADE 4

using System;

//QUESTÃO 2:

class Cilindro
{
    private double raio;
    private double altura;

    //Construtor

    public Cilindro(double r, double a)
    {
        if (r >0)
            raio = r;
        else Console.WriteLine($"O Valor é inválido!");

        if (a > 0)
            altura = a;
        else Console.WriteLine($"O Valor é inválido!");
    }

    public Cilindro()
    {
        raio = 1;
        altura =1;
    }
    private double AreaBase()
    {
       double pi = 3.14;
       double rquadrado = raio * raio;
       double areabase = pi*rquadrado;

        return areabase;
    }
    public double VolumeCilindro()
    {
        double areab = AreaBase();
        double volume = areab * altura;
        return volume;
    }
    public double AreaLateralCilindro()
    {
        double arealateral = 2*3.14*raio*altura;
        return arealateral;
    }

    public double Raio
    {
        get {return raio;}
    }

    public double Altura
    {
        get {return altura;}

        set
        {
            if (value > 0)
                {altura = value;}  
            else Console.WriteLine($"O valor é inválido! Digite novamente.");

        }
    }

    public void MostrarObjeto()
    {
        Console.WriteLine($"O raio do objeto é {raio}, a altura é {altura}, a área lateral é {AreaLateralCilindro()},  e o volume é {VolumeCilindro()}; ")
    }

    public bool  EhIgualA(Cilindro cilindro1)
    {
        if (this.raio == cilindro1.raio && this.altura == cilindro1.altura)
        {
            return true;
        }
        else 
            return false;
    }
    
}                                           

//A class program/main foi criada para o código rodar no vscode.

class Program
{
    static void Main()
    {
        Cilindro[] arrayCilindros = new Cilindro[5];
    

        for (int i=0; i < 5; i++)
        {
            Console.WriteLine("Digite o raio: ");
            double r = double.Parse(Console.ReadLine() ?? "");
                
            Console.WriteLine("Digite a altura: ");
            double a = double.Parse(Console.ReadLine() ?? "");
            arrayCilindros[i] = new Cilindro(r, a);
        }

        double somaVolumes = 0;
        for (int i = 0; i < 5; i++)
        {
            somaVolumes += arrayCilindros[i].VolumeCilindro();
        }

        Console.WriteLine($"Soma total: {somaVolumes}");

        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Cilindro {i + 1}: ");
            arrayCilindros[i].MostrarObjeto();
        }

        double somaAreasLaterais = 0;
        for (int i = 0; i < 5; i++)
        {
            somaAreasLaterais += arrayCilindros[i].AreaLateralCilindro();
        }
        
Console.WriteLine($"Soma das áreas laterais: {somaAreasLaterais}");
        if (arrayCilindros[0].EhIgualA(arrayCilindros[1]))
            Console.WriteLine("Cilindro 1 e 2 são iguais!");
        else
            Console.WriteLine("Cilindro 1 e 2 são diferentes!");

    }
}

