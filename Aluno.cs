using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Orientação_Objetoo
{
    public class Aluno
    {
        public required int RM { get; set; }
        public required string Nome { get; set; }
        public DateTime Nascimento { get; set; }
        public required string? Email { get; set; }
    }
}
