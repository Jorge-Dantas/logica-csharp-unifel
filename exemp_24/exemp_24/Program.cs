//

//Dictionary<int, double> balanca =  new Dictionary<int, double>();

//balanca.Add(504, 485.2);
////balanca.Add(505, 907.2);
//balanca.Add(506, 507.2);

//// Verificação profissional de chaves existentes no dict!
//if (!balanca.ContainsKey(505))
//{
//    balanca.Add(505, 600.0);
//    Console.Write($"\n REGISTRO SALVO COM SUCESSO: O valor {balanca[505]} foi salvo no registro 505!! ");
//}
//else {
//    Console.Write("\n A etiqueta: 505 já existe no registro !! \n");
//}

//double pesoAtual = balanca[505];
//Console.Write($"\n O peso da balança 505 é: {pesoAtual} \n\n\n"); // O que será impresso? 600!

//// Removendo um item do Dict!
//balanca.Remove(506);

////Console.Write($"\n Imprimindo o item 506 (inexistente): {balanca[506]} \n"); // -> ERRO DE ACESSO A ITEM INEXISTENTE!


//foreach (KeyValuePair<int, double> registro in balanca) {
//    Console.WriteLine($" O gado de etiqueta {registro.Key} pesa {registro.Value} kg!! \n");
//}

// Cada item do Dictionary é transformado em um KeyValuePair.
// Ou seja, o foreach não retorna só o valor — ele retorna um objeto com:
// registro.Key
// registro.Value

// Para cada item do dicionário balanca, ele:
// Pega um par (chave + valor)
// Guarda na variável registro
// Executa o bloco


Console.WriteLine("\n\n ----------------- \n\n");

// LISTAS NO C# (LIST)
Console.WriteLine(" ---------   LISTAS NO C# (LIST)   -------- \n");
// Criação de lista vazia
List<string> nomes = new List<string>();

// Instanciando uma lista e já inicializando valores
List<double> limitesKm = new List<double>() {80.01, 100.01, 60.01};



// -------------------------------------

// Mais um exemplo (Ainda pensando nos bois..)
List<string> animais = new List<string>();

animais.Add("Boi 01"); // Inicialmente: Índice 0
animais.Add("Boi 02"); // Inicialmente: Índice 1
animais.Add("Boi 03"); // Inicialmente: Índice 2
animais.Add("Boi 04"); 
animais.Add("Boi 05"); 
animais.Add("Boi 06"); 
animais.Add("Boi 07"); 
animais.Add("Boi 08"); 
animais.Add("Boi 09");

// ERRATA: O Insert NÃO SUBSTITUI, ele insere na posição indicada e empurra
// os elementos para a direita na lista!
animais.Insert(0, "Meu boi preferido");


Console.WriteLine($" Índice do {animais[2]} é: {animais.IndexOf("Boi 02")} \n\n");


Console.WriteLine($" Removendo itens de uma List (ex: {animais[1]} e o {animais[2]}) ... \n\n");

// Removendo itens de uma List
animais.Remove("Boi 02"); // Remove => Busque pelo VALOR do elemento  e apague ele
animais.RemoveAt(1);      // RemoveAt => Busque pelo ÍNDICE do elemento e apague ele

bool existe = animais.Contains("Boi 02");
Console.WriteLine($" O boi 02 ainda existe?\n {existe} (Removido)!\n");

existe = animais.Contains("Boi 01");
Console.WriteLine($" O boi 01 ainda existe?\n {existe} (Removido)!\n");

Console.WriteLine($" Os Bois 02 e 01 foram removidos com sucesso!! \n\n");


int ondeEstaOelemento = animais.IndexOf("Meu boi preferido");
Console.WriteLine($" A posição do Meu boi preferido) é: {ondeEstaOelemento} \n\n\n");


foreach (string boi in animais) {
    Console.WriteLine($" Processando a lista: {boi}");
}

Console.WriteLine("\n ----------------- \n\n");

/*
RESUMÃO DA AULA
Array (Vetor/Matriz)
 → Use quando precisa de máximo desempenho e tamanho fixo
📦 Tamanho fixo → definido na criação (não cresce nem diminui)
🧬 Tipagem forte → só armazena um único tipo
⚡ Alta performance (direto na memória)
📍 Acesso por índice ([0], [1], ...)

List<T>
 → Use quando a quantidade varia
🔄 Tamanho dinâmico → cresce e diminui automaticamente
🧬 Tipagem forte → também só aceita um tipo
🛠️ Possui vários métodos prontos (Add, Remove, Insert, etc.)
📍 Acesso por índice também ([0], [1], ...)

Dictionary<TKey, TValue>
→ Use quando precisa buscar rápido por chave
🗂️ Estrutura de pares chave → valor (cresce e diminue ao passo que insere/remove pares)
🔑 Chave é única (não pode repetir)
📍 Acesso NÃO é por índice, e sim pela chave
⚡ Busca muito rápida → O(1) (quase instantânea)


*/