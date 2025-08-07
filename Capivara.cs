using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Orientação_Objetoo
{
    public class Capivara() : Animal("Capivara")
    {
        public override void EmitirSom()
        {
            Console.WriteLine("Capivara: *Silêncio calmo e sábio*");
        }
    }
}
