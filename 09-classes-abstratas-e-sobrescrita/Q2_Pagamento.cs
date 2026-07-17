//Atividade 10

//QUESTÃO 2:
using System;

abstract class Pagamento
{
    public double ValorOriginal { get; set; }

    public Pagamento(double valorOriginal)
    {
        ValorOriginal = valorOriginal;
    }

    public abstract double CalcularTotalAPagar();
}

class PagamentoPix : Pagamento
{
    public PagamentoPix(double valorOriginal) : base(valorOriginal)
    {
    }

    public override double CalcularTotalAPagar()
    {
        return ValorOriginal * 0.9;
    }
}

class PagamentoCredito : Pagamento
{
    public int NumeroDeParcelas { get; set; }

    public PagamentoCredito(double valorOriginal, int numeroDeParcelas) : base(valorOriginal)
    {
        NumeroDeParcelas = numeroDeParcelas;
    }

    public override double CalcularTotalAPagar()
    {
        return ValorOriginal * (1 + (0.02 * NumeroDeParcelas));
    }
}

class Program
{
    static void Main()
    {
        PagamentoPix pix1 = new PagamentoPix(100);
        PagamentoCredito credito1 = new PagamentoCredito(100, 3);

        Console.WriteLine($"Pagamento Pix - Valor original: {pix1.ValorOriginal}, Total a pagar: {pix1.CalcularTotalAPagar()}");
        Console.WriteLine($"Pagamento Credito - Valor original: {credito1.ValorOriginal}, Parcelas: {credito1.NumeroDeParcelas}, Total a pagar: {credito1.CalcularTotalAPagar()}");

        Console.WriteLine("\nDigite o valor original do pagamento: ");
        double valor = double.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine("Escolha a forma de pagamento (1 - Pix, 2 - Credito): ");
        int forma = int.Parse(Console.ReadLine() ?? "1");

        Pagamento pagamento;

        if (forma == 1)
        {
            pagamento = new PagamentoPix(valor);
        }
        else
        {
            Console.WriteLine("Digite o numero de parcelas: ");
            int parcelas = int.Parse(Console.ReadLine() ?? "1");
            pagamento = new PagamentoCredito(valor, parcelas);
        }

        Console.WriteLine($"\nValor final a pagar: {pagamento.CalcularTotalAPagar()}");
    }
}