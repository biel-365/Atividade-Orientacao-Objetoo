using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Orientação_Objetoo
{
    public class ContaCorrente : ContaGenerica
    {
        public int Limite { get; set; }

        public void ExibirTudo()
        {
            ExibirDados();
            Console.WriteLine($"Limite: {Limite}");
        }
    }
}
