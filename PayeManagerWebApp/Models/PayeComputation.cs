using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace PayeManagerWebApp.Models;

public class PayeComputation
{
    public required string PayeComputationId { get; set; }
    public string? Designation { get; set; }
    public string EmployeeId { get; set; }
    public Employee Employee { get; set; }
    public required double TotalIncome { get; set; }
}
