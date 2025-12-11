using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp49
{
    internal class HeroIsDeadException : Exception
    {
        public HeroIsDeadException(string msg) : base(msg) { }
    }
}