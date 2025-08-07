using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Orientação_Objetoo
{
    public class Porco() : Animal("Porco")
    {
        public override void EmitirSom()
        {
            Console.WriteLine("Porco: Oinc oinc");
        }
    }
}
