using System;

abstract class Cliente
{

    private static int contador;
    private int codigo;
    private string nome;
    private string endereco;

    public int Codigo
    {
        get{return codigo;}
    }

    public string Nome
    {
        get{return nome;}
        set{nome=value;}
    }

    public string Endereco
    {
        get{return endereco;}
        set{endereco = value;}
    }

    public Cliente(string nome, string endereco)
    {
        contador++;
        codigo = contador;
        this.nome = nome;
        this.endereco = endereco;
    }

}
class Pessoa : Cliente
{
    private string cpf;
    private int idade;

    public string Cpf
    {
        get{return cpf;}
        set{cpf = value;}
    }

    public int Idade
    {
        get{return idade;}
        set{idade = value;}
    }

    public Pessoa(string nome, string endereco, string cpf, int idade) : base(nome, endereco)
    {
        this.cpf = cpf;
        this.idade = idade;
    }
}

class Empresa : Cliente
{
    private string cnpj;

    public string Cnpj
    {
        get{return cnpj;}
        set{cnpj = value;}
    }

    public Empresa(string nome, string endereco, string cnpj) : base(nome, endereco)
    {
        this.cnpj = cnpj;
    }
}

abstract class Veiculo
{
    private int renavam;

    private string modelo;

    private double quilometragem;

    private double locacao;

    private bool disponivel;

    public int Renavam
    {
        get{return renavam;}
        set{renavam = value;}
    }

    public string Modelo
    {
        get{return modelo;}
        set{modelo = value;}
    }

    public double Quilometragem
    {
        get{return quilometragem;}
        set{quilometragem = value;}
    }

    public double Locacao
    {
        get{return locacao;}
        set{locacao = value;}
    }

    public bool Disponivel
    {
        get{return disponivel;}

        set{disponivel = value;}
    }

    public Veiculo(int renavam, string modelo, double quilometragem, double locacao)
    {
        this.renavam = renavam;
        this.modelo = modelo;
        this.quilometragem = quilometragem;
        this.locacao = locacao;
        this.disponivel = false;
    }
}

class Automoveis : Veiculo
{
    private double portamalas;

    public double Portamalas
    {
        get{return portamalas;}
        set{portamalas = value;}
    }
    public Automoveis(int renavam, string modelo, double quilometragem, double locacao, double portamalas) : base(renavam, modelo, quilometragem, locacao)
    {
        this.portamalas = portamalas;
    }
}

class Onibus : Veiculo
{
    private int numeroEixos;

    public int NumeroEixos
    {
        get{return numeroEixos;}
        set{numeroEixos = value;}
    }

    public Onibus(int renavam, string modelo, double quilometragem, double locacao, double numeroEixos) : base(renavam, modelo, quilometragem, locacao)
    {
        this.numeroEixos = numeroEixos;
    }   
}

class Motocicleta : Veiculo
{
    private double potenciaMotor;

    public double PotenciaMotor
    {
        get{return potenciaMotor;}
        set{potenciaMotor = value;}
    }

    public Motocicleta(int renavam, string modelo, double quilometragem, double locacao, double potenciaMotor) : base(renavam, modelo, quilometragem, locacao)
    {
        this.potenciaMotor = potenciaMotor;
    }
}

