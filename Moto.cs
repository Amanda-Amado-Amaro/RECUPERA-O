using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Threading.Tasks;

namespace _16._03
{
    public class Moto : Veiculo
    {
        public override void Buzimar()
        {
            Console.WriteLine("buzina da moto");
        }
    }
}