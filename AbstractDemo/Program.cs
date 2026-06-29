//declare enum for employeeType
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

enum EmployeeType
{
    Manager ,
    Developer,
    Designer,
}
//struct for employee
struct Employee
{
    public int Id; //Field
    public string Name;
}
interface IPayment
{
    public void Pay();
}
//Abstract class
abstract class Person
{
    public abstract void Work();
}
//derive class
class Developer: Person ,IPayment
{
    public void Pay()
    {
        Console.WriteLine("salary paid rs 50k");
    }
    public override void Work()
    {
        Console.WriteLine("Developer is writting code");
    }
}
//sealed class
public sealed class Company
{
    public void Show()
    {
        Console.WriteLine("This is  sealed class");
    }
}
class Program
{
    public static  void Main ()
    {
        Employee employee;

        employee.Id = 101;
        employee.Name = "prashansa";
        Console.WriteLine($"Employee Id is { employee.Id } and Name is { employee.Name }");
        //enum
        EmployeeType employeeType = EmployeeType.Developer;
        Console.WriteLine("Employe Type:" + employeeType);

        //Abstract + Interface
        Developer dev = new Developer();
        dev.Work();
        dev.Pay();
        //sealed class
        Company company = new Company();
        company.Show();
        Console.WriteLine("program has been terminate");
        
    }
}