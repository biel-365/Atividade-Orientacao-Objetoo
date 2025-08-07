using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Orientação_Objetoo
{
    public class Animal(string especie)
    {
        public string Especie { get; set; } = especie;

        public virtual void EmitirSom()
        {
            Console.WriteLine($"{Especie} emitiu um som genérico.");
        }
    }
}
