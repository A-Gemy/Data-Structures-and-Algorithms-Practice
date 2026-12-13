using System;
using System.Collections.Generic;

namespace Hierarchical_Employee_Management
{
    class Program
    {
        class Employee
        {
            public string Name { get; }
            public string Position { get; }

            private readonly List<Employee> _subordinates 
                = new List<Employee>();

            public Employee(string name, string position)
            {
                Name = name;
                Position = position;
            }

            public void AddSubordinate(Employee employee)
            {
                if (employee == null)
                    throw new ArgumentNullException(nameof(employee));

                _subordinates.Add(employee);
            }

            public void Print(int depth = 0)
            {
                Console.Write(new string(' ', depth * 3));

                Console.WriteLine($"- {Position}: {Name}");

                foreach (var child in _subordinates)
                {
                    child.Print(depth + 1); // Recursively print child nodes
                }
            }
        }

        static void Main()
        {
            // CEO
            var ceo = new Employee("Sarah", "CEO");

            // Technology Department
            var cto = new Employee("Omar", "CTO");

            var engineeringManager = new Employee("Lina", "Engineering Manager");
            var itManager = new Employee("Karim", "IT Manager");

            var backendDeveloper = new Employee("Ali", "Backend Developer");
            var frontendDeveloper = new Employee("Nour", "Frontend Developer");
            var systemAdmin = new Employee("Hany", "System Administrator");

            engineeringManager.AddSubordinate(backendDeveloper);
            engineeringManager.AddSubordinate(frontendDeveloper);

            itManager.AddSubordinate(systemAdmin);

            cto.AddSubordinate(engineeringManager);
            cto.AddSubordinate(itManager);

            // Finance Department
            var cfo = new Employee("Mona", "CFO");

            var accountingManager = new Employee("Salma", "Accounting Manager");
            var accountant = new Employee("Yara", "Accountant");

            accountingManager.AddSubordinate(accountant);
            cfo.AddSubordinate(accountingManager);

            // Human Resources Department
            var hrDirector = new Employee("Ahmed", "HR Director");
            var recruiter = new Employee("Farah", "Recruiter");

            hrDirector.AddSubordinate(recruiter);

            // Build Company Hierarchy
            ceo.AddSubordinate(cto);
            ceo.AddSubordinate(cfo);
            ceo.AddSubordinate(hrDirector);

            // Display Hierarchy
            Console.WriteLine("Company Hierarchy:\n");
            ceo.Print();


            Console.ReadKey();
        }
    }
}
