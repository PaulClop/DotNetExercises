namespace Collections;

public class Employee
{
    public int EmployeeId { get; set; }
    public string EmployeeFirstName { get; set; } = "";
    public string EmployeeLastName { get; set; } = "";
    public int EmployeeAge { get; set; }

    public Employee(int employeeId, string employeeFirstName, string employeeLastName, int employeeAge)
    {
        EmployeeId = employeeId;
        EmployeeFirstName = employeeFirstName;
        EmployeeLastName = employeeLastName;
        EmployeeAge = employeeAge;
    }
}
