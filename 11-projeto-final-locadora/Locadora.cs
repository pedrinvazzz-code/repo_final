//Trabalho Final - Locadora de Veiculos
//Pedro Henrique F. Borges Vaz - 12321GIN017

using System;
using System.Collections.Generic;

interface ISeguravel
{
    double CalcularDiariaSeguro();
}

abstract class Cliente : ISeguravel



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

    public abstract double CalcularDiariaSeguro();

    public virtual void Mostrar()
    {
        Console.WriteLine($"Codigo: {codigo}");
        Console.WriteLine($"Nome: {nome}");
        Console.WriteLine($"Endereco: {endereco}");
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

    public override double CalcularDiariaSeguro()
    {
        double diariaFixo = 20.0;
        double valorPorAno = 0.50;
        return diariaFixo + (valorPorAno * idade);
    }

    public override void Mostrar()
    {
        base.Mostrar();
        Console.WriteLine($"CPF: {cpf}");
        Console.WriteLine($"Idade: {idade}");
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

    public override double CalcularDiariaSeguro()
    {
        return 30.0;
    }

    public override void Mostrar()
    {
        base.Mostrar();
        Console.WriteLine($"CNPJ: {cnpj}");
    }
}
abstract class Veiculo : ISeguravel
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

    public void IniciarLocacao()
    {
        disponivel = true;
    }

    public void FinalizarLocacao(double quilometragemRodada)
    {
        disponivel = false;
        quilometragem = quilometragem + quilometragemRodada;
    }

    public abstract double CalcularDiariaSeguro();

    public virtual void Mostrar()
    {
        Console.WriteLine($"Renavam: {renavam}");
        Console.WriteLine($"Modelo: {modelo}");
        Console.WriteLine($"Quilometragem: {quilometragem}");
        Console.WriteLine($"Valor diaria: {locacao}");
        Console.WriteLine($"Disponivel: {disponivel}");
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

    public override double CalcularDiariaSeguro()
    {
        double diariaFixo = 20.0;
        double taxa = 0.01;
        return diariaFixo + (taxa * Quilometragem);
    }

    public override void Mostrar()
    {
        base.Mostrar();
        Console.WriteLine($"Capacidade porta-malas: {portamalas}");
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
    public Onibus(int renavam, string modelo, double quilometragem, double locacao, int numeroEixos) : base(renavam, modelo, quilometragem, locacao)
    {
        this.numeroEixos = numeroEixos;
    }

    public override double CalcularDiariaSeguro()
    {
        double diariaFixo = 50.0;
        double valorPorEixo = 10.0;
        return diariaFixo + (valorPorEixo * numeroEixos);
    }

    public override void Mostrar()
    {
        base.Mostrar();
        Console.WriteLine($"Numero de eixos: {numeroEixos}");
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

    public override double CalcularDiariaSeguro()
    {
        double diariaFixo = 40.0;
        double valorPorCilindrada = 0.10;
        return diariaFixo + (valorPorCilindrada * potenciaMotor);
    }

    public override void Mostrar()
    {
        base.Mostrar();
        Console.WriteLine($"Potencia do motor: {potenciaMotor}");
    }
}


class Locacao
{
    private static int contador;
    private int codigo;
    private Cliente cliente;
    private Veiculo veiculo;
    private DateTime dataRetirada;
    private int numeroDiarias;

    public int Codigo
    {
        get { return codigo; }
    }

    public Cliente Cliente
    {
        get { return cliente; }
    }

    public Veiculo Veiculo
    {
        get { return veiculo; }
    }

    public Locacao(Cliente cliente, Veiculo veiculo, DateTime dataRetirada, int numeroDiarias)
    {
        contador++;
        codigo = contador;
        this.cliente = cliente;
        this.veiculo = veiculo;
        this.dataRetirada = dataRetirada;
        this.numeroDiarias = numeroDiarias;
    }

    public double CalcularValorTotal()
    {
        double valorVeiculo = veiculo.Locacao * numeroDiarias;
        double seguroCliente = cliente.CalcularDiariaSeguro() * numeroDiarias;
        double seguroVeiculo = veiculo.CalcularDiariaSeguro() * numeroDiarias;

        return valorVeiculo + seguroCliente + seguroVeiculo;
    }

    public void EncerrarLocacao(double quilometragemRodada)
    {
        veiculo.FinalizarLocacao(quilometragemRodada);
    }

    public void Mostrar()
    {
        Console.WriteLine($"Codigo da locacao: {codigo}");
        Console.WriteLine($"Cliente: {cliente.Nome}");
        Console.WriteLine($"Veiculo: {veiculo.Modelo}");
        Console.WriteLine($"Data retirada: {dataRetirada}");
        Console.WriteLine($"Numero de diarias: {numeroDiarias}");
        Console.WriteLine($"Valor total: {CalcularValorTotal()}");

        if (veiculo.Disponivel)
            Console.WriteLine("Status: Ativa");
        else
            Console.WriteLine("Status: Encerrada");
    }
}


class RepositorioClientes
{
    private List<Cliente> clientesCadastrados = new List<Cliente>();

    public void AdicionarCliente(Cliente cliente)
    {
        clientesCadastrados.Add(cliente);
    }

    public Cliente BuscarPorCodigo(int codigo)
    {
        for (int i = 0; i < clientesCadastrados.Count; i++)
        {
            if (clientesCadastrados[i].Codigo == codigo)
            {
                return clientesCadastrados[i];
            }
        }
        return null;
    }

    public void ListarTodos()
    {
        for (int i = 0; i < clientesCadastrados.Count; i++)
        {
            clientesCadastrados[i].Mostrar();
            Console.WriteLine();
        }
    }
}

class RepositorioVeiculos
{
    private List<Veiculo> veiculosCadastrados = new List<Veiculo>();

    public void AdicionarVeiculo(Veiculo veiculo)
    {
        veiculosCadastrados.Add(veiculo);
    }

    public Veiculo BuscarPorRenavam(int renavam)
    {
        for (int i = 0; i < veiculosCadastrados.Count; i++)
        {
            if (veiculosCadastrados[i].Renavam == renavam)
            {
                return veiculosCadastrados[i];
            }
        }
        return null;
    }

    public void ListarTodos()
    {
        for (int i = 0; i < veiculosCadastrados.Count; i++)
        {
            veiculosCadastrados[i].Mostrar();
            Console.WriteLine();
        }
    }
}

class RepositorioLocacoes
{
    private List<Locacao> locacoesCadastradas = new List<Locacao>();

    public void AdicionarLocacao(Locacao locacao)
    {
        locacoesCadastradas.Add(locacao);
    }

    public void ListarTodas()
    {
        for (int i = 0; i < locacoesCadastradas.Count; i++)
        {
            locacoesCadastradas[i].Mostrar();
            Console.WriteLine();
        }
    }

    public void FinalizarTodas()
    {
        for (int i = 0; i < locacoesCadastradas.Count; i++)
        {
            if (locacoesCadastradas[i].Veiculo.Disponivel)
            {
                locacoesCadastradas[i].EncerrarLocacao(0);
            }
        }
    }
}


class Program
{
    static void Main()
    {
        RepositorioClientes repoClientes = new RepositorioClientes();
        RepositorioVeiculos repoVeiculos = new RepositorioVeiculos();
        RepositorioLocacoes repoLocacoes = new RepositorioLocacoes();

        int opcao;

        do
        {
            Console.WriteLine("1 - Cadastrar Cliente");
            Console.WriteLine("2 - Cadastrar Veiculo");
            Console.WriteLine("3 - Iniciar Locacao");
            Console.WriteLine("4 - Finalizar Locacoes");
            Console.WriteLine("5 - Listar Clientes");
            Console.WriteLine("6 - Listar Veiculos");
            Console.WriteLine("7 - Listar Locacoes");
            Console.WriteLine("8 - Sair");
            Console.WriteLine("Escolha uma opcao: ");
            opcao = int.Parse(Console.ReadLine() ?? "8");

            if (opcao == 1)
            {
                Console.WriteLine("1 - Pessoa Fisica");
                Console.WriteLine("2 - Empresa");
                Console.WriteLine("Escolha o tipo: ");
                int tipo = int.Parse(Console.ReadLine() ?? "1");

                Console.WriteLine("Nome: ");
                string nome = Console.ReadLine() ?? "";
                Console.WriteLine("Endereco: ");
                string endereco = Console.ReadLine() ?? "";

                if (tipo == 1)
                {
                    Console.WriteLine("CPF: ");
                    string cpf = Console.ReadLine() ?? "";
                    Console.WriteLine("Idade: ");
                    int idade = int.Parse(Console.ReadLine() ?? "0");

                    Pessoa novaPessoa = new Pessoa(nome, endereco, cpf, idade);
                    repoClientes.AdicionarCliente(novaPessoa);
                }
                else
                {
                    Console.WriteLine("CNPJ: ");
                    string cnpj = Console.ReadLine() ?? "";

                    Empresa novaEmpresa = new Empresa(nome, endereco, cnpj);
                    repoClientes.AdicionarCliente(novaEmpresa);
                }

                Console.WriteLine("Cliente cadastrado com sucesso!");
            }
            else if (opcao == 2)
            {
                Console.WriteLine("1 - Automovel");
                Console.WriteLine("2 - Onibus");
                Console.WriteLine("3 - Motocicleta");
                Console.WriteLine("Escolha o tipo: ");
                int tipo = int.Parse(Console.ReadLine() ?? "1");

                Console.WriteLine("Renavam: ");
                int renavam = int.Parse(Console.ReadLine() ?? "0");
                Console.WriteLine("Modelo: ");
                string modelo = Console.ReadLine() ?? "";
                Console.WriteLine("Quilometragem: ");
                double quilometragem = double.Parse(Console.ReadLine() ?? "0");
                Console.WriteLine("Valor da diaria: ");
                double valorDiaria = double.Parse(Console.ReadLine() ?? "0");

                if (tipo == 1)
                {
                    Console.WriteLine("Capacidade do porta-malas: ");
                    double portamalas = double.Parse(Console.ReadLine() ?? "0");

                    Automoveis novoAutomovel = new Automoveis(renavam, modelo, quilometragem, valorDiaria, portamalas);
                    repoVeiculos.AdicionarVeiculo(novoAutomovel);
                }
                else if (tipo == 2)
                {
                    Console.WriteLine("Numero de eixos: ");
                    int eixos = int.Parse(Console.ReadLine() ?? "0");

                    Onibus novoOnibus = new Onibus(renavam, modelo, quilometragem, valorDiaria, eixos);
                    repoVeiculos.AdicionarVeiculo(novoOnibus);
                }
                else
                {
                    Console.WriteLine("Potencia do motor (cilindradas): ");
                    double potencia = double.Parse(Console.ReadLine() ?? "0");

                    Motocicleta novaMoto = new Motocicleta(renavam, modelo, quilometragem, valorDiaria, potencia);
                    repoVeiculos.AdicionarVeiculo(novaMoto);
                }

                Console.WriteLine("Veiculo cadastrado com sucesso!");
            }
            else if (opcao == 3)
            {
                Console.WriteLine("Renavam do veiculo: ");
                int renavam = int.Parse(Console.ReadLine() ?? "0");

                Console.WriteLine("Codigo do cliente: ");
                int codigoCliente = int.Parse(Console.ReadLine() ?? "0");

                Veiculo veiculo = repoVeiculos.BuscarPorRenavam(renavam);
                Cliente cliente = repoClientes.BuscarPorCodigo(codigoCliente);

                if (veiculo == null)
                {
                    Console.WriteLine("Veiculo nao cadastrado!");
                }
                else if (cliente == null)
                {
                    Console.WriteLine("Cliente nao cadastrado!");
                }
                else if (veiculo.Disponivel)
                {
                    Console.WriteLine("Veiculo ja esta locado!");
                }
                else
                {
                    Console.WriteLine("Numero de diarias: ");
                    int diarias = int.Parse(Console.ReadLine() ?? "1");

                    DateTime dataRetirada = DateTime.Now;

                    veiculo.IniciarLocacao();
                    Locacao novaLocacao = new Locacao(cliente, veiculo, dataRetirada, diarias);
                    repoLocacoes.AdicionarLocacao(novaLocacao);

                    Console.WriteLine($"Locacao registrada! Valor total: {novaLocacao.CalcularValorTotal()}");
                }
            }
            else if (opcao == 4)
            {
                repoLocacoes.FinalizarTodas();
                Console.WriteLine("Locacoes finalizadas!");
            }
            else if (opcao == 5)
            {
                repoClientes.ListarTodos();
            }
            else if (opcao == 6)
            {
                repoVeiculos.ListarTodos();
            }
            else if (opcao == 7)
            {
                repoLocacoes.ListarTodas();
            }

        } while (opcao != 8);
    }
}
