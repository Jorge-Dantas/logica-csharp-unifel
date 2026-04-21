// Faça um programa que simule o motor de processamento de uma conta bancária digital.
// O sistema deve gerenciar o saldo do cliente através de métodos especializados
// que garantam a integridade dos dados.
//Entradas: O usuário deve informar o Saldo Inicial da conta.

//Métodos Obrigatórios: AplicarTaxa(saldo): Deve descontar R$ 10,00 fixos do saldo.
//OBS: O saldo original precisa ser alterado na memória, use a ferramenta apropriada.

//GerarProtocolo(protocolo): Deve gerar um número de protocolo aleatório (entre 1 e 100.000).
//Use a ferramenta apropriada para devolver esse valor ao programa principal.

//ExibirSaldo(saldo): Deve imprimir o saldo formatado como moeda (R$).
//Use a ferramenta que garante que esse método seja apenas para leitura e
//não altere o valor original por acidente.
// SAÍDA: Exiba o número do protocolo gerado. Exiba o saldo final após a aplicação da taxa.

using System.Globalization;

namespace exemp_12
{
    public class Program
    {
        
        static void Main(String[] args)
        {
            CultureInfo br = new CultureInfo("pt-BR");
            int protocolo = 0;

            Console.WriteLine("=== UNIFEL BANK - PROCESSAMENTO DE TAXAS ===");

            Console.Write(" Digite o saldo (R$): ");
            double saldo = double.Parse(Console.ReadLine()!);

            AplicarTaxa(ref saldo);

            GerarProtocolo(out protocolo);

            ExibirSaldo(protocolo, in saldo);

        }

        static void AplicarTaxa(ref double saldoAtual) {
            const double TAXA = 10.00; // CONSTANTE (valor jamais muda)
            //saldoAtual = saldoAtual - TAXA; // A linha abaixo faz o mesmo desta linha
            saldoAtual -= TAXA;
        }

        static void GerarProtocolo(out int prot) {
            prot = new Random().Next(0, 100001); // 0 a 100.000
        }

        static void ExibirSaldo(int numeroProtocolo, in double saldoFinal) {

            string saudeFinanceira = saldoFinal >= 0 ? "POSITIVA" : "NEGATIVA"; // Operador TERNÁRIO

            Console.WriteLine("\n-------------------------------------------");
            Console.WriteLine($" Protocolo: {numeroProtocolo}");
            Console.WriteLine($" Saldo Atualizado: {saldoFinal.ToString("C", new CultureInfo("pt-BR"))}"); //C = Currency!!
            Console.WriteLine($" Saúde da Conta: {saudeFinanceira}");
            Console.WriteLine("-------------------------------------------\n\n");
            //saldoFinal = 150; // Isso aqui gera ERRO DE COMPILAÇÃO (por conta do operador in)
        }


    }
}