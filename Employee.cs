namespace ConsoleApp1322;

// Entity 1: Employee
public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public Department Department { get; set; }
    public decimal Salary { get; set; }
    public int YearsOfExperience { get; set; }
    public bool IsRemote { get; set; }
    public DateTime HireDate { get; set; }
    public int? ManagerId { get; set; }
    public bool IsActive { get; set; }
}
