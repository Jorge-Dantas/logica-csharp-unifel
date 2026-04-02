using exemp_02.Models;
using exemp_02.Services;

namespace exem_02;
public class Program
{
    public static void Main(string[] args)
    {
        //Produto notebookDell = new Produto(); //Instanciando a classe Produto; criando um objeto do tipo produto
        //Console.WriteLine("\n\n" + notebookDell.Nome + "\n\n");

        CalculadoraFrete minhaCalc = new CalculadoraFrete();

        minhaCalc.CalcFrete();
        Console.WriteLine("\n\nRODANDO DE NOVO \n\n");
        minhaCalc.CalcFrete();
        //minhaCalc.VerificaCombustivel(); //ERRO! O método ESTÁ PRIVADO!!!

    }
}



// Se você não escrever nada, o C# entende que é PRIVATE. 
// Dentro de uma classe (métodos, atributos, etc.) -> ✔ Padrão: private
//class Conta {
//    int numero = 0000; //PRIVATE
//    double saldo = 0.00; //PRIVATE
//}
//// Só pode ser acessado DENTRO DA CLASSE CONTA!!


//// PARA CLASSE: ✔ Padrão: internal
//class Cliente { 

//}

// INTERFACES (pro futuro): ✔ Padrão: public

// 3 PORQUÊS DE MODIFICADORES EXISTENTES ->
//1. SEGURANÇA
//2. ORGANIZAÇÃO
//3. CONTROLE DE ACESSO
//4. HERANÇA (classes) -> POO
//5. ENCAPSULAMENTO (classes) -> POO
//6. POLIMORFISMO (classes) -> POO


//ONDE PODEMOS USAR MODIFICADORES??
//Classes
//Métodos
//Atributos(variáveis)
//Propriedades
//Construtores
//Interfaces
//Structs