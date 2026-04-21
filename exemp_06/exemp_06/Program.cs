//Desafio 03: Reajuste Automático de Tarifa de Pedágio (exemp_06)
//Faça um programa que atualize automaticamente o valor das tarifas de pedágio após
//um reajuste inflacionário de 15%.

//Regras de Negócio: Receba o valor atual da tarifa de pedágio.

//Cálculo: Aplique o reajuste de 15% sobre o valor informado.

//Saída de Dados: Exiba o novo valor da tarifa formatado como moeda brasileira (R$).
//O programa deve mostrar a mensagem: "Novo pedágio: R$ XX,XX".

using System.Globalization;
using System.Transactions;

namespace exemp_06 { 
    public class Program {
        public static void Main(string[] args) {

            CultureInfo formatarBrasil = new CultureInfo("pt-BR");

            Console.Write("Digite o valor a ser tarifado: ");
            double valorAntigo = double.Parse(Console.ReadLine()!);

            // Forma tradicional (deselegante)
            //double valorReajustado = valorAntigo + (valorAntigo * 0.15);

            // Forma ELEGANTE (usado no mercado)
            double valorReajustado = valorAntigo * 1.15;

            Console.WriteLine("\n\nNovo pedágio com 15% de ajuste aplicado: " +
                $"{valorReajustado.ToString("C", formatarBrasil)}\n\n");
        }
    }
}