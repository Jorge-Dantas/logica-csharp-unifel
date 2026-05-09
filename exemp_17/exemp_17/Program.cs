//Exemp 17 O "Super Desafio" de Manipulação
//Este exemplo simula o processamento de uma etiqueta de logística antiga para o padrão novo.

namespace exemp_17
{
    public class Program
    {
        static void Main(string[] args)
        {
            //CultureInfo br = new CultureInfo("pt-BR");
            string etiquetaBruta = "   ID#9978-LOGISTICA-NORDESTE   ";
            DateTime? dataUltimaRevisao = null; // Nulabble: PODE SER NULO.

            // Higieniza string e extrai substring (ID puro)
            string etiqueHigienizada = etiquetaBruta.Trim(); // "ID#9978-LOGISTICA-NORDESTE"
            string idPuro = etiqueHigienizada.Substring(3,4); // "9978"

            // Alterando uma string
            string etiquetaCategoria = etiqueHigienizada.Replace("-LOGISTICA-", "_LOG_"); //"ID#9978_LOG_NORDESTE"

            // Se a categoria é logística (busca com Contains)
            bool eLogistica = etiqueHigienizada.Contains("LOG"); 
            
            // Se a etiqueta é internacional (etiqueHigienizada começa com INT). => False
            bool eInternacional = etiqueHigienizada.StartsWith("INT");

            // Data da última revisão é nula? Então coloque o agora (coalescência nula)
            DateTime dataProcessamento = dataUltimaRevisao ?? DateTime.Now;

            DateTime validadeEtiqueta = dataProcessamento.AddMonths(6); //Add 6 meses
            TimeSpan diasParaVencimento = validadeEtiqueta - DateTime.Today;

            // Relatório final
            Console.WriteLine($"ID Expedição: {idPuro}");
            Console.WriteLine($"Etiqueta formatada: {etiquetaCategoria}");
            Console.WriteLine($"Expedição Logística? {eLogistica}");
            Console.WriteLine($"Data base da expedição: {dataProcessamento.ToString("dd/MM/yyyy")}");
            Console.WriteLine($"Esta expedição vence em: {validadeEtiqueta:dd/MM/yyyy}" +
                $" \n(Faltam {diasParaVencimento.Days} dias)");

        }
    }
}

// string.IsNullOrEmpty() => Verifica se a string é nula ou vazia ("").
// string.IsNullOrWhiteSpace() => Se a string é nula, vazia ou se tem apenas espaços em branco dentro.
