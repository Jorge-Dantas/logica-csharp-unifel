// Formas de criar um ARRAY (cadeia)

//1. Apenas reserva o espaço (Vazio):
// -> Cria 4 gavetas esperando texto.
string[] zonas = new string[4]; 

//2. Cria e já preenche (Inicialização):
string[] zonas1 = new string[4] { "Norte", "Sul", "Leste", " Zona sem nome"};

//3. Sintaxe Curta(Indireta/Implícita):
// -> O C# conta o tamanho por você.
string[] zonas2 = { "Norte", "Sul", "Leste", "Zona sem nome"};









// --- BIDIMENSIONAL (Matriz) ---
// Imagine 2 Currais, cada um com 3 Baias de isolamento.
// [Linhas, Colunas] -> [Curral, Baia]
//int[,] baias = new int[2, 3]; // Cria uma matriz sem informações (vazia)

int[,] baias = { {4,10,20}, {10,50,7} };


//baias[0, 1] = 5; 
//baias[1, 2] = 8;

// DESAFIO LÓGICO: Qual o índice da ÚLTIMA baia do ÚLTIMO curral?
// linha = 2 [0,1]
// coluna = 3 [0,1,2]

// [1,2]


// DICA SÊNIOR: Para "remover" um dado da matriz, resetamos o valor:
baias[1, 2] = 0;

// PERCORRENDO (Loop Aninhado):
// .GetLength(0) pega as linhas | .GetLength(1) pega as colunas
for (int linha = 0; linha < baias.GetLength(0); linha++)
{
    for (int coluna = 0; coluna < baias.GetLength(1); coluna++)
    {
        Console.WriteLine($"No Curral {linha}, Baia {coluna} existem: {baias[linha, coluna]} animais. \n");
    }
}


Console.WriteLine("\n\n");


//string[] zonas = new string[4];
//int[,] baias = new int[2,3];


//SINTAXE DE CRIAÇÃO:
//Dictionary<k, v> meuDicionario = new Dictionary<k, v>();

// k -> key (chave)
// v -> valor (valor)

// Instanciando uma variável "Dict" e inicializando
Dictionary<int, string> bois = new Dictionary<int, string>() {
    {101, "Nelore" },
    {102, "Wagyu" },
    {103, "Angus"}
};

// Casos em que você vai criar chaves(k) e valores(v) de outros tipos:
//Dictionary<string, int> estoque;
//Dictionary<int, double> precos;
//Dictionary<string, bool> usuariosAtivos;
//Dictionary<Guid, Pessoa> clientes; //POO


// Mais um exemplo mais próximo da realidade (produtos de um mercado)
Dictionary<string,double> produtos = new Dictionary<string, double>() {
    { "Arroz", 13.99},
    { "Feijão", 9.99},
    { "Picanha Angus", 109.99}
};

