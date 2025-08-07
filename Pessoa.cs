using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Orientação_Objetoo
{
    public class Pessoa(string nome, int idade)
    {
        public string Nome { get; set; } = nome;
        public int Idade { get; set; } = idade;

        public void Envelhecer(int anos)
        {
            Idade += anos;
            Console.WriteLine($"{Nome} envelheceu {anos} ano(s) e agora tem {Idade} anos.");
        }
    }
}
