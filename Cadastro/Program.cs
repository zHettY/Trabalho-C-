using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<string> produtos = new List<string>();

        Console.WriteLine("=== Cadastro de Produtos ===\n");

        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"Digite o nome do produto {i}: ");
            string produto = Console.ReadLine();
            produtos.Add(produto);
        }

        Console.WriteLine("\n=== Produtos Cadastrados ===");

        for (int i = 0; i < produtos.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {produtos[i]}");
        }
    }
}