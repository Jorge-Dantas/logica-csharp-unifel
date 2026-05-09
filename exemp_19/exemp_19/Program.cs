int tentativa = 1; // Meu contador

Console.WriteLine(" -------------------- ");
Console.WriteLine(" Aprendendo Enquanto... ");
Console.WriteLine(" -------------------- ");

while (tentativa <= 10) {
    Console.WriteLine($"\n Tentativa {tentativa}. Digite a senha: \n");
    tentativa++; // Padrão do C# (incremento e decremento)
    //tentativa += 1;
    //tentativa = tentativa + 1;
    //tentativa += 2;
}

// Código FORA DO WHILE
Console.WriteLine(" -------------------- ");
Console.WriteLine(" Aprendendo mais sobre INCREMENTO ");
Console.WriteLine(" -------------------- ");

int i = 5;

Console.WriteLine($" Incrementando i++: {i++}"); // O que será impresso aqui?
// O print acima vai imprimir 5!!

Console.WriteLine($" Depois i++: {i} \n"); // E este print, o que será impresso aqui?
// Este print vai imprimir 6!!

Console.WriteLine($" Incrementado ++i: {++i} \n"); // Este print aqui vai mostrar 7!!

// Código FORA DO WHILE
Console.WriteLine(" -------------------- ");
Console.WriteLine(" Aprendendo DO... WHILE (Faça... Enquanto) ");
Console.WriteLine(" -------------------- ");

string resposta;

do {
    Console.Write(" Deseja continuar?? (S/N) ");
    resposta = Console.ReadLine()!.ToLower();
} while (resposta == "s" || resposta == "S");

//&& = and
//|| = or


Console.WriteLine("\n Finalizando o programa DO WHILE... ");
Console.WriteLine(" -------------------- \n");