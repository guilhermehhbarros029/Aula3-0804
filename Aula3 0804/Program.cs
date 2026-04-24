using System;

public class Program
{
    public static void Main()
    {
        /*
          Operadores de comparação
          Maior que: >
          Menor que: <
          Maior ou igual a: >=
          Menor ou igual a: <=
          Igual a: ==
          Diferente de: !=    
         */

        int numero = 10;
        Console.WriteLine(numero > 9);
        Console.WriteLine(numero >= 15);
        Console.WriteLine(numero < 30);
        Console.WriteLine(numero  <= 10);
        Console.WriteLine(numero == 10);
        Console.WriteLine(numero != 5);

        /* Operadores lógicos*/
        /* 
          && (E / AND): Retorna verdadeiro se ambas as expressões forem verdadeiras. 
          || (OU / OR): Retorna verdadeiro se pelo menos uma das expressões for verdadeira.
          ! (NÃO / NOT): Inverte o valor lógico de uma expressão. Retorna verdadeiro se a expressão for falsa e vice-versa.  
        */


        int idade = 20;
        bool temCNH = true;

        Console.WriteLine(idade >= 18 && temCNH);

        /* Operadores de condicionais*/
        /* 
         SE - IF: Permite executar um bloco de código se uma condição for verdadeira.
         SE SENÃO - ELSE IF : Permite verificar múltiplas condições sequencialmente.
         SENÃO - ELSE : Permite executar um bloco de código alternativo se a condição do if for falsa.
         */


        if (idade >= 10 && temCNH)

        {
            Console.WriteLine("Você pode dirigir.");
        }


        bool nomeNaLista = true;
        bool temConvite = false;

        if (nomeNaLista || temConvite)
        {
            Console.WriteLine("Você pode entrar na festa.");
        }


        bool temCarteira = false;

        if(!temCarteira)
        {
            Console.WriteLine("Você não pode dirigir.");
        }

        

        // EXERCICIO: Diga se o número é par ou ímpar.



        int num = 7;

        if (num % 2 == 0)
        {
            Console.WriteLine("O número é Par");
        }

        else
        {
            Console.WriteLine("O número é Ímpar");
        }




         
        // EXERCICIO: UNIDADE, DEZENA E CENTENA

        num = 10;
        if (num < 10)
        {
            Console.WriteLine("É uma unidade");
        }
        else if (num < 100)
        {
            Console.WriteLine("É uma dezena");
        }
        else
        {
            Console.WriteLine("É uma centena");
        }



        // EXERCICIO: Verificar se o número é positivo, negativo ou zero.

        int numpos = 0;

        if (numpos > 0)
        {
            Console.WriteLine("O número é positivo");
        }
       else if (numpos < 0)
        {
          Console.WriteLine("O número é negativo");
        }
        else
        {
            Console.WriteLine("O número é zero");
        }


        string curso = "TI";
        string turno = "Manhã";
        bool matricula = true;


        if (curso == "TI" && turno == "Manhã" && matricula)
        {
            Console.WriteLine("Você está matriculado no curso de TI no turno da manhã.");
        }
        else if (curso == "TI" && turno == "Manhã" && !matricula)
        {
            Console.WriteLine("Você está matriculado no curso de TI no turno da manhã, porem está com problema com a matricula.");
        }



         else
        {
            Console.WriteLine("Você não está matriculado no curso de TI no turno da manhã.");
        }

    }
}
