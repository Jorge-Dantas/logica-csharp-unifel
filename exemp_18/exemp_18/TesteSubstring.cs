// Testando Substring(5,2) na string "UNIFEL_2026"

namespace exemp_18
{
    internal class TesteSubstring
    {
        public static void Executar()
        {
            Console.WriteLine(" -----------------------------");
            string texto = "UNIFEL_2026";

            Console.WriteLine($"Texto original: {texto}");
            Console.WriteLine();

            string resultado = texto.Substring(5, 2);

            Console.WriteLine("Executando:");
            Console.WriteLine("texto.Substring(5, 2)");
            Console.WriteLine();

            Console.WriteLine($"Resultado: {resultado}");
            Console.WriteLine();

            Console.WriteLine("Explicação:");
            Console.WriteLine("Começa no índice 5 e pega os próximos 2 caracteres (incluindo ele).");
            Console.WriteLine($"Índice 5 = {texto[5]}");
            Console.WriteLine($"Índice 6 = {texto[6]}");
            Console.WriteLine("\n -----------------------------");
        }
    }
}