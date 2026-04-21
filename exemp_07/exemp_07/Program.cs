//Desafio 04: Inteligência em Balança Rodoviária (exemp_07)
//Faça um programa que simule a lógica de uma balança inteligente em uma rodovia,
// considerando a margem de tolerância legal.

//Regras de Negócio: O sistema deve receber o peso atual da carga (kg) e
// o limite de peso permitido para aquela via.

//Cálculo de Tolerância: Calcule o limite crítico somando 5% ao limite permitido.

//Saída de Dados (Lógica):

//Se o peso for menor ou igual ao limite: Exiba "Peso dentro do limite permitido".
//Se o peso for maior que o limite, mas menor ou igual à tolerância (5%): Exiba "ADVERTÊNCIA: Peso acima do limite, mas dentro da tolerância".
//Se o peso for maior que a tolerância: Exiba "BLOQUEADO: Excesso de peso detectado! Realize o transbordo".

using System.Runtime.Intrinsics.X86;

namespace exemp_07 {
    public class Program { 
        public static void Main(string[] args) {

            // ENTRADA: pesoAtual, limitePermitido
            Console.Write("Digite o peso da carga (KG): ");
            double pesoAtual = double.Parse(Console.ReadLine()!);

            Console.Write("Digite limite de peso da via (KG): ");
            double limiteDaVia = double.Parse(Console.ReadLine()!);


            // PROCESSAMENTO
            double limiteDeTolerancia = limiteDaVia * 1.05; // Somando 5$ em cima do limite da via.

            // SAÍDA
            // 1. "Peso dentro do limite permitido"
            // 2. "Advertência"
            // 3. "Bloqueado"

            // OPERADORES QUE O IF SUPORTA NO C#
            // ==, >, <, !=, >=, <=
            if (pesoAtual <= limiteDaVia)
            {
                Console.Write("\n Peso dentro do limite permitido\n\n");
            }
            else if (pesoAtual <= limiteDeTolerancia)
            {
                Console.Write("\n ADVERTÊNCIA: Peso acima do limite, mas dentro da tolerância\n\n");
            }
            else {
                Console.Write("\n BLOQUEADO: Excesso de peso detectado! Realize o transbordo\n\n");
            }


            // No C#: if (1) gera erro de compilação.
            // Você é obrigado a comparar: if (1 == 1).
            //int num = 1;
            //if (num) {
            //    // Seu código aqui...
            //}

            // Operadores Lógicos: O if Multicondicional
            // Você pode testar várias condições em uma única linha usando a lógica de portas.

            // E (AND) (&&) = CONJUNÇÃO: É verdadeiro SE TODAS condições forem TRUE.
            // E = TODAS TEM QUE SER VERDADE PARA SER VERDADEIRO.

            // OU (OR) (||) = DISJUNÇÃO: É falso SE TODAS condições forem FALSE.
            // OU = BASTA QUE UMA CONDIÇÃO SEJA VERDADE PARA SER VERDADEIRO.

            // NÃO (NOT) (!) = NEGAÇÃO: INVERTE o valor lógico da expressão.
            // NÃO = NÃO É MUITO USADO PARA TESTAR SE ALGO NÃO ACONTECEU.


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

        }
    }
}