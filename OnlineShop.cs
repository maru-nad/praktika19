using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp47
{
    internal class OnlineShop
    {
        public Dictionary<string, int> Tovar = new Dictionary<string, int>()
        {
            { "Iphone", 0 },
            { "Samsung", 10 }
        };

        public void Buy(string name, int col)
        {
            Console.WriteLine($"Покупаем {name} - {col} шт.");
            if (!Tovar.ContainsKey(name) && Tovar[name] < col)
            {
                Console.WriteLine("Покупка успешна!");
                Tovar[name] -= col;
            }
            else
            {
                throw new NotTelephone($"Товара {name} закончился! Осталось: {Tovar[name]}");
            }
        }

    }
    
}   

