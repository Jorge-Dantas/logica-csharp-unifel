/* EXERCÍCIO 02: Gestão de Rebanho
História: O número de animais em um lote de quarentena muda todo dia.
Novos chegam e outros recebem alta.
Tarefa: Crie uma Lista de string chamada quarentena. Adicione 3 animais.

Remova o segundo animal da lista. Adicione um novo animal no topo da lista (no primeiro índice).

Imprima o total de animais e o nome do primeiro da lista usando as propriedades da lista. */


List<string> quarentena = new List<string>();

quarentena.Add("Nelore #10");
quarentena.Add("Angus #07"); // Remova esse (o segundo)
quarentena.Add("Wagyu #05");

// Remove("Nelore #10"); -> Para dizer o nome direto do elemento
quarentena.RemoveAt(1); // -> Para deletar o elemento na POSIÇÃO específica

quarentena.Insert(0,"Friboi #10"); //Insert(índice,elemento);

Console.WriteLine("\n ==== STATUS DA QUARENTENA ==== ");
Console.WriteLine($"\n Total de animais no lote: {quarentena.Count} \n"); 
Console.WriteLine($" Animal prioritário (1º da lista): {quarentena[0]} \n\n");