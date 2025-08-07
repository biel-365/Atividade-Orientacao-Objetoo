using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Orientação_Objetoo
{
    public class Gato() : Animal("Gato")
    {
        public override void EmitirSom()
        {
            Console.WriteLine("Gato: Miau");
        }
    }
}
