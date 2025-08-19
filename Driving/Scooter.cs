using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Driving
{
    internal class Scooter : Vehicle, IDrive
    {
        public void Start()
        {
            Console.WriteLine(brand+": nrnrnrnrnnrnrrnrnrnrnrn");
        }

        public void Stop()
        {
            Console.WriteLine(brand+": nrnrnrr......");
        }
    }
}
