using System;
using System.Collections.Generic;
using System.Linq;

namespace PhoneBook
{
    class Program
    {
        static void Main(string[] args)
        {
            var phoneBook = new List<Contact>
            {
                new Contact("Игорь", "Николаев", 79990000001, "igor@example.com"),
                new Contact("Сергей", "Довлатов", 79990000010, "serge@example.com"),
                new Contact("Анатолий", "Карпов", 79990000011, "anatoly@example.com"),
                new Contact("Валерий", "Леонтьев", 79990000012, "valera@example.com"),
                new Contact("Сергей", "Брин", 79990000013, "serg@example.com"),
                new Contact("Иннокентий", "Смоктуновский", 79990000014, "innokentii@example.com")
            };

            var sortedContacts = phoneBook.OrderBy(c => c.Name).ThenBy(c => c.LastName).ToList();

            Console.WriteLine(" ОТСОРТИРОВАННАЯ ТЕЛЕФОННАЯ КНИГА:");
            Console.WriteLine("=====================================");

            for (int i = 0; i < sortedContacts.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {sortedContacts[i].Name} {sortedContacts[i].LastName}");
            }

            Console.WriteLine("\n=====================================");
            Console.WriteLine("Нажмите Enter для продолжения...");
            Console.ReadLine();
            Console.Clear();

            while (true)
            {
                var input = Console.ReadKey().KeyChar;
                var parsed = int.TryParse(input.ToString(), out int pageNumber);

                int pageSize = 2;
                int totalPages = (int)Math.Ceiling(sortedContacts.Count / (double)pageSize);

                if (!parsed || pageNumber < 1 || pageNumber > totalPages)
                {
                    Console.WriteLine();
                    Console.WriteLine($"Страницы не существует. Доступно страниц: {totalPages}");
                }
                else
                {
                    var pageContent = sortedContacts.Skip((pageNumber - 1) * pageSize).Take(pageSize);

                    Console.WriteLine();
                    Console.WriteLine($"--- Страница {pageNumber} из {totalPages} ---");

                    foreach (var entry in pageContent)
                    {
                        Console.WriteLine($"{entry.Name} {entry.LastName}: {entry.PhoneNumber}");
                    }
                    Console.WriteLine();
                }
            }
        }

        public class Contact
        {
            public Contact(string name, string lastName, long phoneNumber, string email)
            {
                Name = name;
                LastName = lastName;
                PhoneNumber = phoneNumber;
                Email = email;
            }

            public string Name { get; }
            public string LastName { get; }
            public long PhoneNumber { get; }
            public string Email { get; }
        }
    }
}