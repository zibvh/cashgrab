namespace LoanApp.API.DTOs;

// Auth
public record RegisterRequest(string FullName, string Email, string Password, string Phone);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, string FullName, string Email, string Role, int UserId);

// Loan Application
public record CreateLoanRequest(
    string LoanType,
    decimal Amount,
    int TermMonths,
    string Purpose,
    decimal AnnualIncome,
    int CreditScore,
    string EmploymentStatus
);

public record ReviewLoanRequest(string Action, string? Notes); // Action: approve | reject | review

public record LoanSummaryDto(
    int Id,
    string LoanType,
    decimal Amount,
    int TermMonths,
    decimal InterestRate,
    decimal MonthlyPayment,
    string Status,
    string ApplicantName,
    string ApplicantEmail,
    DateTime AppliedAt,
    DateTime? ReviewedAt,
    string? ReviewNotes
);

public record LoanDetailDto(
    int Id,
    string LoanType,
    decimal Amount,
    int TermMonths,
    decimal InterestRate,
    decimal MonthlyPayment,
    string Purpose,
    decimal AnnualIncome,
    int CreditScore,
    string EmploymentStatus,
    string Status,
    string ApplicantName,
    string ApplicantEmail,
    string ApplicantPhone,
    DateTime AppliedAt,
    DateTime? ReviewedAt,
    string? ReviewNotes,
    DateTime? DisbursedAt,
    List<PaymentDto> Payments
);

public record PaymentDto(
    int Id,
    decimal Amount,
    decimal Principal,
    decimal Interest,
    decimal Balance,
    DateTime DueDate,
    DateTime? PaidDate,
    string Status
);

public record DashboardStatsDto(
    int TotalApplications,
    int PendingApplications,
    int ApprovedApplications,
    int RejectedApplications,
    int ActiveLoans,
    decimal TotalDisbursed,
    decimal TotalOutstanding,
    decimal CollectionRate
);
