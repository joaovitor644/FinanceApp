using System;
using FinanceApp.Models;

namespace FinanceApp.Commands
{
    public class DepositarCommand : ICommand
    {
        private readonly Conta _conta;

        public DepositarCommand(Conta conta)
        {
            _conta = conta;
        }

        public void Executar()
        {
            Console.Write("Valor do depósito: ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal valor))
                throw new Exception("Valor inválido.");

            _conta.Depositar(valor);
        }
    }
}
