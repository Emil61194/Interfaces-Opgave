using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Bank
{
    internal class BankTransfer : IPayment
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Processing bank transfer of ${amount}");
        }
    }
}
