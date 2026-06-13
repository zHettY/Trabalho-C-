using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Digite a nota do aluno (0 a 100): ");
        double nota = double.Parse(Console.ReadLine());

        if (nota >= 70)
        {
            Console.WriteLine("Aprovado!");
        }
        else if (nota >= 50)
        {
            Console.WriteLine("Recuperação.");
        }
        else
        {
            Console.WriteLine("Reprovado.");
        }
    }
}