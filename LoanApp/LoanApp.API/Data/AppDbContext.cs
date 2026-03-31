using LoanApp.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LoanApp.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<LoanApplication> LoanApplications => Set<LoanApplication>();
    public DbSet<LoanPayment> LoanPayments => Set<LoanPayment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LoanApplication>()
            .Property(l => l.Amount).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<LoanApplication>()
            .Property(l => l.InterestRate).HasColumnType("decimal(5,2)");
        modelBuilder.Entity<LoanApplication>()
            .Property(l => l.MonthlyPayment).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<LoanApplication>()
            .Property(l => l.AnnualIncome).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<LoanPayment>()
            .Property(p => p.Amount).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<LoanPayment>()
            .Property(p => p.Principal).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<LoanPayment>()
            .Property(p => p.Interest).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<LoanPayment>()
            .Property(p => p.Balance).HasColumnType("decimal(18,2)");

        // Seed admin user
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = 1,
            FullName = "Admin User",
            Email = "admin@loanapp.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Phone = "+1-555-0001",
            Role = "Admin",
            CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        },
        new User
        {
            Id = 2,
            FullName = "Sarah Mitchell",
            Email = "officer@loanapp.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Officer@123"),
            Phone = "+1-555-0002",
            Role = "Officer",
            CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        },
        new User
        {
            Id = 3,
            FullName = "James Carter",
            Email = "james@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
            Phone = "+1-555-0003",
            Role = "Applicant",
            CreatedAt = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc)
        });
    }
}
