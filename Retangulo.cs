using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _16._03
{
    public class Retangulo : Forma
    {
        private double Lado { get; set; }
        private double Altura { get; set; }
        public override void Area()
        {
            Console.WriteLine($"a area do retangulo é Altura * Lado");
        }

        public override void Perimetro()
        {
            Console.WriteLine($"o diametro do retangulo é (2 * Altura ) + (2 * Lado)");
        }
    }
}
