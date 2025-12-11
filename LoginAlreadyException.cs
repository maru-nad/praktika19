using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp48
{
    internal class LoginAlreadyException : Exception
    {
        public LoginAlreadyException(string message) : base(message)
        {

        }
    }
}