
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act.List3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> usernames = new List<string>();

                Console.WriteLine("Enter 5 usernames:");
                for (int i = 0; i < 5; i++)
                {
                    Console.Write($"Username {i + 1}: ");
                    usernames.Add(Console.ReadLine());
                }

                Console.Write("\nEnter a character to search for: ");
                string character = Console.ReadLine().ToLower();

                Console.WriteLine("\nUsernames containing the character:");
                foreach (string username in usernames)
                {
                    if (username.ToLower().Contains(character))
                    {
                        Console.WriteLine(username);
                    }
                }
            
        }

    }
}

