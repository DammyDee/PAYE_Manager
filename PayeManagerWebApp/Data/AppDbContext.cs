using System;
using Microsoft.EntityFrameworkCore;
using PayeManagerWebApp.Models;

namespace PayeManagerWebApp.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    DbSet<Employer> Employers { get; set; }
    DbSet<PayeComputation> PayeComputations { get; set; }
    DbSet<Employee> Employees { get; set; }
}
