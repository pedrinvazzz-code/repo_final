// Programação Orientada a Objetos - Trabalho 1

// Trab1-Ex1:

Console.WriteLine("Hello World!");

// Trab1-Ex2:

Console.WriteLine("Digite sua altura: ");
string? strAltura = Console.ReadLine();
float Altura = float.Parse(strAltura);
Console.WriteLine("Digite seu peso: ");
string? strPeso = Console.ReadLine();
float Peso = float.Parse(strPeso);

float IMC = Peso/(Altura*Altura);

Console.WriteLine($"O IMC de uma pessoa com peso {Peso} e altura {Altura} é {IMC}");

// Exercício 3:

Console.WriteLine("Qual foi a sua nota na P1? ");
string strP1 = Console.ReadLine() ??"";
double nota1 = double.Parse(strP1);

Console.WriteLine("Qual foi a sua nota na P2?");
string strP2 = Console.ReadLine() ??"";
double nota2 = double.Parse(strP2);

Console.WriteLine("Qual foi sua nota na P3?");
string strP3 = Console.ReadLine() ??"";
double nota3 = double.Parse(strP3);

Console.WriteLine("Quantas faltas você teve?");
string str_falta = Console.ReadLine() ??"";
int faltas = int.Parse(str_falta);

double nf = (nota1+nota2+nota3);

if (faltas >= 18)
{
    Console.WriteLine("Reprovado por falta!");
}
else if (nf >= 90)
{
    Console.WriteLine("Aprovado com conceito A");
}
else if (nf >= 70)
{
    Console.WriteLine("Aprovado com conceito B");
}
else if (nf >= 60)
{
    Console.WriteLine("Aprovado com conceito C");
}
else
{
    Console.WriteLine("Reprovado por nota!");
}

// Exercício 4:

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

Console.WriteLine("Qual foi a sua nota na P1? ");
string strP1 = Console.ReadLine() ??"";
double nota1 = double.Parse(strP1);

Console.WriteLine("Qual foi a sua nota na P2?");
string strP2 = Console.ReadLine() ??"";
double nota2 = double.Parse(strP2);

Console.WriteLine("Qual foi sua nota na P3?");
string strP3 = Console.ReadLine() ??"";
double nota3 = double.Parse(strP3);

Console.WriteLine("Quantas faltas você teve?");
string str_falta = Console.ReadLine() ??"";
int faltas = int.Parse(str_falta);

double nf = (nota1+nota2+nota3);

string situacao = (faltas > 18) ? "Reprovado por falta"
                : (nf >= 60) ? "Aprovado"
                : "Reprovado por nota";

Console.WriteLine(situacao);

// Exercício 5:

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

Console.WriteLine("O que deseja fazer?");
Console.WriteLine("Selecione uma das Opções abaixo:");
Console.WriteLine("1 -  Calcular a área de um círculo");
Console.WriteLine("2 - Calcular a área de um retângulo");
Console.WriteLine("3 - Calcular a área de um triângulo");
Console.WriteLine("4 - Finalizar");

string str_opcao = Console.ReadLine() ??"";
int opcao = int.Parse(str_opcao);

switch (opcao)
{
    case 1:
        Console.WriteLine("Digite o raio:");
        double raio = double.Parse(Console.ReadLine());

        double area_circulo = 3.14 * raio * raio;

        Console.WriteLine("A area do circulo é: " + area_circulo);
        break;

    case 2:
        Console.WriteLine("Digite a base:");
        double base_ret = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite a altura:");
        double altura_ret = double.Parse(Console.ReadLine());

        double area_ret = base_ret * altura_ret;

        Console.WriteLine("A area do retangulo é: " + area_ret);
        break;

    case 3:
        Console.WriteLine("Digite a base:");
        double base_tri = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite a altura:");
        double altura_tri = double.Parse(Console.ReadLine());

        double area_tri = (base_tri * altura_tri) / 2;

        Console.WriteLine("A area do triangulo é: " + area_tri);
        break;

    case 4:
        Console.WriteLine("Fim");
        break;

    default:
        Console.WriteLine("Opcao invalida");
        break;
}