using System;

class Program
{
    static void Main()
    {
        double salario;
        int codigo;

        Console.Write("Digite o salário atual: ");
        salario = Convert.ToDouble(Console.ReadLine());

        Console.Write("Digite o código do cargo (101, 102, 103 ou 104): ");
        codigo = Convert.ToInt32(Console.ReadLine());

        string cargo;
        double reajuste;

        if (codigo == 101)
        {
            cargo = "Administrador";
            reajuste = 0.008;   // 0,80%
        }
        else if (codigo == 102)
        {
            cargo = "Engenheiro";
            reajuste = 0.0065;  // 0,65%
        }
        else if (codigo == 103)
        {
            cargo = "Medico";
            reajuste = 0.006;   // 0,60%
        }
        else if (codigo == 104)
        {
            cargo = "Outro cargo";
            reajuste = 0.0055;  // 0,55%
        }
        else
        {
            cargo = "Outro cargo";
            reajuste = 0.0055;  // trata código diferente como "Outro cargo"
        }

        double aumento = salario * reajuste;
        double novoSalario = salario + aumento;

        Console.WriteLine("\n===== RESULTADO =====");
        Console.WriteLine("Cargo: " + cargo);
        Console.WriteLine("Salario antigo: R$ " + salario.ToString("F2"));
        Console.WriteLine("Novo salario: R$ " + novoSalario.ToString("F2"));
        Console.WriteLine("Diferenca: R$ " + aumento.ToString("F2"));
    }
}
