//Console.WriteLine("Hello, World!");
// System = namespace que contém a classe Console e várias outras usadas no C#

namespace exemp_01
{
    class Program
    {
        static void Main(String[] Args)
        {
            Console.WriteLine("\n Olá mundo. Meu primeiro app em C# (UNIFEL 2026.3)! \n");
        }
    }

}



////A. Definite Assignment (Atribuição Definitiva evita lixo de memória)
////B. Boa prática de programação 

//int idade = 30;
//Console.WriteLine("A idade do cara é: " + idade);

//// DECLARANDO OUTROS TIPOS:
//// TIPOS DE VALOR (Moram na Stack)
//sbyte escala = -10;              // 1 byte
//byte nivelEnergia = 255;         // 1 byte
//short estoqueMinimo = 30000;     // 2 bytes
//int populacaoCidade = 2000000000;   // 4 bytes
//long estrelasGalaxia = 1000000000000L; // 8 bytes (Sufixo L obrigatório)

//float aceleracao = 9.8f;         // 4 bytes (Sufixo f obrigatório)
//double latitude = -23.5505;      // 8 bytes (Padrão para decimais)
//decimal saldoBancario = 1500.50m; // 16 bytes (Sufixo m obrigatório para dinheiro)

//bool estaLigado = true;          // 1 byte
//char letra = '4';              // 2 bytes (Aspas simples '')
//// letra + 1; GERA ERRO DE COMPILAÇÃO (LETRA + NÚMERO)


//// TIPOS DE REFERÊNCIA (Texto no Heap, Endereço na Stack)
//string nomeCurso = "Lógica C# UNIFEL"; // Aspas duplas ""


// REGRA DO NULL (nulo): No C# MODERNO (8.0+),
// tipos de valor NÃO PODEM SER NULOS, a menos que sejam declarados como "Nullable"
// (ex: int? idade = null;).
// Tipos de referência (como string) podem ser nulos por padrão,
// mas é recomendado usar "string?" para indicar que a variável pode ser nula,
// e "string" para indicar que não deve ser nula.

// TIPOS PRIMITIVOS (COMO INT, FLOAT, BOOL) NÃO ACEITAM NULL POR PADRÃO
// PARA EVITAR ERROS DE EXECUÇÃO (EX: NULLREFERENCEEXCEPTION).



// Para tornar um campo possivelmente nulo, usamos NULLABLE TYPES:
// Operador: ?
//int? cartaoFidelidade = null; //Agora aceita nulo!!
// = RECEBE
//== IGUAL A
//Console.WriteLine((0.1 + 0.2) == 0.3); // FALSE

//float a = 5; float b = 2;
//Console.WriteLine(a / b); // Se as var forem float = 2,5; e se as forem int = 2;

//string nome = "Jorge";
//Console.WriteLine("\n\n\nMeu nome é: " + nome);

//nome = "Jeniffer UNIFEL";
//Console.WriteLine("\n\n\n AGORA MEU NOME É: " + nome);


//ESTATICAMENTE TIPADA -> O tipo da variável (ou qualquer outra coisa) é verificado
// em tempo de COMPILAÇÃO!!
//int numero = "texto"; //Isso gera erro de compilação, pois "texto" não é um número inteiro. O C# é uma linguagem estaticamente tipada, o que significa que o tipo de cada variável deve ser conhecido e consistente durante a compilação.

//FORTEMENTE TIPADA -> O tipo da variável é fixo e não pode ser alterado depois de declarado.
//int x = 0;

//x + "algum texto"; //Isso gera erro de compilação, pois "X" não foi declarado como uma variável ou tipo válido. O C# é uma linguagem fortemente tipada, o que significa que todas as variáveis e expressões devem ter um tipo definido e consistente.

