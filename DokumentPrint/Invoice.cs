using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.DokumentPrint
{
    internal class Invoice : PaperAssembly, IPrintable
    {
        public void Print(string printer)
        {
            Console.WriteLine("Invoice printing (" + text + ") to " + printer);
        }
    }
}
