

//Questão 2

using System;

interface ILocalizavel
{
    public string CoordenadaGPS();
}

abstract class Pessoa
{
    private string nome;

    public string Nome
    {
        get{return nome;}
        set{nome = value;}
    }

    public Pessoa(string nome)
    {
        this.nome = nome;
    }
    public abstract double CalcularRendimentoAnual();
}

class PessoaFisica : Pessoa, ILocalizavel
{
    private string cpf;
    public string Cpf
    {
        get{return cpf;}
        set{cpf = value;}
    }

    public PessoaFisica(string nome, string cpf) : base(nome)
    {
        this.cpf = cpf;
    }

    public override double CalcularRendimentoAnual()
    {
        double salarioMinimo = 1500.00;
        double salarioMensal = 5*salarioMinimo;
        double salarioAnual = 12*salarioMensal;
        return salarioAnual;
    }

    public string CoordenadaGPS()
    {
        return  "lat -18.9, long -48.2";
    }
}

class Automovel : ILocalizavel
{
    private string placa;
    private string modelo;
    private int ano;

    public string Placa
    {
        get{return placa;}
        set{placa = value;}
    }

    public string Modelo
    {
        get{return modelo;}
        set{modelo = value;}
    }

    public int Ano
    {
        get{return ano;}
        set{ano = value;}
    }

    public Automovel(string placa, string modelo, int ano)
    {
        this.placa = placa;
        this.modelo = modelo;
        this.ano = ano;
    }

    public string CoordenadaGPS()
    {
        return "lat -15.7, long -47.8";
    }

}

class Program
{
    static void Main()
    {
        PessoaFisica pessoa1 = new PessoaFisica("Joao Silva", "12345678900");
        Automovel carro1 = new Automovel("ABC1234", "Civic", 2020);

        ILocalizavel[] localizaveis = new ILocalizavel[2];
        localizaveis[0] = pessoa1;
        localizaveis[1] = carro1;

        for (int i = 0; i < localizaveis.Length; i++)
        {
            Console.WriteLine($"Coordenada: {localizaveis[i].CoordenadaGPS()}");
        }

        Console.WriteLine($"Rendimento anual de {pessoa1.Nome}: {pessoa1.CalcularRendimentoAnual()}");
    }
}

