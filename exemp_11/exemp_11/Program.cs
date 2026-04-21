// Mini-sistema Acadêmico UNIFEL (introdução a métodos) - 15.04.2026
using System.Globalization;
using System.Net.NetworkInformation;

namespace exemp_11{
    public class Program {

        // static garante que todos métodos possam enxergar a variável!
        static int ultimaMatriculaGerada = 0;

        static void Main(string[] args) {

            CultureInfo br = new CultureInfo("pt-BR");

            int matricula = 0; // NÃO INICIALIZAR A VARIÁVEL É UMA MÁ PRÁTICA DE PROGRAMAÇÃO

            ExibirBanner();

            GerarMatricula(out matricula); // out => OBRIGA o método a dar um valor a variável.

            Console.Write($"\n Aluno registrado!! A matrícula é: {matricula:D4}");



            Console.Write("\n Digite a 1ª nota do aluno: ");
            double nota1 = double.Parse(Console.ReadLine()!);

            Console.Write("\n Digite a 2ª nota do aluno: ");
            double nota2 = double.Parse(Console.ReadLine()!);

            Console.Write("\n Digite a 3ª nota do aluno: ");
            double nota3 = double.Parse(Console.ReadLine()!);

            Console.Write("\n Digite a 4ª nota do aluno: ");
            double nota4 = double.Parse(Console.ReadLine()!);


            double media = CalcularMedia(ref nota1, ref nota2, ref nota3, ref nota4);


            //Console.WriteLine($"\nMédia do aluno é: {media:F2} | Status: {VerificarStatusNota(media)}");

            Console.WriteLine("\n CONFERINDO NOTAS (ORIGINAIS DO MAIN): " +
                $"\n Primeira Nota: {nota1} | Segunda Nota: {nota2} " +
                $" Terceira Nota: {nota3} | Quarta Nota: {nota4} \n\n");

            ExibirResultadoFinal(matricula, media);

            

        } // Fim do Main()!!



        static void ExibirBanner() {
            Console.Write("\n ============================ ");
            Console.Write("\n SISTEMA ACADÊMICO UNIFEL 1.0 ");
            Console.Write("\n ============================ \n\n");
        }

        static void GerarMatricula(out int mat) {

            // out => o C# vai obrigar o método GerarMatricula() a inicializar o parâmetro mat.
            // new Random() => Cria um objeto randômico. Next(min,max) sorteia.
            // O 1º é INCLUSIVO (0 pode sair), mas o 2º valor é EXCLUSIVO (9998. 9999 não sai).
            //mat = new Random().Next(0, 9999);

            // Como criar uma matrícula ORDENADA?
            // Criar um contador e iterar sobre ele (variável já criada na Classe)!!

            // Iteração!!
            //ultimaMatriculaGerada = ultimaMatriculaGerada + 1; // Duas Formas profissionais de iteração:
            //// A:
            //ultimaMatriculaGerada += 1;
            // B:
            ultimaMatriculaGerada++; // Iteração mais usada no mercado!

            mat = ultimaMatriculaGerada;
        }


        // ref -> É a ferramenta que permite que variáveis de um método sejam alteradadas dentro
        // de um outro método. Métodos comuns são chamados de Block-bodied.
        static double CalcularMedia(ref double nota1, ref double nota2,
            ref double nota3, ref double nota4) {
            //// Estragando o valor da nota dentro do método
            //nota1 = 0.0; // IMPACTA A VARIÁVEL DO MAIN
            //nota2 = 0.0; // IMPACTA A VARIÁVEL DO MAIN
            //nota3 = 0.0; // IMPACTA A VARIÁVEL DO MAIN
            //nota4 = 0.0; // IMPACTA A VARIÁVEL DO MAIN 
            return (nota1 + nota2 + nota3 + nota4) / 4; // Cálculo da média
        }

        // Arrow Function. => Equivale as chaves {} e o retorno do método (return)
        // Métodos A.F. só funcionam para UMA LINHA. Expression-bodied
        //static double CalcularMedia(double nota1, double nota2,
        //    double nota3, double nota4) => (nota1 + nota2 + nota3 + nota4) / 4;


        // Versão 1.0 do método que expõe a média do aluno
        //static string VerificarStatusNota(double media) {

        //    if (media >= 7)
        //    {
        //        return "APROVADO! \n";
        //    }
        //    else if (media >= 5)
        //    {
        //        return "VOCÊ ESTÁ EM RECUPERAÇÃO! \n";
        //    }
        //    else {
        //        return "REPROVADO DIRETO! \n";
        //    }
            
        //}


        // Versão 2.0 do método que expõe média do aluno ( + matrícula)
        static void ExibirResultadoFinal(int matricula, in double media) {

            //media = 10; // Vai funcionar??? =: NÃO!! (Erro de compilação!!)

            string status = ""; // Para não deixar de inicializar.

            if (media >= 7) {
                status = " APROVADO! \n\n";
                Console.WriteLine($"\n[RELATÓRIO]: \nMatrícula: {matricula}\nMedia: {media:F2}\nStatus:{status}");
            }
            else
            {
                // Operador ternário (condicional ternária)
                status = media >= 5 ? " VOCÊ ESTÁ EM RECUPERAÇÃO!! \n" : " REPROVADO! \n";

                Console.WriteLine($"\n[RELATÓRIO]: \nMatrícula: {matricula}\nMedia: {media:F2}\nStatus:{status}");
            }
        }



    }   // Fim da classe!!

}       // Fim do namespace!!


// ref -> Serve para alterar variáveis de um método DENTRO de outro (usar com cuidado)
// out -> Obriga o método a fabricar um valor para a variável onde ele for usado
// in -> Passa a variável ORIGINAL (como o ref), mas o método que recebe o parâmetro in não pode ALTERAR.
