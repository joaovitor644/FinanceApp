using FinanceApp.Models;
using System;

namespace FinanceApp.Commands
{
    public class ConsultarSaldoCommand : ICommand
    {
        private readonly Conta _conta;

        public ConsultarSaldoCommand(Conta conta)
        {
            _conta = conta;
        }

        public void Executar()
        {
            Console.WriteLine($"Saldo: R$ {_conta.ConsultarSaldo():F2}");
        }
    }
}
