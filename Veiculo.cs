using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _16._03
{
    public abstract class Veiculo
    {
        private int Ano { get; set; }
        private string Marca { get; set; }
        private string Modelo { get; set; }
        public abstract void Buzimar();

        public void Deslidar()
        {

        }
        public void Ligar()
        {

        }
    }
}