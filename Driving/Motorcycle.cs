using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Driving
{
    internal class Motorcycle : Vehicle, IDrive
    {
        public void Start()
        {
            Console.WriteLine(brand+": BRRRRRRRRRRRrrRRRrrRRrrrRRR");
        }

        public void Stop()
        {
            Console.WriteLine(brand+": BRRrrr......");
        }
    }
}
