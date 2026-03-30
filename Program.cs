using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        List<string> listaDeCompras = new List<string>();
        string entrada = "";

        Console.WriteLine("--- Lista de Compras Inteligente ---");
        Console.WriteLine("Digite os produtos (ou 'fim' para encerrar):");


        while (true)
        {
            Console.Write("Produto: ");
            entrada = Console.ReadLine();

            if (entrada.ToLower() == "fim") 
                break;


            if (!string.IsNullOrWhiteSpace(entrada))
            {
                listaDeCompras.Add(entrada);
            }
        }

        listaDeCompras.Sort();

        Console.WriteLine("\n--- Produtos com a letra 'A' (Ordem Alfabética) ---");

        foreach (string produto in listaDeCompras)
        {
            if (produto.StartsWith("A", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("- " + produto);
            }
        }
    }
}