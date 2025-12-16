using System;

namespace FinanceApp.Models
{
    public class Transacao
    {
        public TipoTransacao Tipo { get; private set; }
        public DateTime Data { get; private set; }
        public decimal Valor { get; private set; }

        public Transacao(TipoTransacao tipo, decimal valor)
        {
            Tipo = tipo;
            Valor = valor;
            Data = DateTime.Now;
        }
    }
}
