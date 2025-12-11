using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp45
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Bancomat banc1 = new Bancomat(1000, "123");
            try
            {
                banc1.Pay();
            }
            catch (NotMoney ex1)
            {
                Console.WriteLine(ex1.Message);
            }
            catch (WrongPinException ex2)
            {
                Console.WriteLine(ex2.Message);
            }
        }
    }
}
