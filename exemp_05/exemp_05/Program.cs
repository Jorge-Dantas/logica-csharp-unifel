//Desafio 02: Monitor de Eficiência da Frota (exemp_05)
//Faça um programa que monitore o consumo de combustível dos caminhões da frota para
//identificar possíveis falhas mecânicas.
//Regras de Negócio: Solicite ao usuário a distância total percorrida (km) e
//a quantidade de litros de combustível utilizados.
//Cálculo: Calcule a média de consumo.
//Saída de Dados: Exiba a média com apenas uma casa decimal (ex: 3,5 km / L).
//Condição Especial: Se a média for menor que 3.0 km/L, o programa deve emitir a recomendação:
//Sugestão: Encaminhar veículo para revisão (Consumo excessivo).


//ENTRADAS:
// DIST. TOTAL(KM)
// COMB. USADO (L)

// PROCESSAMENTO:
// MEDIA = (VALOR1 + VALOR2 + VALOR3) / 3

// SAÍDA:
// Média.
// SE MEDIA < 3.0KM/L => "Encaminhar veículo para revisão (Consumo excessivo)"


namespace exemp_05 {
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.Write($"\n Digite a distância percorrida (KM): ");
            double distanciaKm = double.Parse(Console.ReadLine()!);

            Console.Write($"\nQuanto de combustível foi usado (L)? ");
            double gastoLitros = double.Parse(Console.ReadLine()!);

            double mediaConsumo = distanciaKm / gastoLitros; //RN: média de consumo.

            Console.WriteLine($" Média de consumo: {mediaConsumo:F1} KM/L\n"); //F! => Formate com uma casa decimal!!

            if (mediaConsumo < 3) {
                Console.WriteLine("Encaminhar veículo para revisão (Consumo excessivo)!! \n\n");
            }

        }
    }
}