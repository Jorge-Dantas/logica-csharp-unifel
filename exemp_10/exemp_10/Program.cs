// Central de Inteligência Logística
//Faça um programa que funcione como um painel de controle para um gestor de frota.
//O programa deve exibir um menu inicial e realizar cálculos baseados na escolha do usuário.

//Regras de Negócio: O programa deve exibir o seguinte menu:
//1 - Calcular Autonomia Crítica
//2 - Simular Pedágio com Desconto de Frota
//3 - Sair

//Lógica das Opções:
//Se escolher 1(Autonomia): Receba a capacidade do tanque (L) e o consumo médio (km/L).
//Calcule a Autonomia Total (capacidade * consumo).
//Regra Composta: Se a autonomia for menor que 200km, exiba "PERIGO: Rota impraticável! Abastecimento obrigatório".

//Se estiver entre 200km e 600km, exiba "ATENÇÃO: Rota de médio risco".
//Se for maior que 600km, exiba "SEGURO: Autonomia está excelente".


//Se escolher 2 (Pedágio): Receba o valor base do pedágio e a quantidade de eixos do caminhão.
//Calcule o Custo Bruto (valor base * quantidade de eixos).
//Regra de Desconto: Se o Custo Bruto for maior que R$ 150,00, aplique 10 % de desconto.
//Caso contrário, não há desconto.
//Exiba o valor final que será debitado da Tag de pedágio.


//Se escolher 3: Exiba "Saindo do sistema...".
//Caso digite qualquer outro número ou letra: Exiba "Opção Inválida!".

using System.Globalization;

namespace exemp_10
{
    public class Program
    {

        static void Main(String[] args)
        {
            CultureInfo br = new CultureInfo("pt-BR");

            //MENU (1º menu do curso)
            Console.WriteLine("\n\n ==== PAINEL DE CONTROLE LOGÍSTICO ====");
            Console.WriteLine(" 1 - Calcular Autonomia Crítica");
            Console.WriteLine(" 2 - Simular Pedágio com Desconto de Frota");
            Console.WriteLine(" 3 - Sair");
            Console.Write(" Digite uma opção: ");
            int opcao = int.Parse(Console.ReadLine()!);

            // OPÇÃO 1
            if (opcao == 1)
            {
                Console.Write(" Qual a capacidade do tanque (L)? ");
                double capacidadeTanque = double.Parse(Console.ReadLine()!);

                Console.Write(" Qual foi o consumo médio (Km/L)? ");
                double consumoMedio = double.Parse(Console.ReadLine()!);

                double autonomia = capacidadeTanque * consumoMedio;  // Autonomia total


                if (autonomia < 200)
                {
                    Console.Write(" PERIGO: Rota impraticável! Abastecimento obrigatório! \n\n");
                }
                else if (autonomia <= 600)
                {
                    // SÓ PARA DIDÁTICA: Comparações em uma dada faixa de valor:
                    // autonomia >= 200 && autonomia <= 600
                    Console.Write(" ATENÇÃO: Rota de médio risco! \n\n");
                }
                else
                {
                    Console.Write(" SEGURO: Autonomia está excelente! \n\n");
                }


            }


            // OPÇÃO 2
            else if (opcao == 2)
            {
                Console.Write(" Qual o valor base do pedágio? ");
                double valorBase = double.Parse(Console.ReadLine()!);

                Console.Write(" Qual a quantidade de eixos do caminhão? ");
                double qtdEixos = double.Parse(Console.ReadLine()!);

                double custoBruto = valorBase * qtdEixos;  // Custo Bruno
                double valorFinal = 0;

                if (custoBruto > 150)
                {
                    valorFinal = custoBruto * 0.90; // 10% de desconto
                    Console.Write($"\n Desconto de 10% aplicado! \nValor final é: {valorFinal.ToString("C", br)} \n\n"); //Currency = MOEDA
                }
                else
                {
                    valorFinal = custoBruto;
                    Console.Write($"\n Sem desconto a aplicar. \nValor final é: {valorFinal.ToString("C", br)} \n\n");
                }

            }


            // OPÇÃO 3
            else if (opcao == 3) {
                // SAIR
                Console.Write("\n Saindo do sistema... \n\n");
            }

            else {
                Console.Write("\n Opção Inválida! \n\n");
            }

        } // Fim do Main 

    } // Fim da Classe Program

} // Fim do namespace

