using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _16._03
{
    public class Circulo : Forma
    {
        private double Raio { get; set; }

        public override void Area()
        {
            Console.WriteLine($"a area do circulo é 3.14 * Raio");
        }

        public override void Perimetro()
        {
            Console.WriteLine($"o diametro do circulo é 2 * 3.14 * Raio");
        }
    }
}