using System.ComponentModel.DataAnnotations;

namespace PayeManagerWebApp.Models;

public class Employer
{
    [Key]
    [Display(Name = "Employer ID:")]
    public required string EmployerId { get; set; }
    [Display(Name = "Company Name:")]
    public required string CompanyName { get; set; }
    [Display(Name = "Reg. Number:")]
    public required string RegistrationNumber { get; set; }
    public required string PasswordHash { get; set; }
}