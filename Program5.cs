using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp50
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();
            try
            {
                library.TakeBook("Мертвые души", "Семен");
                library.TakeBook("Война и мир", "Пётр");
                library.ReturnBook("Война и мир");
            }
            catch (BookAlreadyTakenException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
