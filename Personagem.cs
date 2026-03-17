using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace _16._03
{
    public abstract class Personagem
    {
        private int Vida { get; set; }
        private string Nome  { get; set; }

        public abstract void Atacar();

        public void Defender ()
        {
            
        }
    }
}