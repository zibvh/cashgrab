using System.Security.Claims;
using LoanApp.API.DTOs;
using LoanApp.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoanApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LoansController : ControllerBase
{
    private readonly ILoanService _loans;
    public LoansController(ILoanService loans) => _loans = loans;

    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string GetRole() =>
        User.FindFirstValue(ClaimTypes.Role)!;

    // GET /api/loans - All loans (Officer/Admin) or own loans (Applicant)
    [HttpGet]
    public async Task<IActionResult> GetLoans([FromQuery] string? status = null)
    {
        var role = GetRole();
        if (role is "Officer" or "Admin")
            return Ok(await _loans.GetAllApplicationsAsync(status));

        return Ok(await _loans.GetUserApplicationsAsync(GetUserId()));
    }

    // GET /api/loans/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetLoan(int id)
    {
        var loan = await _loans.GetApplicationDetailAsync(id);
        if (loan == null) return NotFound();

        // Applicants can only see their own loans
        if (GetRole() == "Applicant")
        {
            var userId = GetUserId();
            // We need to verify ownership — re-check via summary
            var myLoans = await _loans.GetUserApplicationsAsync(userId);
            if (!myLoans.Any(l => l.Id == id))
                return Forbid();
        }
        return Ok(loan);
    }

    // POST /api/loans
    [HttpPost]
    [Authorize(Roles = "Applicant")]
    public async Task<IActionResult> Apply(CreateLoanRequest req)
    {
        var loan = await _loans.CreateApplicationAsync(GetUserId(), req);
        return CreatedAtAction(nameof(GetLoan), new { id = loan.Id }, loan);
    }

    // PUT /api/loans/{id}/review
    [HttpPut("{id:int}/review")]
    [Authorize(Roles = "Officer,Admin")]
    public async Task<IActionResult> Review(int id, ReviewLoanRequest req)
    {
        var loan = await _loans.ReviewApplicationAsync(id, GetUserId(), req);
        if (loan == null) return NotFound();
        return Ok(new { message = $"Loan {req.Action}d successfully.", loanId = loan.Id, status = loan.Status.ToString() });
    }

    // PUT /api/loans/{id}/disburse
    [HttpPut("{id:int}/disburse")]
    [Authorize(Roles = "Officer,Admin")]
    public async Task<IActionResult> Disburse(int id)
    {
        var loan = await _loans.DisburseAsync(id);
        if (loan == null) return BadRequest(new { message = "Loan must be in Approved status to disburse." });
        return Ok(new { message = "Loan disbursed and payment schedule generated.", loanId = loan.Id });
    }

    // POST /api/loans/{id}/payments/{paymentId}
    [HttpPost("{id:int}/payments/{paymentId:int}")]
    public async Task<IActionResult> MakePayment(int id, int paymentId)
    {
        var payment = await _loans.MakePaymentAsync(id, paymentId);
        if (payment == null) return BadRequest(new { message = "Payment not found or already paid." });
        return Ok(new { message = "Payment recorded successfully.", paymentId = payment.Id });
    }

    // GET /api/loans/dashboard
    [HttpGet("dashboard")]
    [Authorize(Roles = "Officer,Admin")]
    public async Task<IActionResult> Dashboard()
    {
        return Ok(await _loans.GetDashboardStatsAsync());
    }
}
