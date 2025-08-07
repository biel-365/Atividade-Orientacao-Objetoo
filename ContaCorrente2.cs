using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Orientação_Objetoo
{
    private class ContaCorrente2 : ContaGenerica2
    {
        private int Limite { get; set; }

        public void ExibirTudo()
        {
            ExibirDados();
            Console.WriteLine($"Limite: {Limite}");
        }
    }
}
