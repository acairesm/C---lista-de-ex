//media do aluno


using System;
using System.Globalization;

namespace Escola{


class Program
{
    static void Main(string[] args)
    {
        
        Console.WriteLine("Digite o seu nome: ");
        string nome = Console.ReadLine();

        Console.WriteLine("Digite a sua matricula: ");
        int matricula = int.Parse(Console.ReadLine());

        Console.WriteLine("Digite a nota 1: ");
        int nota1 = int.Parse(Console.ReadLine());

         Console.WriteLine("Digite a nota 2: ");
        int nota2 = int.Parse(Console.ReadLine());


        Aluno aluno = new Aluno(nome, matricula, nota1, nota2);

        aluno.SituacaoAluno();
    }
}
}