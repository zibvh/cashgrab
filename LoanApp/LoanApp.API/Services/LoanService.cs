using LoanApp.API.Data;
using LoanApp.API.DTOs;
using LoanApp.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LoanApp.API.Services;

public interface ILoanService
{
    Task<LoanApplication> CreateApplicationAsync(int userId, CreateLoanRequest request);
    Task<List<LoanSummaryDto>> GetAllApplicationsAsync(string? status = null);
    Task<List<LoanSummaryDto>> GetUserApplicationsAsync(int userId);
    Task<LoanDetailDto?> GetApplicationDetailAsync(int id);
    Task<LoanApplication?> ReviewApplicationAsync(int id, int reviewerId, ReviewLoanRequest request);
    Task<LoanApplication?> DisburseAsync(int id);
    Task<LoanPayment?> MakePaymentAsync(int loanId, int paymentId);
    Task<DashboardStatsDto> GetDashboardStatsAsync();
}

public class LoanService : ILoanService
{
    private readonly AppDbContext _db;
    private static readonly Dictionary<string, (decimal Rate, int MinTerm, int MaxTerm)> LoanTypeConfig = new()
    {
        ["Personal"]  = (12.5m, 6,  60),
        ["Home"]      = (7.5m,  60, 360),
        ["Auto"]      = (9.0m,  12, 84),
        ["Business"]  = (11.0m, 12, 120)
    };

    public LoanService(AppDbContext db) => _db = db;

    private static decimal CalculateMonthlyPayment(decimal principal, decimal annualRate, int months)
    {
        var r = annualRate / 100m / 12m;
        if (r == 0) return principal / months;
        var factor = (double)(r * (decimal)Math.Pow((double)(1 + r), months));
        var divisor = (double)((decimal)Math.Pow((double)(1 + r), months) - 1);
        return Math.Round(principal * (decimal)(factor / divisor), 2);
    }

    private static decimal DetermineRate(string loanType, int creditScore, decimal income)
    {
        var (baseRate, _, _) = LoanTypeConfig.GetValueOrDefault(loanType, (13m, 6, 60));
        // Adjust rate based on credit score
        var adjustment = creditScore switch
        {
            >= 750 => -1.5m,
            >= 700 => -0.5m,
            >= 650 => 0m,
            >= 600 => 1.5m,
            _      => 3.0m
        };
        return Math.Max(3m, baseRate + adjustment);
    }

    public async Task<LoanApplication> CreateApplicationAsync(int userId, CreateLoanRequest req)
    {
        var rate = DetermineRate(req.LoanType, req.CreditScore, req.AnnualIncome);
        var monthly = CalculateMonthlyPayment(req.Amount, rate, req.TermMonths);

        var loan = new LoanApplication
        {
            UserId = userId,
            LoanType = req.LoanType,
            Amount = req.Amount,
            TermMonths = req.TermMonths,
            InterestRate = rate,
            MonthlyPayment = monthly,
            Purpose = req.Purpose,
            AnnualIncome = req.AnnualIncome,
            CreditScore = req.CreditScore,
            EmploymentStatus = req.EmploymentStatus,
            Status = LoanStatus.Pending
        };

        _db.LoanApplications.Add(loan);
        await _db.SaveChangesAsync();
        return loan;
    }

    public async Task<List<LoanSummaryDto>> GetAllApplicationsAsync(string? status = null)
    {
        var query = _db.LoanApplications
            .Include(l => l.User)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<LoanStatus>(status, true, out var s))
            query = query.Where(l => l.Status == s);

