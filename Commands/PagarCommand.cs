using FinanceApp.Models;
using System;

namespace FinanceApp.Commands
{
    public class PagarCommand : ICommand
    {
        private readonly Conta _conta;

        public PagarCommand(Conta conta)
        {
            _conta = conta;
        }

        public void Executar()
        {
            Console.Write("Valor do pagamento: ");
            decimal valor = decimal.Parse(Console.ReadLine());
            _conta.Pagar(valor);
        }
    }
}
