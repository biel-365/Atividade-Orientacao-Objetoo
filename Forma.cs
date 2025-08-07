using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Orientação_Objetoo
{
    public class Forma
    {
        // Método virtual para permitir sobrescrita
        public virtual double CalcularArea()
        {
            return 0;
        }
    }
}