using System;
using FinanceApp.Models;
using FinanceApp.Commands;

namespace FinanceApp
{
    class Program
    {
        static Cliente? cliente = null;
        static int idConta = 1;

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\n1 - Registrar conta");
                Console.WriteLine("2 - Logar");
                Console.WriteLine("3 - Sair");
                Console.Write("Escolha: ");

                if (!int.TryParse(Console.ReadLine(), out int opcao))
                {
                    Console.WriteLine("Opção inválida.");
                    continue;
                }

                switch (opcao)
                {
                    case 1:
                        RegistrarCliente();
                        break;

                    case 2:
                        Logar();
                        break;

                    case 3:
                        Console.WriteLine("Encerrando aplicação...");
                        return;

                    default:
                        Console.WriteLine("Opção inexistente.");
                        break;
                }
            }
        }

        // ===============================
        // REGISTRO
        // ===============================
        static void RegistrarCliente()
        {
            Console.Write("Nome completo: ");
            string nome = Console.ReadLine();

            Console.Write("Data de nascimento (yyyy-mm-dd): ");
            DateTime dataNascimento = DateTime.Parse(Console.ReadLine());

            Console.Write("Senha: ");
            string senha = Console.ReadLine();

            cliente = new Cliente(nome, dataNascimento, senha, idConta++);
            Console.WriteLine("Conta criada com sucesso!");
        }

        // ===============================
        // LOGIN
        // ===============================
        static void Logar()
        {
            if (cliente == null)
            {
                Console.WriteLine("Nenhum cliente registrado.");
                return;
            }

            Console.Write("Digite a senha: ");
            string senha = Console.ReadLine();

            if (!cliente.Autenticar(senha))
            {
                Console.WriteLine("Senha incorreta.");
                return;
            }

            MenuConta(cliente);
        }

        // ===============================
        // MENU DA CONTA (COMMAND PATTERN)
        // ===============================
        static void MenuConta(Cliente cliente)
        {
            var comandos = new Dictionary<int, ICommand>
            {
                { 1, new ConsultarSaldoCommand(cliente.Conta) },
                { 2, new DepositarCommand(cliente.Conta) },
                { 3, new SacarCommand(cliente.Conta) },
                { 4, new PagarCommand(cliente.Conta) },
                { 5, new GerarExtratoCommand(cliente.Conta) },
                { 6, new SairCommand() }
            };

            while (true)
            {
                Console.WriteLine("\n1 - Consultar saldo");
                Console.WriteLine("2 - Depositar");
                Console.WriteLine("3 - Sacar");
                Console.WriteLine("4 - Pagar");
                Console.WriteLine("5 - Gerar extrato");
                Console.WriteLine("6 - Sair");
                Console.Write("Escolha: ");

                if (!int.TryParse(Console.ReadLine(), out int opcao))
                {
                    Console.WriteLine("Opção inválida.");
                    continue;
                }

                try
                {
                    if (comandos.ContainsKey(opcao))
                    {
                        comandos[opcao].Executar();
                    }
                    else
                    {
                        Console.WriteLine("Opção inexistente.");
                    }
                }
                catch (OperationCanceledException)
                {
                    return;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro: {ex.Message}");
                }
            }
        }
    }
}
