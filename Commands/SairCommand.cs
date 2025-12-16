using System;

namespace FinanceApp.Commands
{
    public class SairCommand : ICommand
    {
        public void Executar()
        {
            throw new OperationCanceledException();
        }
    }
}
