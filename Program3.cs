using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp48
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UserService service = new UserService();
            try
            {
                service.Registration("Надеждина", "123456789");
            }
            catch (WeakPasswordException ex1)
            {
                Console.WriteLine(ex1.Message);
            }
            catch (LoginAlreadyException ex2)
            {
                Console.WriteLine(ex2.Message);
            }
        }
    }
    
}
