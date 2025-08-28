using System;

namespace EstoqueApp
{
    public class Estoque
    {
        public string Nome_produto { get; set; }
        public int Codigo { get; set; }
        public double Preco { get; set; }
        public int Quantidade { get; set; }

        public Estoque(string Nome_produto, int Codigo, double Preco, int Quantidade)
        {
            this.Nome_produto = Nome_produto;
            this.Codigo = Codigo;
            this.Preco = Preco;
            this.Quantidade = Quantidade;
        }

        // 🔹 Método para cadastrar produto
        public static Estoque Cadastrar()
        {
            Console.WriteLine("Digite o nome do produto:");
            string nome_produto = Console.ReadLine();

            Console.WriteLine("Digite o código do produto:");
            int codigo = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Digite o preço do produto:");
            double preco = double.Parse(Console.ReadLine()!);

            Console.WriteLine("Digite a quantidade em estoque:");
            int quantidade = int.Parse(Console.ReadLine()!);

            return new Estoque(nome_produto, codigo, preco, quantidade);
        }

        // 🔹 Método para exibir produto (sem parâmetros, usa os próprios atributos do objeto)
        public void Exibir()
        {
            Console.WriteLine($"Produto: {Nome_produto}");
            Console.WriteLine($"Código: {Codigo}");
            Console.WriteLine($"Preço: R$ {Preco}");
            Console.WriteLine($"Quantidade: {Quantidade}");
        }

                public double ValorTotal()
        {
            return Preco * Quantidade;
        }

            public double ValorTotalEstoque()
            {
                return Preco * Quantidade;
            }
    }
}
