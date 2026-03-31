using LoanApp.API.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable
namespace LoanApp.API.Migrations;

[DbContext(typeof(AppDbContext))]
partial class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.0");

        modelBuilder.Entity("LoanApp.API.Models.User", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<string>("FullName").IsRequired().HasColumnType("TEXT");
            b.Property<string>("Email").IsRequired().HasColumnType("TEXT");
            b.Property<string>("PasswordHash").IsRequired().HasColumnType("TEXT");
            b.Property<string>("Phone").IsRequired().HasColumnType("TEXT");
            b.Property<string>("Role").IsRequired().HasDefaultValue("Applicant").HasColumnType("TEXT");
            b.Property<DateTime>("CreatedAt").HasColumnType("TEXT");
            b.HasKey("Id");
            b.ToTable("Users");
        });

        modelBuilder.Entity("LoanApp.API.Models.LoanApplication", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<int>("UserId").HasColumnType("INTEGER");
            b.Property<string>("LoanType").IsRequired().HasColumnType("TEXT");
            b.Property<decimal>("Amount").HasColumnType("decimal(18,2)");
            b.Property<int>("TermMonths").HasColumnType("INTEGER");
            b.Property<decimal>("InterestRate").HasColumnType("decimal(5,2)");
            b.Property<decimal>("MonthlyPayment").HasColumnType("decimal(18,2)");
            b.Property<string>("Purpose").IsRequired().HasColumnType("TEXT");
            b.Property<decimal>("AnnualIncome").HasColumnType("decimal(18,2)");
            b.Property<int>("CreditScore").HasColumnType("INTEGER");
            b.Property<string>("EmploymentStatus").IsRequired().HasColumnType("TEXT");
            b.Property<int>("Status").HasColumnType("INTEGER");
            b.Property<string>("ReviewNotes").HasColumnType("TEXT");
            b.Property<int?>("ReviewedByUserId").HasColumnType("INTEGER");
            b.Property<DateTime?>("ReviewedAt").HasColumnType("TEXT");
            b.Property<DateTime>("AppliedAt").HasColumnType("TEXT");
            b.Property<DateTime?>("DisbursedAt").HasColumnType("TEXT");
            b.HasKey("Id");
            b.HasIndex("UserId");
            b.ToTable("LoanApplications");
        });

        modelBuilder.Entity("LoanApp.API.Models.LoanPayment", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<int>("LoanApplicationId").HasColumnType("INTEGER");
            b.Property<decimal>("Amount").HasColumnType("decimal(18,2)");
            b.Property<decimal>("Principal").HasColumnType("decimal(18,2)");
            b.Property<decimal>("Interest").HasColumnType("decimal(18,2)");
            b.Property<decimal>("Balance").HasColumnType("decimal(18,2)");
            b.Property<DateTime>("DueDate").HasColumnType("TEXT");
            b.Property<DateTime?>("PaidDate").HasColumnType("TEXT");
            b.Property<int>("Status").HasColumnType("INTEGER");
            b.HasKey("Id");
            b.HasIndex("LoanApplicationId");
            b.ToTable("LoanPayments");
        });

        modelBuilder.Entity("LoanApp.API.Models.LoanApplication", b =>
            b.HasOne("LoanApp.API.Models.User", "User")
             .WithMany("Applications").HasForeignKey("UserId").OnDelete(DeleteBehavior.Cascade).IsRequired());

        modelBuilder.Entity("LoanApp.API.Models.LoanPayment", b =>
            b.HasOne("LoanApp.API.Models.LoanApplication", "LoanApplication")
             .WithMany("Payments").HasForeignKey("LoanApplicationId").OnDelete(DeleteBehavior.Cascade).IsRequired());
    }
}
