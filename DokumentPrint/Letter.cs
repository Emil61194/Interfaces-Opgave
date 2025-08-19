using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.DokumentPrint
{
    internal class Letter : PaperAssembly, IPrintable
    {
        public void Print(string printer)
        {
            Console.WriteLine("Letter printing (" + text + ") to " + printer);
        }
    }
}
