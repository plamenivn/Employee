using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                 Console.Write("Въведи пълно име: ");
                string name = Console.ReadLine();

                Console.Write("Въведи заплата (лв): ");
                int salary = int.Parse(Console.ReadLine());

                Console.Write("Въведи години опит: ");
                int years = int.Parse(Console.ReadLine());

                Employee employee = new Employee(name, salary, years);

                Console.WriteLine("\n--- Данни за служителя ---");
                Console.WriteLine($"Име: {employee.FullName}");
                Console.WriteLine($"Заплата: {employee.Salary} лв.");
                Console.WriteLine($"Години опит: {employee.YearsOfExperience}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
            }

            Console.WriteLine("\nExit...");
      
        }
    }
    
}
