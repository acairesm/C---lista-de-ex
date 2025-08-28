using System;
using System.Collections.Generic;

namespace EstoqueApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            List<Estoque> produtos = new List<Estoque>();
            string opcao;

            do
            {
                Estoque produto = Estoque.Cadastrar();
                produtos.Add(produto);

                Console.WriteLine("Deseja cadastrar outro produto? (s/n)");
                opcao = Console.ReadLine()!.ToLower();

            } while (opcao == "s");


            double totalGeral = 0; // acumulador

            Console.WriteLine("\nProdutos cadastrados:\n");

            foreach (var p in produtos)
            {
                p.Exibir();

                double totalProduto = p.ValorTotal(); // agora ele retorna
                Console.WriteLine($"Total do produto em estoque: R$ {totalProduto}");

                totalGeral += totalProduto; // soma ao total geral
                Console.WriteLine("------------------------------");
            }

            Console.WriteLine($"\n💰 Valor total de TODOS os produtos no estoque: R$ {totalGeral}");
        }
    }
}
