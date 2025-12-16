using FinanceApp.Models;
using System;

namespace FinanceApp.Commands
{
    public class GerarExtratoCommand : ICommand
    {
        private readonly Conta _conta;

        public GerarExtratoCommand(Conta conta)
        {
            _conta = conta;
        }

        public void Executar()
        {
            Console.WriteLine("1 - Diário");
            Console.WriteLine("2 - Período completo");
            var tipo = (TipoExtrato)int.Parse(Console.ReadLine());
            _conta.GerarExtrato(tipo);
        }
    }
}
