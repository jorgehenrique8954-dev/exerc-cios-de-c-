using System;

class Program
{
    static void Main()
    {
        int pares = 0;
        int impares = 0;
        int positivos = 0;
        int negativos = 0;

        string resposta = "N";

        while (resposta != null && resposta.ToUpper() != "S")
        {
            Console.Write("Digite um número inteiro: ");
            int numero;

            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Entrada inválida. Digite um número inteiro: ");
            }

            if (numero % 2 == 0)
            {
                pares++;
            }
            else
            {
                impares++;
            }

            if (numero > 0)
            {
                positivos++;
            }
            else if (numero < 0)
            {
                negativos++;
            }

            Console.Write("Deseja encerrar o programa? (S/N): ");
            resposta = Console.ReadLine();
        }

        Console.WriteLine("\nQuantidade de números pares: " + pares);
        Console.WriteLine("Quantidade de números ímpares: " + impares);
        Console.WriteLine("Quantidade de números positivos: " + positivos);
        Console.WriteLine("Quantidade de números negativos: " + negativos);
    }
}
