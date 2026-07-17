//Questão 1:

using System;
class Veiculo
{
    string marca;
    string modelo;
    int ano;
    float velocidade;

    public Veiculo(string m, string mdl, int a)
    {
        marca = m;
        modelo = mdl;
        ano = a;
        velocidade = 0;
    }

    public void Acelerar() {velocidade+=5;}
    public void Frear() {velocidade =0;}
    public void ApresentarDados()
    {
        Console.WriteLine($"A marca do carro é: {marca}.");
        Console.WriteLine($"O modelo do carro é: {modelo}.");
        Console.WriteLine($"O ano do carro é: {ano}.");
        Console.WriteLine($"A velocidade atual do carro é: {velocidade}.");

    }
}

//Obs: Foi necessário utilizar a classe Program/Main para evitar erros no VS Code.

class Program
{
    static void Main()
    {
    Veiculo carro1 = new Veiculo("Toyota", "Corolla", 2020);
    Veiculo carro2 = new Veiculo("Fiat", "Argo", 2015);

    carro1.Acelerar();
    carro1.Acelerar();
    carro1.Acelerar();
    carro1.Frear();
    carro1.ApresentarDados();

    carro2.Acelerar();
    carro2.Acelerar();
    carro2.Acelerar();
    carro2.Acelerar();
    carro2.Acelerar();

    carro2.ApresentarDados();
    }
}

//Questão 2:

using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

class VetorGeometrico
{
    double coorA;
    double coorB;
    double coorC;

    public VetorGeometrico(double a, double b, double c)
    {
        coorA = a;
        coorB = b;
        coorC = c;
    }
    public VetorGeometrico()
    {
        coorA = 1;
        coorB = 1;
        coorC = 1;
    }

    public double ModuloVetor()
    {
        double qdrA = Math.Pow(coorA, 2);
        double qdrB = Math.Pow(coorB, 2);
        double qdrC = Math.Pow(coorC, 2);

        double soma = qdrA + qdrB + qdrC;

        double resultado = Math.Sqrt(soma);

        return resultado;
    }
    public void Normalizar()
    {
        double modulo = ModuloVetor();
        coorA = coorA/modulo;
        coorB = coorB/modulo;
        coorC = coorC/modulo;
    }
    public void ExibirVetor()
    {
        Console.WriteLine($"Vetor: ({coorA}, {coorB}, {coorC})");
    }
}
 

//Obs: Foi necessário utilizar a classe Program/Main para evitar erros no VS Code.

class Program
{
    static void Main()
    {
        VetorGeometrico v1 = new VetorGeometrico(3, 4, 0);

        double modulo1 = v1.ModuloVetor();
        Console.WriteLine($"Módulo: {modulo1}");

        v1.Normalizar();  // Normaliza
        v1.ExibirVetor();  // Mostra de novo

        VetorGeometrico v2 = new VetorGeometrico();
        v2.ExibirVetor();

        double modulo2 = v2.ModuloVetor();
        Console.WriteLine($"Módulo: {modulo2}");

    }
}

//Questão 3

using System;

class ContaBancaria
{
    string numeroConta;
    string numeroAgencia;
    string nomeTitular;
    double saldoConta;

    public ContaBancaria(string nm, string na, string nt)
    {
        numeroConta = nm;
        numeroAgencia = na;
        nomeTitular = nt;
        saldoConta = 0;
    }

    public void Depositar(double valor) 
    {
        saldoConta += valor; 
    }

    public void Retirar(double saque)
    {
        if (saldoConta >= saque)
        {
            saldoConta -= saque;
        }
        else
        {
            Console.WriteLine("Saldo insuficiente!");
        }
    }
    
    public void Mostrar()
    {
        Console.WriteLine($"Conta: {numeroConta}");
        Console.WriteLine($"Agência: {numeroAgencia}");
        Console.WriteLine($"Titular: {nomeTitular}");
        Console.WriteLine($"Saldo: {saldoConta}");
    }
}

//Obs: Foi necessário utilizar a classe Program/Main para evitar erros no VS Code.

class Program
{
    static void Main()
    {
        ContaBancaria conta = null;
        int opcao = 0;

        do
        {
            Console.WriteLine("O que deseja fazer?");
            Console.WriteLine("1 - Criar nova conta");
            Console.WriteLine("2 - Depositar");
            Console.WriteLine("3 - Sacar");
            Console.WriteLine("4 - Mostrar dados da conta");
            Console.WriteLine("5 - Sair");
            Console.Write("Digite a opção: ");

            string str_opcao = Console.ReadLine() ?? "";
            opcao = int.Parse(str_opcao);

            switch (opcao) 
            {
                case 1:
                    Console.Write("Conta: ");
                    string nc = Console.ReadLine();
                    Console.Write("Agência: "); 
                    string na = Console.ReadLine();
                    Console.Write("Titular: ");
                    string nt = Console.ReadLine();
                    conta = new ContaBancaria(nc, na, nt);
                    break;

                case 2:
                    if (conta != null)
                    {
                        Console.Write("Valor: ");
                        conta.Depositar(double.Parse(Console.ReadLine()));
                    }
                    break;

                case 3:
                    if (conta != null)
                    {
                        Console.Write("Valor: ");
                        conta.Retirar(double.Parse(Console.ReadLine()));
                    }
                    break;

                case 4:
                    if (conta != null) 
                    {
                        conta.Mostrar();
                    }
                    break;
            }
            
        } while (opcao != 5);
    }
}

