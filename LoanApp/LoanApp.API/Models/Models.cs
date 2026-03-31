namespace LoanApp.API.Models;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Role { get; set; } = "Applicant"; // Applicant | Officer | Admin
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<LoanApplication> Applications { get; set; } = new List<LoanApplication>();
}

public class LoanApplication
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public string LoanType { get; set; } = string.Empty;   // Personal | Home | Auto | Business
    public decimal Amount { get; set; }
    public int TermMonths { get; set; }
    public decimal InterestRate { get; set; }
    public decimal MonthlyPayment { get; set; }

    public string Purpose { get; set; } = string.Empty;
    public decimal AnnualIncome { get; set; }
    public int CreditScore { get; set; }
    public string EmploymentStatus { get; set; } = string.Empty;

    public LoanStatus Status { get; set; } = LoanStatus.Pending;
    public string? ReviewNotes { get; set; }
    public int? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }

    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DisbursedAt { get; set; }

    public ICollection<LoanPayment> Payments { get; set; } = new List<LoanPayment>();
}

public enum LoanStatus
{
    Pending,
    UnderReview,
    Approved,
    Rejected,
    Disbursed,
    Active,
    Closed
}

public class LoanPayment
{
    public int Id { get; set; }
    public int LoanApplicationId { get; set; }
    public LoanApplication LoanApplication { get; set; } = null!;

    public decimal Amount { get; set; }
    public decimal Principal { get; set; }
    public decimal Interest { get; set; }
    public decimal Balance { get; set; }

    public DateTime DueDate { get; set; }
    public DateTime? PaidDate { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Upcoming;
}

public enum PaymentStatus
{
    Upcoming,
    Paid,
    Overdue,
    Partial
}
