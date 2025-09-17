using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.ConstrainedExecution;

namespace json
{




    internal class Program
    {
        static List<Transaction> bankData = new List<Transaction>();
        static List<Book> libraryData = new List<Book>();

        static void Main(string[] args)
        {
            string Path = @"C:\Users\master\Desktop\json\json\bank.json";
            while (true)
            {
                Console.WriteLine("\n📚 Main Menu:");
                Console.WriteLine("1. Load Bank Transactions");
                Console.WriteLine("2. Load Library Books");
                Console.WriteLine("3. Search Bank by Date");
                Console.WriteLine("4. Search Library by ISBN");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        bankData = r.ReadFromJson<Transaction>(Path);
                        Console.WriteLine("✅ Bank data loaded.");
                        break;
                    case "2":
                        libraryData = ReadFromJson<Book>("library.json");
                        Console.WriteLine("✅ Library data loaded.");
                        break;

                    case "3":
                        Binary.BinarySearch();
                        break;

                    case "4":
                        Binary.BinarySearchBook();
                        break;

                    case "5":
                        Console.WriteLine("Goodbye!");
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }

            }
            


        }
    }

}
}
