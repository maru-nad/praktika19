using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp50
{
    internal class Library
    {
        private Dictionary<string, string> borrowedBooks = new Dictionary<string, string>();

        public void TakeBook(string bookName, string reader)
        {
            try
            {
                if (borrowedBooks.ContainsKey(bookName))
                {
                    throw new BookAlreadyTakenException(bookName, borrowedBooks[bookName]);
                }

                borrowedBooks[bookName] = reader;
                Console.WriteLine($"{reader} берет \"{bookName}\"");
            }
            catch (BookAlreadyTakenException ex)
            {
                Console.WriteLine($"{reader} пытается взять \"{bookName}\"");
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        public void ReturnBook(string bookName)
        {
            if (borrowedBooks.ContainsKey(bookName))
            {
                borrowedBooks.Remove(bookName);
                Console.WriteLine($"Книга \"{bookName}\" возвращена");
                Console.WriteLine("Теперь можно брать");
            }
            else
            {
                Console.WriteLine($"Книга \"{bookName}\" не была выдана");
            }
        }
    }
}