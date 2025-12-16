using FinanceApp.Models;
using System;

namespace FinanceApp.Commands
{
    public class SacarCommand : ICommand
    {
        private readonly Conta _conta;

        public SacarCommand(Conta conta)
        {
            _conta = conta;
        }

        public void Executar()
        {
            Console.Write("Valor do saque: ");
            decimal valor = decimal.Parse(Console.ReadLine());
            _conta.Sacar(valor);
        }
    }
}
