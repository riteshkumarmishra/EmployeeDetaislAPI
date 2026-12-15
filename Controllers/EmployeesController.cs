using EmployeeDetaislAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeDetaislAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
//this is test from my side
    private static readonly List<Employee> Employees =
    [
        new() { Id = 1, FirstName = "Amit", LastName = "Sharma", Email = "amit.sharma@company.com", Department = "Engineering", Designation = "Software Engineer", Salary = 75000 },
        new() { Id = 2, FirstName = "Priya", LastName = "Patel", Email = "priya.patel@company.com", Department = "Human Resources", Designation = "HR Manager", Salary = 82000 },
        new() { Id = 3, FirstName = "Rahul", LastName = "Verma", Email = "rahul.verma@company.com", Department = "Engineering", Designation = "Senior Developer", Salary = 95000 },
        new() { Id = 4, FirstName = "Sneha", LastName = "Reddy", Email = "sneha.reddy@company.com", Department = "Finance", Designation = "Accountant", Salary = 68000 },
        new() { Id = 5, FirstName = "Vikram", LastName = "Singh", Email = "vikram.singh@company.com", Department = "Sales", Designation = "Sales Executive", Salary = 62000 },
        new() { Id = 6, FirstName = "Ananya", LastName = "Iyer", Email = "ananya.iyer@company.com", Department = "Marketing", Designation = "Marketing Lead", Salary = 78000 },
        new() { Id = 7, FirstName = "Karan", LastName = "Mehta", Email = "karan.mehta@company.com", Department = "Engineering", Designation = "DevOps Engineer", Salary = 88000 },
        new() { Id = 8, FirstName = "Neha", LastName = "Gupta", Email = "neha.gupta@company.com", Department = "Support", Designation = "Support Specialist", Salary = 55000 },
        new() { Id = 9, FirstName = "Arjun", LastName = "Nair", Email = "arjun.nair@company.com", Department = "Product", Designation = "Product Manager", Salary = 105000 },
        new() { Id = 10, FirstName = "Divya", LastName = "Joshi", Email = "divya.joshi@company.com", Department = "Engineering", Designation = "QA Engineer", Salary = 70000 }
    ];

    /// <summary>
    /// Returns the list of all employees.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Employee>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Employee>> GetEmployees()
    {
        return Ok(Employees);
    }

    /// <summary>
    /// Returns a single employee by id.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Employee), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Employee> GetEmployee(int id)
    {
        var employee = Employees.FirstOrDefault(e => e.Id == id);
        if (employee is null)
        {
            return NotFound();
        }

        return Ok(employee);
    }
}
