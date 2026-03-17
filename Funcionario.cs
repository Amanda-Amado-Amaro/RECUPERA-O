using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _16._03
{
    public abstract class Funcionario
    {
        public string Nome { get; set; }
        public double Salario { get; set; }
        public abstract void Bonus();
        public  void Trabalhar()
        {
            
        }
    }
}