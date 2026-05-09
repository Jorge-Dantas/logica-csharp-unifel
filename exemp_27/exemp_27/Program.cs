/* EXERCÍCIO 03: Rastreamento por ID
 * História: Para agilizar o check-up, o veterinário digita o ID do animal,
 * e o sistema deve retornar a raça de forma instantânea.
Tarefa: Crie um Dicionário de string. Adicione os pares:
(101, "Nelore")
(202, "Angus")
(303, "Braford")

Simule uma busca: Verifique se o ID 202 existe.
Se existir, imprima a raça do animal
Se não existir, informe que não foi encontrado
 */


Dictionary<int, string> rastreio = new Dictionary<int, string>() {
    {101, "Nelore" },
    {202, "Angus" },
    {303, "Braford" },
    //{303, "Wagyu" } JAMAIS FAÇA ISSO, 2 KEYS IGUAIS!!
};

int idBusca = 202;

if (rastreio.ContainsKey(idBusca))
{
    Console.WriteLine($"\n Animal ID {idBusca} é da raça: {rastreio[idBusca]} \n");
}
else {
    Console.WriteLine("\n ID não localizado!! \n\n");
}