//Desafio 01: Calculador de Lucro de Carga (exemp_04)
//Faça um programa que calcule o lucro líquido de uma operação de transporte para uma transportadora.

//Regras de Negócio: O sistema deve receber do usuário o valor total
//do frete e o custo do Diesel consumido na viagem e depois calcular o lucro.

//Saída de Dados: Exiba o resultado formatado como moeda (R$).

//Condição Especial: Caso o lucro seja negativo (menor que zero), o programa deve
//exibir o valor como "Prejuízo" e imprimir o alerta:
//"ALERTA: Prejuízo detectado no fechamento desta carga!".
using System.Globalization;

namespace exemp_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Cria objeto do tipo CultureInfo
            CultureInfo br = new CultureInfo("pt-BR"); 

            Console.Write(" Digite o valor do frete (R$): ");
            double valorFrete = double.Parse(Console.ReadLine()!, br); //Coalescência nula!

            Console.Write(" Digite o valor do combustível (R$ Diesel): ");
            double custoDiesel = double.Parse(Console.ReadLine()!, br);

            double lucroLiquido = valorFrete - custoDiesel; //Lógica do negócio

            //Teste de condição: O LUCRO FOI NEGATIVO?
            if (lucroLiquido < 0)
            {
                // C => Currency = moeda!
                Console.WriteLine($"\n\nVALOR LUCRO: {lucroLiquido.ToString("C",br)}");
                Console.WriteLine("PREJUIZO: ALERTA: Prejuízo detectado no fechamento desta carga\n\n");
            }
            else if (lucroLiquido == 0)
            {
                Console.WriteLine($"\n\nVALOR: {lucroLiquido.ToString("C",br)}");
                Console.WriteLine("SEM LUCRO REAL!\n\n");
            }
            else {
                Console.WriteLine($"\n\nLUCRO: {lucroLiquido.ToString("C", br)}");
                Console.WriteLine("LUCRO REAL CONFIRMADO!\n\n");
            }
       
        }
    }
}