using System;

class Cliente
{
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Telefone { get; set; }

    public void ExibirDados()
    {
        Console.WriteLine("\n=== Dados do Cliente ===");
        Console.WriteLine($"Nome:     {Nome}");
        Console.WriteLine($"Email:    {Email}");
        Console.WriteLine($"Telefone: {Telefone}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Cliente cliente = new Cliente();

        Console.WriteLine("=== Cadastro de Cliente ===\n");

        Console.Write("Digite o nome: ");
        cliente.Nome = Console.ReadLine();

        Console.Write("Digite o email: ");
        cliente.Email = Console.ReadLine();

        Console.Write("Digite o telefone: ");
        cliente.Telefone = Console.ReadLine();

        cliente.ExibirDados();
    }
}