using System;

class Produto
{
    public string Nome { get; set; }
    public double Preco { get; set; }
    public int Quantidade { get; set; }

    public double CalcularTotal()
    {
        return Preco * Quantidade;
    }

    public void ExibirDados()
    {
        Console.WriteLine("\n=== Dados do Produto ===");
        Console.WriteLine($"Nome:       {Nome}");
        Console.WriteLine($"Preço:      R$ {Preco:F2}");
        Console.WriteLine($"Quantidade: {Quantidade}");
        Console.WriteLine($"Total:      R$ {CalcularTotal():F2}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Produto produto = new Produto();

        Console.WriteLine("=== Cadastro de Produto ===\n");

        Console.Write("Digite o nome do produto: ");
        produto.Nome = Console.ReadLine();

        Console.Write("Digite o preço: ");
        produto.Preco = double.Parse(Console.ReadLine());

        Console.Write("Digite a quantidade: ");
        produto.Quantidade = int.Parse(Console.ReadLine());

        produto.ExibirDados();
    }
}