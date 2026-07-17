//Atividade 10

//QUESTÃO 1:
using System;

class Funcionario
{
    public string Nome { get; set; }
    public double Salario { get; set; }

    public Funcionario(string nome, double salario)
    {
        Nome = nome;
        Salario = salario;
    }

    public virtual double CalcularBonificacao()
    {
        return Salario * 0.1;
    }
}

class Gerente : Funcionario
{
    public double LimiteCompra { get; set; }

    public Gerente(string nome, double salario, double limiteCompra) : base(nome, salario)
    {
        LimiteCompra = limiteCompra;
    }

    public override double CalcularBonificacao()
    {
        return Salario * 0.2;
    }
}

class Diretor : Funcionario
{
    public Diretor(string nome, double salario) : base(nome, salario)
    {
    }

    public override double CalcularBonificacao()
    {
        return base.CalcularBonificacao() + (Salario * 0.2);
    }
}

class Program
{
    static void Main()
    {
        Funcionario funcionario1 = new Funcionario("Fulano", 2000);
        Gerente gerente1 = new Gerente("Ciclano", 5000, 10000);
        Diretor diretor1 = new Diretor("Beltrano", 8000);

        Console.WriteLine($"Funcionario: {funcionario1.Nome}, Bonificacao: {funcionario1.CalcularBonificacao()}");
        Console.WriteLine($"Gerente: {gerente1.Nome}, Bonificacao: {gerente1.CalcularBonificacao()}, Limite Compra: {gerente1.LimiteCompra}");
        Console.WriteLine($"Diretor: {diretor1.Nome}, Bonificacao: {diretor1.CalcularBonificacao()}");
    }
}