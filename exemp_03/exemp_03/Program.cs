// PRÁTICA DE DECOMPOSIÇÃO: Sistema de Multas por Excesso de Velocidade!
// SE A VELOCIDADE FOR MAIOR QUE O LIMITE (usuário vai digitar), É MULTADO.

//1. Qual foi a velocidade do carro?
//2. Qual é o limite da via?
//3. O veículo ultrassou o limite? = Qual a diferença entre o limite e velocidade do carro??
//4. Se a velocidade ultrapassa o limite, multo. Se não, não multo.



// PLANEJA EVITA RETRABALHO!!!

//  ALGORMITO:
//1. RECEBER VELOCIDADE CARRO
//2. RECEBER O LIMITE DA VIA
//3. SE VELOCIDADE <= LIMITE, ENTÃO NÃO TEM MULTA!
//4. SE NÃO, CALCULO A DIFERENÇA E APLICO A MULTA!

using System;
using System.Data;

namespace exemp_03 {
    public class Program
    {
        public static void Main(string[] args)
        {
            // ENTRADA DE DADOS
            Console.WriteLine("\n\tDigite a velocidade do carro: ");
            double velocidadeCarro = double.Parse(Console.ReadLine()!);

            Console.WriteLine("\n\tDigite o limite da via: ");
            double limiteVia = double.Parse(Console.ReadLine()!);


            // Qual o motivo de Console.ReadLine() está grifado?
            // O compilador está te avisando: "você pode estar passando
            // algo vazio (null) sem perceber." E o método Parse() NÃO ACEITA NULL!
            // Ou seja, se o user der enter sem nada, se a entrada for fechada, se o
            // stream de input acabar por qualquer motivo ou se rolar um erro de leitura,
            // teremos um erro ArgumentNullException.

            // Isso vem do Nullable Reference Types (C# moderno); que serve para:

            // 1. Evitar NullReferenceException (o famoso "null" que dá erro no programa)
            // 2. Tornar o código mais seguro, forçando o dev a lidar com a possibilidade de null.
            // 3. Alertar o dev antes do app rodar.

            // COMO RESOLVER? Tem 3 formas principais, mas a RECOMENDADA (mais profissional) é:
            // a. Permitir NULL e tratar este caso.
            // Ex: string? entrada = Console.ReadLine();

            //double? velocidadeCarro = null;

            //if (velocidadeCarro != null)
            //{
            //    velocidadeCarro = double.Parse(Console.ReadLine());
            //}

            // b. Você pode usar coalescência nula para garantir (para o compilador) que não será null:
            // double velocidadeCarro = double.Parse(Console.ReadLine()!);

            //c. Você pode usar TryParse com out para tratar de
            // forma profissional o null, a entrada inválida e o erro de parse (tudo de uma vez).
            // Fica para o futuro.

            // E por qual motivo as duas variáveis estão grifadas embaixo também?
            // O compilador tá gritando: "Vc declarou e não usou estas variáveis para nada!". Um uso:
            
            // Concatenação (modo velho)!!
            Console.WriteLine("A velocidade é: " + velocidadeCarro);

            // Interpolação de String (MODERNOOO)!!
            Console.WriteLine($"O limite da via é: {limiteVia} \n\n");


            // PROCESSAMENTO
            //COMPARAR LIMITE COM VELOCIDADE
            if (velocidadeCarro > limiteVia)
            {
                double excessoVelocidade = velocidadeCarro - limiteVia; // Minha Lógica tá aqui!!

                //SAÍDA
                Console.WriteLine($"MULTADO!! Você passou {excessoVelocidade} KM do limite de velocidade da via!!\n\n");
            }
            else {
                Console.WriteLine($"Sua velocidade foi de: {velocidadeCarro} . Siga com segurança!!\n\n");
            }

        }
    }
}


// AULA DE IF (IMPORTANTE)

//int tempCarga = 0;
//// Expressão booleana: É uma verificação que SEMPRE RETORNA verdadeiro ou false (true/false).
//if (tempCarga < 0) {
//    Console.WriteLine("Carga tá congelada!!!");
//}
//else if (tempCarga < 19) {
//    Console.WriteLine("Carga tá em resfriada!!");
//}
//else {
//    Console.WriteLine("Carga tá aquecida!!");
//}



//if (condicao1) {
//    //código aqui
//}
//else if (condicao2) {
//    //código aqui
//}
//else if (condicao3) {
//    //código aqui
//}
//else {
//    //código aqui
//}




//// Curto-circuido do if...
// Se a intenção do deste if era imprimir algo caso idade fosse maior que 36, isso nunca iria acontecer!
//int idade = 37;
//if (idade > 0) {
//    Console.WriteLine("Idade é positiva!!");
//}
//else if (idade > 36) {
//    Console.WriteLine("Você tem pelo menos 37 anos!!");
//}
