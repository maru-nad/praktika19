using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp49
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Game game = new Game();

            try
            {
                game.TakeDamge(15);
            }
            catch (HeroIsDeadException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
