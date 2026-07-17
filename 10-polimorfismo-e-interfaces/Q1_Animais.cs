

//Atividade 11 - Questão 1

abstract class Animais
{
    private string nome;

    public string Nome
    {
        get{return nome;}
        set{nome = value;}
    }

    public Animais(string nome)
    {
        this.nome = nome;
    }

    public abstract void EmitirSom();
}

class Cães : Animais
{
    private string raca;

    public string Raca
    {
        get{return raca;}
        set{raca = value;}
    }

    public Cães(string nome, string raca) : base(nome)
    {
        this.raca = raca;
    }

    public override void EmitirSom()
    {
        Console.WriteLine("Au au");
    }
}

class Gatos : Animais
{
    private string cor;

    public string Cor
    {
        get{return cor;}
        set{cor = value;}
    }

    public Gatos(string nome, string cor) : base(nome)
    {
        this.cor = cor;
    }

    public override void EmitirSom()
    {
        Console.WriteLine("miau");
    }
}

class Program
{
    static void Main()
    {
        Animais[] listaDeAnimais = new Animais[] 
        {
            new Cães("Rex", "Labrador"),
            new Gatos("Mimi", "Preto")
        };

        foreach (Animais animal in listaDeAnimais)
        {
            Console.WriteLine($"O animal {animal.Nome} faz o som:");
            
            animal.EmitirSom();
        }
    }
}