using ConsoleApp20.Database;
using ConsoleApp20.Models;

namespace ConsoleApp20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var db = new AcademyDb();

            db.Groups.Add(new Group { Name = "CS-101", Subject = "C# OOP", Capacity = 24 });
            db.Groups.Add(new Group { Name = "MATH-202", Subject = "Linear Algebra", Capacity = 30 });

            Console.WriteLine("--- Butun qruplar ---");
            foreach (var group in db.Groups.GetAll())
            {
                Console.WriteLine(group);
            }

            Console.WriteLine("\n--- Id=1 olan qrup ---");
            Console.WriteLine(db.Groups.GetById(1));

            db.Groups.DeleteById(2);
            Console.WriteLine("\n--- Silindikden sonra ---");
            foreach (var group in db.Groups.GetAll())
            {
                Console.WriteLine(group);
            }
        }
    }
}