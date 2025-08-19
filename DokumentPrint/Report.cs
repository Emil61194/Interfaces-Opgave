using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.DokumentPrint
{
    internal class Report : PaperAssembly, IPrintable
    {       
        public void Print(string printer)
        {
            Console.WriteLine("Report printing (" + text + ") to " + printer);
        }
    }
}
