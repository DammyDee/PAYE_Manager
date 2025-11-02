using System;
using System.ComponentModel.DataAnnotations;

namespace PayeManagerWebApp.Models;

public class Employer
{
    [Key]
    public required string EmployerId { get; set; }
    public required string CompanyName { get; set; }
    public required string RegistrationNumber { get; set; }
    public required string PasswordHash { get; set; }
}