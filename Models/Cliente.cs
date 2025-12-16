using System;

namespace FinanceApp.Models
{
    public class Cliente
    {
        public string Nome { get; private set; }
        public DateTime DataNascimento { get; private set; }
        public string SenhaHash { get; private set; }
        public Conta Conta { get; private set; }

        public Cliente(string nome, DateTime dataNascimento, string senha, int idConta)
        {
            Nome = nome;
            DataNascimento = dataNascimento;
            SenhaHash = senha; // simplificado para o trabalho
            Conta = new Conta(idConta);
        }

        public bool Autenticar(string senha)
        {
            return SenhaHash == senha;
        }
    }
}
