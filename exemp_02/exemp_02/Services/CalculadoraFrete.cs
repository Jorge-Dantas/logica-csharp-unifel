// PROGRAMA PARA CALCULAR O FRETE DE UM PRODUTO
using System.Security.AccessControl;

namespace exemp_02.Services
{
    internal class CalculadoraFrete
    {
        //Método que representa um Botão que o usuário clica para calcular o frete
        public void CalcFrete() {
            Console.WriteLine("\n\n\nCalculando o frete...");
            VerificaCombustivel();  //Chamada segura privada!
            Console.WriteLine("\nCálculo finalizado! \n\n");
        }

        private void VerificaCombustivel() {
            Console.WriteLine("Calculando gastos de combustível (PRIVADO)...");
        }
    }
}


