using System.Globalization;

namespace exemp_14
{
    public class Program
    {
        static void Main(string[] args) {

            // 1. EXEMPLO DE USO DE TRYPARSE PARA VALIDAR SE
            // a. UM NÚMERO FOI DIGITADO PELO USUÁRIO
            // b. SE O NÚMERO TÁ DENTRO DE UMA FAIXA QUE VOCÊ QUEIRA EXIGIR
            // c. OU SE O USUÁRIO ENVIOU UM NULO, OU STRING VAZIA OU TEXTO INVÁLIDO

            Console.Write("Digite seu nome: ");
            string nome = Console.ReadLine()!;

            Console.Write("Digite sua idade: ");
            string idade = Console.ReadLine()!;

            // SINTAXE: TryParse(string, out algum tipo)
            if (int.TryParse(idade, out int idadeConvertida) &&
                idadeConvertida >= 18 && idadeConvertida < 65) {

                Console.WriteLine($"\n {nome}, Você é uma pessoa adulta e não idosa. \n");
            }
            else {
                Console.WriteLine($"\n {nome}, Você não digitou uma idade" +
                    " válida ou você é menor de idade ou idoso. \n\n");
            }

        }
    }
}