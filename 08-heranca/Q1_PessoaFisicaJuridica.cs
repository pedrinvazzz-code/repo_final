//Atividade 9

//QUESTÃO 1:
using System;

class Pessoa
{
    public string Nome { get; set; }

    public Pessoa(string nome)
    {
        Nome = nome;
    }
}

class PessoaFisica : Pessoa
{
    public string Cpf { get; set; }

    public PessoaFisica(string nome, string cpf) : base(nome)
    {
        Cpf = cpf;
    }
}

class PessoaJuridica : Pessoa
{
    public string Cnpj { get; set; }

    public PessoaJuridica(string nome, string cnpj) : base(nome)
    {
        Cnpj = cnpj;
    }
}

class Program
{
    static void Main()
    {
        var pessoa1 = new Pessoa("Pedro");
        var pessoaFisica1 = new PessoaFisica("Pedro da Silva", "11111111");
        var pessoaJuridica1 = new PessoaJuridica("Empresa X", "11111111");

        Console.WriteLine($"Pessoa: {pessoa1.Nome}");
        Console.WriteLine($"Pessoa Fisica: {pessoaFisica1.Nome}, CPF: {pessoaFisica1.Cpf}");
        Console.WriteLine($"Pessoa Juridica: {pessoaJuridica1.Nome}, CNPJ: {pessoaJuridica1.Cnpj}");
    }
}