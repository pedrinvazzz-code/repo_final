//Atividade 8

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;

class Cliente
{
    private string nome;
    private string email;
    private string telefone;

    public Cliente(string nome, string email, string telefone)
    {
        this.nome = nome;
        this.email = email;
        this.telefone = telefone;
    }

    public string Nome
    {
        get { return nome; }
        set { nome = value; }
    }

    public string Email
    {
        get { return email; }
        set { email = value; }
    }

    public string Telefone
    {
        get { return telefone; }
        set { telefone = value; }
    }

    public void Mostrar()
    {
        Console.WriteLine($"Nome: {nome}");
        Console.WriteLine($"Email: {email}");
        Console.WriteLine($"Telefone: {telefone}");
    }
}

class RepositorioClientes
{
    private List<Cliente> listaClientes;
    private string caminhoArquivo;

    public RepositorioClientes(string caminhoArquivo)
    {
        this.caminhoArquivo = caminhoArquivo;
        listaClientes = new List<Cliente>();
    }

    public void Adicionar(Cliente cliente)
    {
        listaClientes.Add(cliente);
    }

    public void ExibirTodos()
    {
        for (int i = 0; i < listaClientes.Count; i++)
        {
            Console.WriteLine($"\nCliente {i + 1}:");
            listaClientes[i].Mostrar();
        }
    }

    public void Salvar()
    {
        try
        {
            StreamWriter sw = new StreamWriter(caminhoArquivo);
            string json = JsonSerializer.Serialize(listaClientes);
            sw.WriteLine(json);
            sw.Close();
            Console.WriteLine("Dados salvos com sucesso!");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Erro ao salvar: {e.Message}");
        }
    }
}
class Program
{
    static void Main()
    {
        RepositorioClientes rep = new RepositorioClientes("clientes.json");
        int opcao;

        do
        {
            Console.WriteLine("1 - Cadastrar novo cliente");
            Console.WriteLine("2 - Ver clientes cadastrados");
            Console.WriteLine("3 - Salvar clientes em arquivo");
            Console.WriteLine("4 - Sair");
            Console.WriteLine("Escolha uma opcao: ");
            opcao = int.Parse(Console.ReadLine() ?? "4");

            if (opcao == 1)
            {
                Console.WriteLine("Digite o nome: ");
                string nome = Console.ReadLine() ?? "";
                Console.WriteLine("Digite o email: ");
                string email = Console.ReadLine() ?? "";
                Console.WriteLine("Digite o telefone: ");
                string telefone = Console.ReadLine() ?? "";

                Cliente c = new Cliente(nome, email, telefone);
                rep.Adicionar(c);
                Console.WriteLine("Cliente cadastrado com sucesso!");
            }
            else if (opcao == 2)
            {
                rep.ExibirTodos();
            }
            else if (opcao == 3)
            {
                rep.Salvar();
            }

        } while (opcao != 4);
    }
}