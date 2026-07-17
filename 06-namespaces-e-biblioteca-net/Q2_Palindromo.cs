//Atividade 7

using System;
using System.Collections.Generic;

static class Palindromo
{
    public static bool Verificar(string texto)
    {
        Stack<char> pilha = new Stack<char>();
        int metade = texto.Length / 2;

        for (int i = 0; i < texto.Length; i++)
        {
            if (i < metade)
            {
                pilha.Push(texto[i]);
            }
            else
            {
                if (texto[i] != pilha.Pop())
                {
                    return false;
                }
            }
        }
        return true;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Digite uma string: ");
        string texto = Console.ReadLine() ?? "";

        bool resultado = Palindromo.Verificar(texto);

        if (resultado == true)
        {
            Console.WriteLine("A string é sim um palíndromo");   
        }
        else
        {
            Console.WriteLine("A string não é um palíndromo");  
        }
    }
}