        return await query
            .OrderByDescending(l => l.AppliedAt)
            .Select(l => ToSummary(l))
            .ToListAsync();
    }

    public async Task<List<LoanSummaryDto>> GetUserApplicationsAsync(int userId) =>
        await _db.LoanApplications
            .Include(l => l.User)
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.AppliedAt)
            .Select(l => ToSummary(l))
            .ToListAsync();

    public async Task<LoanDetailDto?> GetApplicationDetailAsync(int id)
    {
        var loan = await _db.LoanApplications
            .Include(l => l.User)
            .Include(l => l.Payments)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (loan == null) return null;

        return new LoanDetailDto(
            loan.Id, loan.LoanType, loan.Amount, loan.TermMonths,
            loan.InterestRate, loan.MonthlyPayment, loan.Purpose,
            loan.AnnualIncome, loan.CreditScore, loan.EmploymentStatus,
            loan.Status.ToString(), loan.User.FullName, loan.User.Email,
            loan.User.Phone, loan.AppliedAt, loan.ReviewedAt, loan.ReviewNotes,
            loan.DisbursedAt,
            loan.Payments.OrderBy(p => p.DueDate).Select(p => new PaymentDto(
                p.Id, p.Amount, p.Principal, p.Interest, p.Balance,
                p.DueDate, p.PaidDate, p.Status.ToString()
            )).ToList()
        );
    }

    public async Task<LoanApplication?> ReviewApplicationAsync(int id, int reviewerId, ReviewLoanRequest req)
    {
        var loan = await _db.LoanApplications.FindAsync(id);
        if (loan == null) return null;

        loan.Status = req.Action.ToLower() switch
        {
            "approve" => LoanStatus.Approved,
            "reject"  => LoanStatus.Rejected,
            "review"  => LoanStatus.UnderReview,
            _         => loan.Status
        };
        loan.ReviewedByUserId = reviewerId;
        loan.ReviewedAt = DateTime.UtcNow;
        loan.ReviewNotes = req.Notes;

        await _db.SaveChangesAsync();
        return loan;
    }

    public async Task<LoanApplication?> DisburseAsync(int id)
    {
        var loan = await _db.LoanApplications.FindAsync(id);
        if (loan == null || loan.Status != LoanStatus.Approved) return null;

        loan.Status = LoanStatus.Active;
        loan.DisbursedAt = DateTime.UtcNow;

        // Generate amortization schedule
        var balance = loan.Amount;
        var monthlyRate = loan.InterestRate / 100m / 12m;
        var dueDate = DateTime.UtcNow.AddMonths(1);

        for (int i = 0; i < loan.TermMonths; i++)
        {
            var interest = Math.Round(balance * monthlyRate, 2);
            var principal = Math.Round(loan.MonthlyPayment - interest, 2);
            if (i == loan.TermMonths - 1) principal = balance; // last payment settles remaining
            balance = Math.Round(balance - principal, 2);

            _db.LoanPayments.Add(new LoanPayment
            {
                LoanApplicationId = loan.Id,
                Amount = loan.MonthlyPayment,
                Principal = principal,
                Interest = interest,
                Balance = Math.Max(0, balance),
                DueDate = dueDate.AddMonths(i),
                Status = PaymentStatus.Upcoming
            });
        }

        await _db.SaveChangesAsync();
        return loan;
    }

    public async Task<LoanPayment?> MakePaymentAsync(int loanId, int paymentId)
    {
        var payment = await _db.LoanPayments
            .Include(p => p.LoanApplication)
            .FirstOrDefaultAsync(p => p.Id == paymentId && p.LoanApplicationId == loanId);

        if (payment == null || payment.Status == PaymentStatus.Paid) return null;

        payment.Status = PaymentStatus.Paid;
        payment.PaidDate = DateTime.UtcNow;

        // Check if all payments done
        var allPaid = await _db.LoanPayments
            .Where(p => p.LoanApplicationId == loanId && p.Id != paymentId)
            .AllAsync(p => p.Status == PaymentStatus.Paid);

        if (allPaid)
            payment.LoanApplication.Status = LoanStatus.Closed;

        await _db.SaveChangesAsync();
        return payment;
    }

    public async Task<DashboardStatsDto> GetDashboardStatsAsync()
    {
        var apps = await _db.LoanApplications.ToListAsync();
        var payments = await _db.LoanPayments.ToListAsync();

        var totalDisbursed = apps.Where(a => a.Status is LoanStatus.Active or LoanStatus.Closed)
                                 .Sum(a => a.Amount);
        var paid = payments.Where(p => p.Status == PaymentStatus.Paid).Sum(p => p.Principal);
        var outstanding = totalDisbursed - paid;
        var duePayments = payments.Where(p => p.Status is PaymentStatus.Upcoming or PaymentStatus.Paid or PaymentStatus.Overdue).Count();
        var paidPayments = payments.Count(p => p.Status == PaymentStatus.Paid);
        var collectionRate = duePayments > 0 ? Math.Round((decimal)paidPayments / duePayments * 100, 1) : 0;

        return new DashboardStatsDto(
            apps.Count,
            apps.Count(a => a.Status == LoanStatus.Pending),
            apps.Count(a => a.Status is LoanStatus.Approved or LoanStatus.Disbursed),
            apps.Count(a => a.Status == LoanStatus.Rejected),
            apps.Count(a => a.Status == LoanStatus.Active),
            totalDisbursed,
            Math.Max(0, outstanding),
            collectionRate
        );
    }

    private static LoanSummaryDto ToSummary(LoanApplication l) => new(
        l.Id, l.LoanType, l.Amount, l.TermMonths, l.InterestRate, l.MonthlyPayment,
        l.Status.ToString(), l.User.FullName, l.User.Email,
        l.AppliedAt, l.ReviewedAt, l.ReviewNotes
    );
}
