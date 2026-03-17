using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _16._03
{
    public class Desenvolvedor : Funcionario
    {
        public override void Bonus()
        {
             Console.WriteLine("bonus do desenvolvedor");
        }
    }
}