using System;

public class Program
{
    public static void Main(String[] args)
    {
        Console.WriteLine("Escolha o produto e a quantidade desejada ou digite '0' para sair:");
        Console.WriteLine("------------------------------------");
        Console.WriteLine("CODIGO  |  ESPECIFICAÇÃO    |  PRECO");
        Console.WriteLine("------------------------------------");
        Console.WriteLine("1       |  Cachorro Quente  |  4,00");
        Console.WriteLine("2       |  X-Salada         |  4,50");
        Console.WriteLine("3       |  X-Bacon          |  5,00");
        Console.WriteLine("4       |  Torrada Simples  |  2,00");
        Console.WriteLine("5       |  Refrigerante     |  1,50");
        Console.WriteLine("------------------------------------");


        int codigo, quantidade;
        double total = 0;

        while (true)
        {

            string[] valores = Console.ReadLine().Split(' ');
            codigo = int.Parse(valores[0]);

            if (codigo == 0)
            {
                break;
            }

            quantidade = int.Parse(valores[1]);
            double preco = 0;

            switch (codigo)
            {
                case 1:
                    preco = 4.00;
                    break;
                case 2:
                    preco = 4.50;
                    break;
                case 3:
                    preco = 5.00;
                    break;
                case 4:
                    preco = 2.00;
                    break;
                case 5:
                    preco = 1.50;
                    break;
                default:
                    Console.WriteLine("Codigo invalido");
                    continue;
            }
            total += preco * quantidade;
        }
        
        Console.WriteLine($"Total a pagar: R$ {total:F2}");
    }
}