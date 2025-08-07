using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_Orientação_Objetoo
{
    public class PersonagemForte
    {
        private string? Nome { get; set; }
        private string? Categoria { get; set; }
        private int Nivel { get; set; }
        private int Forca { get; set; }
        private int Agilidade { get; set; }
        private int Inteligencia { get; set; }
        private int Vida { get; set; }

        public void MostrarStats()
        {
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Categoria: {Categoria}");
            Console.WriteLine($"Nível: {Nivel}");
            Console.WriteLine($"Força: {Forca}");
            Console.WriteLine($"Agilidade: {Agilidade}");
            Console.WriteLine($"Inteligência: {Inteligencia}");
            Console.WriteLine($"Vida: {Vida}");
        }
    }
}

