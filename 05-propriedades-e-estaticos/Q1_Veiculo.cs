
//ATIVIDADE 5

//QUESTÃO 1:
using System;

class Veiculo
{
    private string modelo;
    private int ano;
    private double velocidade;

    public Veiculo(string m, int a)
    {
        modelo = m;
        ano = a;
        velocidade = 0;
    }

    public string GetModelo()
    {
        return modelo;
    }

    public int GetAno()
    {
        return ano;
    }

    // Velocidade continua como propriedade
    public double Velocidade
    {
        get { return velocidade; }
        set
        {
            if (value >= 0)
                velocidade = value;
        }
    }
}

//Foi criada a classe 'Program' para o código funcionar no vscode.
class Program
{
    static void Main()
    {
        Veiculo veiculo1 = new Veiculo("ABC", 2012);

        //Testando o 'get'
        Console.WriteLine($"O modelo do primeiro carro é {veiculo1.GetModelo()}");
        Console.WriteLine($"O ano do primeiro carro é {veiculo1.GetAno()}");
        Console.WriteLine($"A velocidade inicial do veiculo1 é de {veiculo1.Velocidade}");

        //Testando o "set" com valores negativos.

        veiculo1.Velocidade = -100;
        Console.WriteLine($"A velocidade do veículo 1 é de{veiculo1.Velocidade}");

        //Testando o 'set' com valores positivos.
        veiculo1.Velocidade = 150;
        Console.WriteLine($"A velocidade do veículo 1 é de {veiculo1.Velocidade}");

        //Veículo 1 funcionando, vamos pedir o veículo 2 ao usuário.

        Console.WriteLine($"Digite o modelo do veículo 2: ");
        string modeloUser = Console.ReadLine()?? "";

        Console.WriteLine($"Digite o ano do veículo 2: ");
        string stringanoUser = Console.ReadLine()?? "";
        int anoUser = int.Parse(stringanoUser);
        Veiculo veiculo2 = new Veiculo(modeloUser, anoUser);

        //Testar da mesma forma do veículo 1 para o veículo 2.

        Console.WriteLine($"O modelo do primeiro carro é {veiculo2.GetModelo()}");
        Console.WriteLine($"O ano do primeiro carro é {veiculo2.GetAno()}");
        Console.WriteLine($"A velocidade inicial do veiculo1 é de {veiculo2.Velocidade}");

        veiculo2.Velocidade = 200;

        Console.WriteLine($"A velocidade do veículo 2 é de: {veiculo2.Velocidade}");
    }
}

