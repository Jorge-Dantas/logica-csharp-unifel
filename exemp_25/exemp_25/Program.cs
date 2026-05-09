/* EXERCÍCIO 01: Matriz de Monitoramento
História: A fazenda UNIFEL possui 2 galpões de armazenamento,
cada um com 3 sensores de temperatura.

Você precisa registrar as temperaturas e identificar qual sensor está acima do limite.
Tarefa: Crie uma matriz double com valores manuais (insira as temperaturas livremente).

Use um loop aninhado para percorrer a matriz e imprimir:
"Galpão X, Sensor Y: Temperatura Z".*/

// a = 3 sensores
// b = 3 sensores
// LINHA | COLUNA

double[,] sensores = { {22.5, 23.9, 27.9}, { 25.6, 30.5, 40.5} };
double[][] sensores = { { 22.5, 23.9, 27.9 }, { 25.6, 30.5, 40.5 } };

double limite = 26.0; // Limite de temperatura

for (int galpao = 0; galpao < sensores.GetLength(0); galpao++) {

    for (int sensor = 0; sensor < sensores.GetLength(1); sensor++) {
        double tempAtual = sensores[galpao, sensor];
        string status = tempAtual > limite ? " [ALERTA]: TEMPERATURA ALTA!! \n" : "[OK]: Temperatura dentro do aceitável! \n";

        Console.Write($"\n Galpão {galpao + 1} | Sensor {sensor + 1}: {tempAtual}C° - {status}");
    }

    Console.Write("\n --------------------- \n");


}

