
// exemp_08: SIMULADOR DE DESPACHO DE CARGA

using System.Globalization;

namespace exemp_08 {
    public class Program {
        public static void Main(string[] args) {
            
            CultureInfo br = new CultureInfo("pt-BR");

            Console.WriteLine("=== SISTEMA DE LIBERAÇÃO DE CARGA PERIGOSA ===\n\n ");

            // ENTRADAS DE DADOS
            Console.Write("Peso total do veículo (kg): ");
            double peso = double.Parse(Console.ReadLine()!, br);

            Console.Write("O motorista tem curso MOPP? (s/n): ");
            bool temMopp = Console.ReadLine()!.ToLower() == "s"; //S ou s = true.

            Console.Write("O veículo passou na inspeção técnica? (s/n): ");
            bool passouNaInspecao = Console.ReadLine()!.ToLower() == "s";

            // PROCESSAMENTOOO + SAÍDAAA
            // GUARD CLAUSES
            if (!passouNaInspecao)
            {
                Console.WriteLine("\n\nBLOQUEADO: Veículo reprovado na inspeção técnica.");
                return; // Isso aqui acaba o dif e o bloco do Main imediatamente
            }


            Console.Write("O motorista está em jornada de descanso obrigatória? (s/n): ");
            bool estaDescancando = Console.ReadLine()!.ToLower() == "s";          
            
            if (estaDescancando)
            {
                Console.WriteLine("\n\nBLOQUEADO: Motorista deve cumprir o tempo de descanso.");
                return;
            }

            // CURTO-CIRCUITO (Atenção)!!
            if ( (peso <= 15000 || peso <= 15750) && temMopp)
            {
                Console.WriteLine("\n\nAUTORIZADO: Despacho aprovado! \n");

                if (peso > 15000)
                {
                    Console.WriteLine("\n\nOBSERVAÇÃO: Liberado sob margem de 5% \n");
                }

            }
            else {
                // Se entrou aqui, é pq o peso EXCEDEU os 5% das 15 toneladas (ou não tem Mopp)
                Console.WriteLine("\n\n DESPACHO NEGADO!!! \n");

                if (!temMopp)
                    Console.WriteLine("MOTIVO: Motorista não tem MOPP!!! \n");

                if (peso > 15750)
                    Console.WriteLine("MOTIVO: Peso da carga excedeu a tolerância de 5%!!! \n");
            }

            Console.WriteLine("\n Processamento de carga finalizado!!\n\n");

        }
    }
}





// No C#: if (1) gera erro de compilação.
// Você é obrigado a comparar: if (1 == 1).
//int num = 1;
//if (num) {
//    // Seu código aqui...
//}

// Operadores Lógicos: O if Multicondicional
// Você pode testar várias condições em uma única linha usando a lógica de portas.

// NÃO (NOT) (!) = NEGAÇÃO: INVERTE o valor lógico da expressão.
// NÃO = NÃO É MUITO USADO PARA TESTAR SE ALGO NÃO ACONTECEU.

// E (AND) (&&) = CONJUNÇÃO: É verdadeiro SE TODAS condições forem TRUE.
// E = TODAS TEM QUE SER VERDADE PARA SER VERDADEIRO.

// OU (OR) (||) = DISJUNÇÃO: É falso SE TODAS condições forem FALSE.
// OU = BASTA QUE UMA CONDIÇÃO SEJA VERDADE PARA SER VERDADEIRO.




//Aninhamento de if (um if dentro de outro)
//if (condicao1) {

//    if (condicao2)
//    {
//        // Isso é totalmente permitido na programação!!
//    }

//}



// Ordem de Precedência
// 1º NÃO (!) 
// 2º E (&&)
// 3º OU (||)

// Assim como na matemática, podemos forçar uma ordem a partir dos parênteses.
// 1 + 2 + 3 * 7 = 24
// (1 + 2 + 3) * 7 = 42

// Ex: Autorizar um de menor (com autorização dos pais) a entrar num show, OU
// Um de maior que entra direto!
// temAutorizacao = true;
// int idade = 17;
// passouDeAno = false;
// if( (idade > 18 || temAutorizacao) && !passouDeAno){
// Console.WriteLine("Entrada autorizada. Pode entrar!!");
// }

// Guard Clauses -> Cláusula de "guarda" (segurança)
// Teste o erro antes (no início do if), e bote a parte principal solta no else!
//int senhaDigita = 1234566;
//int senhaNoBancoDeDados = 1234566;

//if (senhaDigita != senhaNoBancoDeDados)
//{
//    Console.WriteLine("ERRO: SENHA ERRADA!!!");
//}
//else {
//    Console.WriteLine("Senha correta. Acesso permitido ao sistema!!");
//}


// RESUMO:
// Use && quando precisar que TUDO seja verdade.
// Use || quando QUALQUER verdade servir.
// Use ! para inverter a lógica.
