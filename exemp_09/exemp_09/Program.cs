//Simulador de Folha de Pagamento de Motoristas (exemp_08)
// Faça um programa que calcule o salário diário de um motorista,
// considerando o pagamento de horas extras.

// Regras de Negócio: Receba o total de horas trabalhadas no dia
// e o valor da hora normal de contrato.

//Cálculo (Lógica de Escopo): A jornada base é de 8 horas.
//Até 8 horas, o cálculo é simples: Horas x ValorHora.
//Se as horas excederem 8, o excedente deve ser pago como hora extra,
//que vale o valor normal mais 50% de bônus

//Saída de Dados: Exiba o relatório final contendo o total de horas
//(com 2 casas decimais) e o salário bruto final formatado em R$.

namespace exemp_09 {
    public class Exemp_09 {

        static void Main(String[] args) {

            Console.Write("\n Quantas horas o motorista trabalhou? ");
            double totalHoras = double.Parse(Console.ReadLine()!);

            Console.Write("\n Quanto é a hora do trabalhador (hora normal)? ");
            double valorHoraNormal = double.Parse(Console.ReadLine()!);

            double salarioFinal = 0;

            if (totalHoras <= 8)
            {
                salarioFinal = totalHoras * valorHoraNormal; // Só até 8 horas normais
                Console.Write($"\n O trabalhador trabalhou {totalHoras} horas. Vai receber: R$ {salarioFinal:F2} \n\n");
                //return;
            }
            else {
                // Boa prática: isolar os códigos de cálculo
                double horasExtras = totalHoras - 8; // Quantas horas extras o trabalhador tem a receber!
                double valorHoraExtra = valorHoraNormal * 1.5; // Forma elegante de calcular porcentagem
                //double valorHoraExtra = valorHoraNormal + (valorHoraNormal * 0.5); -> Forma deselegante

                double ganhoNormal = valorHoraNormal * 8; // -> Das 8hs normais, ele tem quanto a ganhar??
                double ganhoExtra = horasExtras * valorHoraExtra; // -> Das hs extras, quanto ele tem a receber?

                salarioFinal = ganhoNormal + ganhoExtra; // Valor total das horas normais + horas extras!
                Console.Write($"\n O trabalhador trabalhou {totalHoras} horas. Vai receber: R$ {salarioFinal:F2} \n\n");

            }

        }

    }
}