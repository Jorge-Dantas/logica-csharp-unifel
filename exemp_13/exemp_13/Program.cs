////01.Triagem de Segurança em Usina

////Problema: Uma usina exige três requisitos simultâneos para entrada em
////uma área de alta radiação.

////Entrada: Uma credencial ativa (bool), um nível de acesso (int) e o
////tempo de exposição atual em minutos (int).

////Regra de Negócio: O acesso só é permitido se a credencial estiver
////ativa E o nível de acesso for maior ou igual a 5.
////Além disso, o acesso é terminantemente proibido
////se o tempo de exposição for maior que 100 minutos.

////Tarefa: Implemente um método que receba esses dados.
////Utilize uma expressão lógica com operadores para validar a entrada.

////Saída: Exiba "ACESSO AUTORIZADO" (em caso de True) ou
////"ACESSO NEGADO: VIOLAÇÃO DE SEGURANÇA" (em caso de False).

namespace exemp_13
{
    public class Program
    {
        static void Main(string[] args)
        {

            Console.Write("O usuário tem credencial ativa (s/n) ?? ");
            bool credencialAtiva = Console.ReadLine()!.ToLower() == "s"; // S ou s (TRUE)

            Console.Write("Qual o nível de acesso do usuário ?? ");
            int nivelDeAcesso = int.Parse(Console.ReadLine()!);

            Console.Write("Qual o tempo de exposição (em minutos ?? ");
            int tempoExposicao = int.Parse(Console.ReadLine()!);

            ProcessarAcessoUsina(credencialAtiva, nivelDeAcesso, tempoExposicao);

        }

        static void ProcessarAcessoUsina(bool temCredencial, int nivelAcesso, int tempoExposto)
        {

            // MÉTODO 1 -> Solução com if (sem return)
            //if ((temCredencial && nivelAcesso >= 5) && !(tempoExposto > 100))
            //{
            //    Console.Write("AUTORIZADO! \n");
            //}
            //else {
            //    Console.Write("ACESSO NEGADO! VIOLAÇÃO DE SEGURANÇA! \n");
            //}


            // Como resolver este problema sem o if acima?
            // MÉTODO 2 (SEM RETURN)
            string resultado = ((temCredencial && nivelAcesso >= 5) && !(tempoExposto > 100)) ?
                " AUTORIZADO! \n" : " ACESSO NEGADO! VIOLAÇÃO DE SEGURANÇA! \n";

            Console.Write($"\n RESULTADO: {resultado} \n");
            Console.Write("(Pressione ENTER para terminar o programa)"); // Isso é só para fazer o programa terminar depois de mostrar o resultado!!
            Console.ReadLine();

            // MÉTODO 3 (COM RETURN) -> Exige a mudança de tipo de retorno na assinatura do método!!
            // A lógica de impressão da string iria para o Main!!
            //return (temCredencial && nivelAcesso >= 5) && !(tempoExposto > 100);


            // INTRODUÇÃO A LOOPS (com Foreach)
            //string nome = "Jorge Dantas";
            ////character = caractere
            //Console.Write("\n");
            //foreach (char letra in nome)
            //{
            //    //Console.Write($"\t{letra} "); // \t = tabulação
            //    Console.Write($"  {letra}");
            //}
            //Console.WriteLine("\n");


        } // Fim do main

    }
}

//// OPERADORES LÓGICOS
//// ! (NÃO) -> INVERTE O VALOR LÓGICO (True x False)
//// && (E) -> SÓ É VERDADEIRO QUANDO TODOS SÃO VERDADEIRO (EXCLUSIVO)
// // || (OU) -> SÓ É FALSO QUANDO TOSO SÃO FALSOS (INCLUSIVO)