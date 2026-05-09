//Exemplo 15: Validação de cadastro unificado
//Tópicos: manipulação de strings, Null Safety e TryParse

using System.Globalization;

namespace exemp_15
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.Write("\n Digite seu nome completo: ");
            string nomeInput = Console.ReadLine()!; // Se "" ou "      JORGE DANTAS     "
            
            Console.WriteLine($" Tamanho do seu nome (input): {nomeInput.Length} \n");

            // Validação de entrada da string
            string nomeValidado = string.IsNullOrEmpty(nomeInput) ? "Convidado" : nomeInput.Trim();

            // "" -> nomeValidado: Convidado

            Console.Write("Digite sua idade: ");
            string idadeInput = Console.ReadLine()!; // Se o cara digitar 18, entra "18"

            if (int.TryParse(idadeInput, out int idadeConvertida)) {
                Console.Write($"\n REGISTRO: {nomeValidado} \n");
                Console.WriteLine($"\n Tamanho do seu nome (validado): {nomeValidado.Length} \n");
                Console.WriteLine($"\n IDADE: {idadeConvertida} \n");
            }
            else {
                Console.Write($"\n REGISTRO: {nomeValidado} \n");
                Console.WriteLine($"\n [ERRO] - Você digitou: {idadeInput}");
                Console.WriteLine("\n ATENÇÃO: Idade inválida digitada ou você digitou um valor não inteiro!! \n");
            }

        }
    }
}
