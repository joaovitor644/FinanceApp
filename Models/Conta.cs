using System;
using System.Collections.Generic;
using System.Linq;

namespace FinanceApp.Models
{
    public class Conta
    {
        public int IdConta { get; private set; }
        public decimal Saldo { get; private set; }
        public List<Transacao> Transacoes { get; private set; }

        public Conta(int idConta)
        {
            IdConta = idConta;
            Saldo = 0;
            Transacoes = new List<Transacao>();
        }

        public decimal ConsultarSaldo()
        {
            return Saldo;
        }

        public void Depositar(decimal valor)
        {
            if (valor <= 0)
                throw new Exception("Valor de depósito inválido.");

            Saldo += valor;
            Transacoes.Add(new Transacao(TipoTransacao.Deposito, valor));
        }

        public void Sacar(decimal valor)
        {
            if (valor <= 0)
                throw new Exception("Valor de saque inválido.");

            if (Saldo < valor)
                throw new Exception("Saldo insuficiente.");

            Saldo -= valor;
            Transacoes.Add(new Transacao(TipoTransacao.Saque, valor));
        }

        public void Pagar(decimal valor)
        {
            if (valor <= 0)
                throw new Exception("Valor de pagamento inválido.");

            if (Saldo < valor)
                throw new Exception("Saldo insuficiente.");

            Saldo -= valor;
            Transacoes.Add(new Transacao(TipoTransacao.Pagamento, valor));
        }

        public void GerarExtrato(TipoExtrato tipo)
        {
            IEnumerable<Transacao> extrato;

            if (tipo == TipoExtrato.Diario)
            {
                extrato = Transacoes.Where(t => t.Data.Date == DateTime.Today);
            }
            else
            {
                extrato = Transacoes;
            }

            Console.WriteLine("\n--- EXTRATO ---");
            foreach (var t in extrato)
            {
                Console.WriteLine($"{t.Data} | {t.Tipo} | R$ {t.Valor:F2}");
            }
            Console.WriteLine($"Saldo atual: R$ {Saldo:F2}\n");
        }
    }
}
