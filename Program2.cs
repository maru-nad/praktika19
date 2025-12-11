using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp47
{
    internal class Program
    {
        static void Main(string[] args)
        {
            OnlineShop onlineShop = new OnlineShop();
            try
            {
                onlineShop.Buy("Iphone", 4);

            }
            catch (NotTelephone ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
