//Console.WriteLine(" -------------------- ");
//Console.WriteLine(" Aprendendo for (tradicional) ");
//Console.WriteLine(" -------------------- ");

Sintaxe(estrutura) do FOR
for (start; condicao; step)
{
}

// O C# lê assim: para i partindo de 1, enquanto i for menor que 10,
// incremente i somando um em cada iteração (e execute o bloco de código dentro do for)!

// Um esboço do que seria uma tabuada de 5
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($" 5 x {i} = {5 * i}");
}

//Console.WriteLine("");

//Console.WriteLine(" -------------------- ");
//Console.WriteLine(" Aprendendo foreach ");
//Console.WriteLine(" -------------------- ");

string nomeFaculdade = "UNIFEL";
//char = character(caractere)
// uma string é uma coleção (array) de char.

// O C# lê assim: para cada 
foreach (char letra in nomeFaculdade) {
    Console.Write($"{letra}");
}

Console.WriteLine("\n");


Console.WriteLine(" -------------------- ");
Console.WriteLine(" Tentando processando 10 pedidos com for (forçando falha) ");
Console.WriteLine(" -------------------- ");

for (int i = 1; i <= 10; i++) {

    // Se for 3, o pedido tá VAZIO..
    if (i == 3) {
        Console.WriteLine($" PEDIDO Nº{i}: VALOR ZERADO. Ignorando pedido.... ");
        continue; // Aqui ele vai PULAR, mas o for continua.
    }
    // E se for 7, é uma possível FRAUDE...
    else if (i == 7) {
        Console.WriteLine($" PEDIDO Nº{i}: POSSÍVEL FRAUDE DETECTADA!!!  Fechando o sistema ...... ");
        break; // Aqui ele vai MATAR o for.
    }
    else {
        Console.WriteLine($"\n PEDIDO Nº{i}: Processado com sucesso!! ");
    }

}

// O break vai fazer o C# parar aqui direto.
Console.WriteLine("\n ------------------ \n");