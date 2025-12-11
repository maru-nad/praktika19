using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp45
{
    internal class WrongPinException : Exception
    {
        public WrongPinException(string message) : base(message)
        {

        }
    }
}