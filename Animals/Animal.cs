using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Animals
{
    internal class Animal : ISounds
    {
        public string Type { get; set; }
        public string Sound { get; set; }

        public void MakeSound()
        {
            Console.WriteLine(Type+": "+Sound);
        }
    }
}
