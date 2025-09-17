using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace json
{
    internal class Binary
    {
        private static List<Transaction> banks = new List<Transaction>();
        private static List<Book> books = new List<Book>();
        public static void BinarySearch()
        {
            string path = @"C:\Users\master\Desktop\json\json\bank.json";

            banks = r.ReadFromJson<Transaction>(path);
            Console.WriteLine("Enter a date (e.g. 2025-01-01):");
            DateTime Input = DateTime.Parse(Console.ReadLine());
            List<DateTime> Dates = banks.Select(t => t.Date).ToList();

            int Left = 0;
            int Right = banks.Count - 1;
            int resultIndex = -1;
            while (Left <= Right)
            {
                int Mid = Left + (Right - Left) / 2;
                int comparison = Dates[Mid].CompareTo(Input);
                if (comparison == 0)
                {
                    Console.WriteLine($"{Mid}");
                    resultIndex = Mid;
                    break;
                }

                else if (comparison < 0)
                {
                    Left = Mid + 1;
                    resultIndex = Mid;
                }

                else
                    resultIndex = Mid;
                Right = Mid - 1;
            }
            if (resultIndex != -1)
            {
                var transaction = banks[resultIndex];
                Console.WriteLine($"Closest match: Transaction {transaction.TransactionId} on {transaction.Date}");
            }
            else
            {
                Console.WriteLine("No transaction found after the entered date.");
            }

        }

        public static void BinarySearchBook()
        {
            string path = @"C:\Users\master\Downloads\library_books.json";

            books = r.ReadFromJson<Book>(path);
            Console.WriteLine("Enter ISBN:");
            string Input = Console.ReadLine();
            List<string> ISBN = books.Select(t => t.ISBN).ToList();

            int Left = 0;
            int Right = banks.Count - 1;
            int resultIndex = -1;
            while (Left <= Right)
            {
                int Mid = Left + (Right - Left) / 2;
                int comparison = ISBN[Mid].CompareTo(Input);
                if (comparison == 0)
                {
                    Console.WriteLine($"{Mid}");
                    resultIndex = Mid;
                    break;
                }

                else if (comparison < 0)
                {
                    Left = Mid + 1;
                    resultIndex = Mid;
                }

                else
                    resultIndex = Mid;
                Right = Mid - 1;
            }
            if (resultIndex != -1)
            {
                var Library = books[resultIndex];
                Console.WriteLine($"Closest match: {Library.ISBN} ---{Library.Title}");
            }
            else
            {
                Console.WriteLine("No found.");
            }


        }


    }
}

