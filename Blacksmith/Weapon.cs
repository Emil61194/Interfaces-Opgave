using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Blacksmith
{
    internal class Weapon : IUpgrade
    {
        public string type { get; set; } // Name of weapon
        public int damage { get; set; }
        public int magicPower { get; set; }
        public void Upgrade()
        {
            if (damage > 0)
            {
                Console.WriteLine("Upgraded " + type + " to (" + damage.ToString() + ">" + (damage + 10).ToString() + ") damage");
                damage += 10;
            }
            else
            {
                Console.WriteLine("Upgraded " + type + " to (" + magicPower.ToString() + ">" + (magicPower + 10).ToString() + ") magic power");
                magicPower += 10;
            }            
        }
    }
}
