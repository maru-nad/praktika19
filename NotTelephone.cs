using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp47
{
    internal class NotTelephone : Exception
    {
            public NotTelephone(string mess) : base(mess) { }
        
    }
}
