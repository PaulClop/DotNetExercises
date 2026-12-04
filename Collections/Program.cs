namespace Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var employees = new List<Employee>() { new Employee(1, "John", "Smith", 30) };

            employees.Add(new Employee(2, "Maria", "Popescu", 28));
            employees.Add(new Employee(3, "Alex", "Brown", 41));

            DisplayList(employees);
            Console.WriteLine();

            var employeeToBeDeleted = employees.Where(e => e.EmployeeId == 1).First();
            if(employeeToBeDeleted != null ) 
                employees.Remove(employeeToBeDeleted);

            DisplayList( employees );
            
        }

        static void DisplayList(List<Employee> employees)
        {
            foreach (var e in employees)
            {
                Console.WriteLine($"{e.EmployeeId} - {e.EmployeeFirstName} {e.EmployeeLastName}, {e.EmployeeAge}");
            }
        }
    }
}
