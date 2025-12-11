using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp45
{
    internal class Bancomat
    {
        private int Balance { get; set; }
        private string Pin_Cod { get; set; }

        private bool Aftorization { get; set; } = false;

        public Bancomat(int balance, string pin_Cod)
        {
            Balance = balance;
            Pin_Cod = pin_Cod;
        }

        public void Enter()
        {
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Введите пин код: ");
                string input = Console.ReadLine();
                if (input != Pin_Cod)
                {
                    Console.WriteLine($"Ошибка: неверный пинкод, осталось попыток {3 - (i + 1)}");
                }
                else
                {
                    Aftorization = true;
                    break;
                }
                if (i == 3 && Aftorization == false)
                {
                    throw new WrongPinException($"Oшибка: превышено количество попыток. Карта заблокирована.");
                }
            }
        }

        public void Pay()
        {
            Console.WriteLine("Введите сумму которую хотите снять: ");
            if (!int.TryParse(Console.ReadLine(), out int sum))
            {
                Console.WriteLine("Ошибка: некоректный ввод!");
            }
            else
            {
                Enter();
                if (Balance < sum)
                {
                    throw new NotMoney($"Ошибка: Количество снимаемой суммы ({sum}) превышает баланс карты ({Balance})!");
                }
                if (!Aftorization)
                {
                    Console.WriteLine("Карта заблокирована!");
                    return;
                }
                Balance -= sum;
                Console.WriteLine($"Операция успешна! Ваш баланс {Balance}.");
            }
        }
    }
}