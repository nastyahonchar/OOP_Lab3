using System;

class Employee
{
    public string Name;
    public double Salary;
    public string Position;
    public string Department;
    public string Email;
    public int Age;

    public Employee(string Name, double Salary, string Position, string Department)
    {
        this.Name = Name;
        this.Salary = Salary;
        this.Position = Position;
        this.Department = Department;
        Email = "n/a";
        Age = -1;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter number of employees:");
        int n = int.Parse(Console.ReadLine());
        List<Employee> employees = new List<Employee>();

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Enter employee {i + 1}:");
            string line = Console.ReadLine();
            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            string name = parts[0];
            double salary = double.Parse(parts[1]);
            string position = parts[2];
            string department = parts[3];

            Employee employee = new Employee(name, salary, position, department);

            if (parts.Length == 5)
            {
                string optional = parts[4];
                bool isNumber = true;
                for (int k = 0; k < optional.Length; k++)
                {
                    if (!char.IsDigit(optional[k]))
                    {
                        isNumber = false;
                        break;
                    }
                }
                if (isNumber)
                    employee.Age = int.Parse(optional);
                else
                    employee.Email = optional;
            }
            else if (parts.Length == 6)
            {
                employee.Email = parts[4];
                employee.Age = int.Parse(parts[5]);
            }

            employees.Add(employee);
        }

        List<string> departments = new List<string>();
        for (int i = 0; i < employees.Count; i++)
        {
            string dep = employees[i].Department;
            bool exists = false;
            for (int j = 0; j < departments.Count; j++)
            {
                if (departments[j] == dep)
                {
                    exists = true;
                    break;
                }
            }
            if (!exists)
                departments.Add(dep);
        }

        string bestDepartment = "";
        double bestAverage = 0;

        for (int i = 0; i < departments.Count; i++)
        {
            string dep = departments[i];
            double sum = 0;
            int count = 0;

            for (int j = 0; j < employees.Count; j++)
            {
                if (employees[j].Department == dep)
                {
                    sum += employees[j].Salary;
                    count++;
                }
            }

            double avg = sum / count;
            if (avg > bestAverage)
            {
                bestAverage = avg;
                bestDepartment = dep;
            }
        }

        Console.WriteLine($"Highest average salary: {bestDepartment}");
        List<Employee> bestEmployees = new List<Employee>();
        for (int i = 0; i < employees.Count; i++)
        {
            if (employees[i].Department == bestDepartment)
                bestEmployees.Add(employees[i]);
        }

        bestEmployees.Sort((a, b) => b.Salary.CompareTo(a.Salary));

        for (int i = 0; i < bestEmployees.Count; i++)
        {
            Employee e = bestEmployees[i];
            Console.WriteLine($"{e.Name} {e.Salary:F2} {e.Email} {e.Age}");
        }

    }
}
