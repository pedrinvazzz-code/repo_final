//Atividade 9

//QUESTÃO 2:
using System;

class Conta
{
    public string Titular { get; set; }
    public int Numero { get; set; }
    public string Agencia { get; set; }

    public Conta(string titular, int numero, string agencia)
    {
        Titular = titular;
        Numero = numero;
        Agencia = agencia;
    }

    public void Mostrar()
    {
        Console.WriteLine($"Titular: {Titular}");
        Console.WriteLine($"Numero: {Numero}");
        Console.WriteLine($"Agencia: {Agencia}");
    }
}

class ContaPoupanca : Conta
{
    public int Variacao { get; set; }

    public ContaPoupanca(string titular, int numero, string agencia, int variacao) : base(titular, numero, agencia)
    {
        Variacao = variacao;
    }
}

class ContaCorrente : Conta
{
    public double Limite { get; set; }

    public ContaCorrente(string titular, int numero, string agencia, double limite) : base(titular, numero, agencia)
    {
        Limite = limite;
    }
}

class Program
{
    static void Main()
    {
        var contaPoupanca1 = new ContaPoupanca("Fulano de Tal", 456, "0002-X", 1);
        var contaCorrente1 = new ContaCorrente("Empresa A", 789, "0003-X", 1000.00);

        Console.WriteLine("=== Conta Poupanca 1 ===");
        Console.WriteLine($"Titular: {contaPoupanca1.Titular}");
        Console.WriteLine($"Numero: {contaPoupanca1.Numero}");
        Console.WriteLine($"Agencia: {contaPoupanca1.Agencia}");
        Console.WriteLine($"Variacao: {contaPoupanca1.Variacao}");

        Console.WriteLine("\n=== Conta Corrente 1 ===");
        Console.WriteLine($"Titular: {contaCorrente1.Titular}");
        Console.WriteLine($"Numero: {contaCorrente1.Numero}");
        Console.WriteLine($"Agencia: {contaCorrente1.Agencia}");
        Console.WriteLine($"Limite: {contaCorrente1.Limite}");

        Console.WriteLine("Digite os dados da nova conta poupança:");
        Console.WriteLine("Titular: ");
        string titularPoupanca = Console.ReadLine() ?? "";
        Console.WriteLine("Numero: ");
        int numeroPoupanca = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine("Agencia: ");
        string agenciaPoupanca = Console.ReadLine() ?? "";
        Console.WriteLine("Variacao: ");
        int variacaoPoupanca = int.Parse(Console.ReadLine() ?? "0");

        var contaPoupanca2 = new ContaPoupanca(titularPoupanca, numeroPoupanca, agenciaPoupanca, variacaoPoupanca);

        Console.WriteLine("\nDigite os dados da nova conta corrente:");
        Console.WriteLine("Titular: ");
        string titularCorrente = Console.ReadLine() ?? "";
        Console.WriteLine("Numero: ");
        int numeroCorrente = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine("Agencia: ");
        string agenciaCorrente = Console.ReadLine() ?? "";
        Console.WriteLine("Limite: ");
        double limiteCorrente = double.Parse(Console.ReadLine() ?? "0");

        var contaCorrente2 = new ContaCorrente(titularCorrente, numeroCorrente, agenciaCorrente, limiteCorrente);

        Console.WriteLine("\n=== Conta Poupanca 2 (usuario) ===");
        contaPoupanca2.Mostrar();

        Console.WriteLine("\n=== Conta Corrente 2 (usuario) ===");
        contaCorrente2.Mostrar();
    }
}