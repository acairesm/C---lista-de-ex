using System;

namespace Escola{

public class Aluno{

    public string Nome {get; set;}
    public int Nota1 {get; set;}
    public int Nota2 {get; set;}
    public int Matricula {get; set;}


    public Aluno (string nome, int matricula, int nota1, int nota2) {
        Nome = nome;
        Matricula = matricula;
        Nota1 = nota1;
        Nota2 = nota2;
    }



public float CalcularMedia(){
    return (Nota1 + Nota2) / 2;
}

public void SituacaoAluno(){

    Console.WriteLine($"NOME: {Nome}: ");
    Console.WriteLine($"MATRICULA: {Matricula}: ");


    float media = CalcularMedia();
    if (media >= 7){
        Console.WriteLine("Aprovado");
    } else if (media >= 5 && media < 7){
        Console.WriteLine("Recuperação");
    } else {
        Console.WriteLine("Reprovado");
    }
}
}
}

