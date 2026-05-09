//exemp_22 Aplicação Prática: O Validador de Notas

double soma = 0; // Meu acumulador

for (int i = 1; i <= 4; i++)
{
    double nota;
    bool eValida = false;

    // Repete até que o usuário entre com uma nota válida (0 a 11)
    do
    {
        Console.Write($"\n Digite a nota {i} do aluno (de 0 a 10): ");
        eValida = double.TryParse(Console.ReadLine(), out nota) && (nota >= 0 && nota <= 10);

        if (!eValida)
        {
            Console.WriteLine("Entrada inválida!! Tente novamente");
        }

    } while (!eValida);  // Flag lógica

    //soma = soma + nota;
    soma += nota;
}

double media = soma / 4;
Console.WriteLine($"\n A Média Final do aluno é: {media:F2} \n\n");





// TryParse(string, out variavel)
// i = 1
// i = 2
// i = 3
// i = 4
// i = 5 (o for não entra mais)...



//QUIZ

//01. Quantas vezes a mensagem será impressa no código abaixo?
//int i = 10;
// while (i < 10) {
//    Console.WriteLine("UNIFEL");
//    i++;
//}
//A) 10 vezes.
//B) 1 vez.
//C) Nenhuma vez.
//D) Loop infinito.




//02. Qual o valor final da variável soma após este loop?
//int soma = 0;
//for (int i = 1; i <= 5; i++) {
//    if (i % 2 == 0)
//       continue;
//soma += i;
//}
//A) 15
//B) 9
//C) 6
//D) 10





// nomes.Length = 2
// nomes[0] = Alex
// nomes[1] = Unifel
// nomes[2] = ???


//03. O que acontece ao executar:
//string[] nomes = { "Alex", "Unifel" };
//for (int i = 0; i <= nomes.Length; i++)
//{
//    Console.WriteLine(nomes[i] + "\n\n");
//}
//?
//A) Imprime "A" e "B" e finaliza.
//B) Imprime "A", "B" e um espaço vazio.
//C) Erro de compilação na linha do Length.
//D) O programa imprime "A", "B" e depois "estoura"
//com um erro de índice fora do intervalo.












//04. Em um loop aninhado, se o loop externo rodar 3
//vezes e o interno rodar 4 vezes, quantas vezes o código dentro
//do loop interno será executado no total?
//A) 7 vezes.
//B) 12 vezes.
//C) 4 vezes.
//D) 3 vezes.





//05. Qual a principal limitação do foreach em comparação ao for?
//A) O foreach é mais lento para processar strings.
//B) O foreach não permite alterar o valor dos itens da coleção durante a leitura.
//C) O foreach exige que você saiba o tamanho da lista antecipadamente.
//D) O foreach não funciona com tipos int.










//06. Para que serve o comando break dentro de um while(true)?
//A) Para pular a iteração atual e voltar ao teste da condição.
//B) Para reiniciar o contador do loop.
//C) Para forçar a saída imediata do loop e evitar um travamento infinito.
//D) Para limpar a memória do Garbage Collector.









//07. Qual estrutura é a mais indicada para exibir um
// Menu de Opções onde o usuário deve escolher ao menos uma vez antes de sair?
//A) foreach
//B) while
//C) for
//D) do while










//08. Se você precisa percorrer uma lista de nomes de trás
//para frente (do último ao primeiro), qual a melhor escolha?
//A) foreach
//B) for
//C) do while
//D) while(true)

//for (int i = 50; i > 0; i--)
//{
//    if (i == 27)
//    {
//        continue;
//    }

//    if (i == 25)
//    {
//        break;
//    }
//    Console.WriteLine($" De 50 até 1 (decrescente): {i}");

//}








//09. O que o comando continue faz quando é executado dentro de um loop?
//A) Interrompe todo o loop e vai para a linha debaixo.
//B) Encerra o programa imediatamente.
//C) Ignora o restante do código na volta atual e pula para o
//próximo incremento/teste do loop.
//D) Salva o estado das variáveis no Stack.













//10. Analise: for (int i = 0; i < 10; i += 2). Quantas vezes esse loop executa?
//A) 10
//B) 5
//C) 6
//D) 4











//PARTE 2: QUESTÕES ABERTAS(LOGICA E MEMÓRIA)
//11.Explique com suas palavras a diferença fundamental entre
//um Contador e um Acumulador dentro de um laço de repetição.

// CONTADOR: Serve para contar quantas vezes determinada aconteceu
// ACUMULADOR: Serve para ACUMULAR (somar) valores que serão usados no final.

//int faltas = 0; // Contador ++ ou ++
//double notas = 0; // Acumulador










//12. No Debugger do Visual Studio, qual a diferença prática entre
//apertar F5 (Continuar) e F10 (Step Over) quando você está em um Breakpoint?














//13. Por que dizemos que o foreach é "mais seguro" que o for para ler uma lista de objetos?

// FOREACH: NÃO USA ÍNDICE MANUAL (i = 0; i++....)
// FOREACH: TE LIVRA DO ERRO DE ACESSO A ÍNDICES INEXISTENTES
// FOREACH: NÃO É POSSÍVEL ALTERAR UM ITERÁVEL (COLEÇÃO QUE SE ESTÁ PERCORRENDO)








//14. Descreva o que é um "Loop Infinito" e cite uma situação
// onde ele pode ser causado por erro do programador no uso do while.


//int contador = 0;

//while (contador < 50) {
//    Console.WriteLine($" Contador é: {contador}");
// ERRO: CADÊ A CONDIÇÃO DE PARADA DO WHILE??

// Como resolver este caso?? Add uma condição de parada:
//contador = contador + 1;
//contador += 1;
//contador++; // Sempre usem ESSA!

//}


//15. Crie a lógica (em texto ou pseudocódigo) de um
// loop aninhado que simule as coordenadas de um
// tabuleiro de xadrez (Linhas 1 a 8, Colunas A a H).


// Para cada linha de 1 a 8 faça
// Para da letra de A a H faça
// Imprima: linha + coluna

//for (int linha = 1; linha <= 8; linha++) {

//    for (char coluna = 'A'; coluna <= 'H'; coluna++) {
//        Console.WriteLine($" Linha: {linha} | Coluna: {coluna} ");
//    }

//    Console.WriteLine();

//}
