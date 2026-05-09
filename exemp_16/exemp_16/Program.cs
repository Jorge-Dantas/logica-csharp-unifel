//Exemplo 16: Sistema de Logística (Cálculo de Prazos)
//Tópicos: DateTime, TimeSpan e formatação.

using System.Globalization;

namespace exemp_16
{
    public class Program
    {
        static void Main(string[] args)
        {
            CultureInfo br = new CultureInfo("pt-BR");
            
            // 
            DateTime dataSaida = DateTime.Now;

            DateTime dataEntregaPrevista = dataSaida.AddDays(5).AddHours(8);

            //
            TimeSpan duracaoViagem = dataEntregaPrevista - dataSaida;

            Console.WriteLine($"\n Carga liberada em: {dataSaida.ToString("dd/MM/yyyy HH:mm:ss")} \n");

            // "D" é um formatador para datas LONGAS
            Console.WriteLine($" Previsão de chegada: {dataEntregaPrevista.ToString("D",br)} \n");

            Console.WriteLine($" Tempo total estimado: {duracaoViagem.Days} dias e {duracaoViagem.Hours} horas! \n");
            
            bool atrasado = DateTime.Now > dataEntregaPrevista; // A carga está em atraso??

            string status = atrasado ? " CRÍTICO: a carga está ATRASADA! \n" : " OK: Entrega dentro do prazo! \n";
            Console.WriteLine($" STATUS DA CARGA: {status} \n");

        }
    }
}
