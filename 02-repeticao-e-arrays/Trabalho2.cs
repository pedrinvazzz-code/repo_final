
// Questão 1
for (int  i= 0; i <20; i++)
{
    Console.WriteLine("Hello, World!");
}

//Questão 2

Console.WriteLine("Digite um número como referência de repeteição: ");
string strnum = Console.ReadLine() ?? "0";
int num = int.Parse(strnum);

for (int i = 0; i < num; i++)
{
    Console.WriteLine(i);
}

//Questão 3

Console.WriteLine("Digite um valor para 'n': ");
string nstrnum = Console.ReadLine() ?? "0";
int nnum = int.Parse(nstrnum);

Console.WriteLine("Digite um valor para 'm': ");
string mstrnum = Console.ReadLine() ?? "0";
int mnum = int.Parse(mstrnum);

Console.WriteLine($"Vamos verificar os valores de {nnum} até {mnum}");

for (int i = nnum; i <= mnum; i++)
{
    Console.WriteLine(i);
}

//Questão 4

Console.WriteLine("Digite um valor para referência: ");
string nstrnum = Console.ReadLine() ?? "1";
int nnum = int.Parse(nstrnum);

for (int i = 1; i < nnum; i+=2)
{
    Console.WriteLine(i);
}

//Questão 5

Console.WriteLine("Digite um número para definirmos o limite: ");
string strnum = Console.ReadLine() ?? "0";
int num = int.Parse(strnum);

for (int i = 0; i < num; i += 2)
{
    Console.WriteLine(i);
}

//Questão 6

Console.WriteLine("Digite uma string para contarmos quantos caracteres 'a' ela possui: ");
string texto = Console.ReadLine() ?? " ";
int tamanho = texto.Length;
int contador = 0;

for (int i = 0; i<tamanho; i++)
{
    if (texto[i] == 'a')
        contador ++;
}

Console.WriteLine($"O tamanho total da string é {tamanho} e ela possui {contador} vez/vezes a letra 'a'.");

//Questão 7

Console.WriteLine("Escreva uma combinação de caracteres: ");
string caracteres  = Console.ReadLine() ?? " ";
int tamanho = caracteres.Length;
int cont_digito = 0;

for (int i = 0; i < tamanho; i++)
{
    if (Char.IsDigit(caracteres[i]))
    {
        cont_digito ++;
    }
}

Console.WriteLine($"O total de caracteres que não são dígitos é: {tamanho - cont_digito}");

//Questão 8

string[] lista = new string[10];
int num = 0;

for (num = 0; num < 10; num++)
{
    Console.WriteLine("digite uma string: ");
    lista[num] = Console.ReadLine() ?? "";
}
Console.WriteLine("Textos na ordem normal:");
foreach (string texto in lista)
{
    Console.WriteLine(texto);
}
Console.WriteLine("Textos na ordem inversa:");
for (int i = 9; i >= 0; i--)
{
    Console.WriteLine(lista[i]);
}

//Questão 9

Console.WriteLine("Digite o seu nome: ");
string strnome = Console.ReadLine() ?? "";
int tamanho_nome = strnome.Length;

while (tamanho_nome <3)
{
    Console.WriteLine("Nome inválido. Digite um nome com mais de 3 caracteres: ");
    strnome = Console.ReadLine() ?? "";
    tamanho_nome = strnome.Length;
}

//Questão 10

int[] numeros = new int[100];
int i = 0;
int total = 0;
string entrada = "";

Console.WriteLine("digite algum numero ou enter pra parar");

while(i < 100)
{
    entrada = Console.ReadLine();
    if(entrada == "")
        break;
    
    numeros[i] = int.Parse(entrada);
    total = total + numeros[i];
    i ++;
    Console.WriteLine("digite o proximo numero");
}

Console.WriteLine("agora os numeros de trás pra frente:");

int j = i - 1;
while(j >= 0)
{
    Console.WriteLine(numeros[j]);
    j = j - 1;
}

Console.WriteLine("a soma de tudo eh: " + total);

//Questão 11

int numero_escolha = 0;

do
{    Console.WriteLine("1 - circulo");
    Console.WriteLine("2 - retangulo");
    Console.WriteLine("3 - sair");
    
    string texto = Console.ReadLine();
    numero_escolha = int.Parse(texto);

    if(numero_escolha == 1)
    {
        Console.WriteLine("digite o valor do raio:");
        double r = double.Parse(Console.ReadLine());
        double area = 3.14 * r * r;
        Console.WriteLine("area = " + area);
    }
    else if(numero_escolha == 2)
    {
        Console.WriteLine("digite o valor da base:");
        double b = double.Parse(Console.ReadLine());
        Console.WriteLine("digite o valor da altura:");
        double a = double.Parse(Console.ReadLine());
        double resultado = b * a;
        Console.WriteLine("area retangulo = " + resultado);
    }
    else if(numero_escolha == 3)
    {
        Console.WriteLine("tchau");
    }
    else
    {
        Console.WriteLine("numero errado");
    }
    
    Console.WriteLine("");
    Console.WriteLine("aperte enter pra continuar");
    Console.ReadLine();
}
while(numero_escolha != 3);

