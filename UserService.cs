using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp48
{
    internal class UserService
    {
        public List<string> user = new List<string>();
        public void Registration(string username, string password)
        {
            user.Add("Надеждина");
            user.Add("Ковязина");
            user.Add("Каякина");
            user.Add("Усоев");


            foreach (string item in user)
            {
                if (username == item)
                {
                    throw new LoginAlreadyException($"Ошибка: данный пользователь {item} уже зарегистрирован!");
                }
            }

            if (password.Length < 6)
            {
                throw new WeakPasswordException($"Ошибка: пароль {password} содержит меньше 6 символов!");
            }

            user.Add(username);
            Console.WriteLine($"Зарегестрирован новый пользователь {username}");
        }
    }
}