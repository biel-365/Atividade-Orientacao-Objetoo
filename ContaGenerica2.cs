using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Orientação_Objetoo
{
    public class ContaGenerica2
    {
        private string? Banco { get; set; }
        private string? Agencia { get; set; }
        public string? Conta { get; set; }
        private int Saldo { get; set; }

        public void Depositar(int valor)
        {
            if (valor > 0)
            {
                Saldo += valor;
                Console.WriteLine($"Depósito de {valor} realizado com sucesso. Saldo atual: {Saldo}");
            }
            else
            {
                Console.WriteLine("Valor de depósito inválido.");
            }
        }

        public void Sacar(int valor)
        {
            if (valor > 0 && valor <= Saldo)
            {
                Saldo -= valor;
                Console.WriteLine($"Saque de {valor} realizado com sucesso. Saldo atual: {Saldo}");
            }
            else
            {
                Console.WriteLine("Valor de saque inválido ou saldo insuficiente.");
            }
        }

        public void ExibirDados()
        {
            Console.WriteLine($"Banco: {Banco}, Agência: {Agencia}, Conta: {Conta}, Saldo: {Saldo}");
        }
    }
}

