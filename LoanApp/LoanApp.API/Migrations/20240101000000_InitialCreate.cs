using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LoanApp.API.Migrations;

public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id           = table.Column<int>(nullable: false).Annotation("Sqlite:Autoincrement", true),
                FullName     = table.Column<string>(nullable: false),
                Email        = table.Column<string>(nullable: false),
                PasswordHash = table.Column<string>(nullable: false),
                Phone        = table.Column<string>(nullable: false),
                Role         = table.Column<string>(nullable: false, defaultValue: "Applicant"),
                CreatedAt    = table.Column<DateTime>(nullable: false)
            },
            constraints: t => t.PrimaryKey("PK_Users", x => x.Id)
        );

        migrationBuilder.CreateTable(
            name: "LoanApplications",
            columns: table => new
            {
                Id               = table.Column<int>(nullable: false).Annotation("Sqlite:Autoincrement", true),
                UserId           = table.Column<int>(nullable: false),
                LoanType         = table.Column<string>(nullable: false),
                Amount           = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                TermMonths       = table.Column<int>(nullable: false),
                InterestRate     = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                MonthlyPayment   = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Purpose          = table.Column<string>(nullable: false),
                AnnualIncome     = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CreditScore      = table.Column<int>(nullable: false),
                EmploymentStatus = table.Column<string>(nullable: false),
                Status           = table.Column<int>(nullable: false),
                ReviewNotes      = table.Column<string>(nullable: true),
                ReviewedByUserId = table.Column<int>(nullable: true),
                ReviewedAt       = table.Column<DateTime>(nullable: true),
                AppliedAt        = table.Column<DateTime>(nullable: false),
                DisbursedAt      = table.Column<DateTime>(nullable: true)
            },
            constraints: t =>
            {
                t.PrimaryKey("PK_LoanApplications", x => x.Id);
                t.ForeignKey("FK_LoanApplications_Users_UserId", x => x.UserId, "Users", "Id", onDelete: ReferentialAction.Cascade);
            }
        );

        migrationBuilder.CreateTable(
            name: "LoanPayments",
            columns: table => new
            {
                Id                  = table.Column<int>(nullable: false).Annotation("Sqlite:Autoincrement", true),
                LoanApplicationId   = table.Column<int>(nullable: false),
                Amount              = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Principal           = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Interest            = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Balance             = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                DueDate             = table.Column<DateTime>(nullable: false),
                PaidDate            = table.Column<DateTime>(nullable: true),
                Status              = table.Column<int>(nullable: false)
            },
            constraints: t =>
            {
                t.PrimaryKey("PK_LoanPayments", x => x.Id);
                t.ForeignKey("FK_LoanPayments_LoanApplications_LoanApplicationId", x => x.LoanApplicationId, "LoanApplications", "Id", onDelete: ReferentialAction.Cascade);
            }
        );

        // Seed admin
        migrationBuilder.InsertData("Users", new[] { "Id","FullName","Email","PasswordHash","Phone","Role","CreatedAt" }, new object[] {
            1, "Admin User", "admin@loanapp.com",
            "$2a$11$8K1p/a0dP0b1Kj3Bc0B8pOhY3EWoL5xYQ9cJ.3n5Vfm.sGCktbQGy",
            "+1-555-0001", "Admin", new DateTime(2024,1,1,0,0,0,DateTimeKind.Utc)
        });
        migrationBuilder.InsertData("Users", new[] { "Id","FullName","Email","PasswordHash","Phone","Role","CreatedAt" }, new object[] {
            2, "Sarah Mitchell", "officer@loanapp.com",
            "$2a$11$8K1p/a0dP0b1Kj3Bc0B8pOhY3EWoL5xYQ9cJ.3n5Vfm.sGCktbQGy",
            "+1-555-0002", "Officer", new DateTime(2024,1,1,0,0,0,DateTimeKind.Utc)
        });
        migrationBuilder.InsertData("Users", new[] { "Id","FullName","Email","PasswordHash","Phone","Role","CreatedAt" }, new object[] {
            3, "James Carter", "james@example.com",
            "$2a$11$8K1p/a0dP0b1Kj3Bc0B8pOhY3EWoL5xYQ9cJ.3n5Vfm.sGCktbQGy",
            "+1-555-0003", "Applicant", new DateTime(2024,1,15,0,0,0,DateTimeKind.Utc)
        });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("LoanPayments");
        migrationBuilder.DropTable("LoanApplications");
        migrationBuilder.DropTable("Users");
    }
}
