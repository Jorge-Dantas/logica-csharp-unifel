//exemp_21: Loops aninhados (um for dentro do outro)
// Relatório de vendas: 3 vendedores, cada um teve uma meta de 2 produtos distintos.

Console.WriteLine(" -------------------- ");
Console.WriteLine(" LOOPS ANINHADOS ");
Console.WriteLine(" -------------------- ");


// Loop for mais externo (pai)
for (int vendedor = 1; vendedor <= 3; vendedor++) {

    Console.WriteLine($"\n Vendedor: #{vendedor}");

    // Loop for aninhado (interno - filho).
    for (int produto = 1; produto <= 2; produto++) {
        Console.WriteLine($"\n -> Verificando a meta do Produto: ** {produto}");
    }

}

Console.WriteLine(" -------------------- \n");



