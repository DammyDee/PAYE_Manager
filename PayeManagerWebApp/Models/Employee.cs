using System;
using System.ComponentModel.DataAnnotations;

namespace PayeManagerWebApp.Models;

public class Employee
{
    [Key]
    public required string EmployeeId { get; set; }
    public required string NationalIdentityNumber { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string PhoneNumber { get; set; }
    public required string Email { get; set; }
    public string EmployerId { get; set; }
    public Employer Employer { get; set; }
}
