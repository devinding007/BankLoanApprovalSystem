
using BankLoanApprovalSystem.DTOs;
using BankLoanApprovalSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BankLoanApprovalSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoanController : ControllerBase
    {
        private readonly ILoanService _loanService;

        // 构造函数注入 Service
        public LoanController(ILoanService loanService)
        {
            _loanService = loanService;
        }

        // GET: api/loan
        [HttpGet]
        public async Task<IActionResult> GetAll(
            int pageNumber = 1,
            int pageSize = 10,
            string? status = null,
            string? customerName = null,
            decimal? minAmount = null,
            decimal? maxAmount = null)
        {
            if (pageNumber < 1 || pageSize < 1)
            {
                return BadRequest("Invalid pagination parameters.");
            }

            var loans = await _loanService.GetPagedAsync(
                pageNumber,
                pageSize,
                status,
                customerName,
                minAmount,
                maxAmount
            );

            return Ok(loans);
        }

        // GET: api/loan/1
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var loan = _loanService.GetById(id);

            

            return Ok(loan);
        }

        // POST: api/loan
        [HttpPost]
        public IActionResult Create(LoanCreateRequest request)
        {
            var loan = _loanService.Create(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = loan.Id },
                loan
            );
        }

        // PUT: api/loan/1
        [HttpPut("{id}")]
        public IActionResult Update(int id, LoanCreateRequest request)
        {
            var result = _loanService.Update(id, request);

            if (!result)
            {
                return BadRequest("Loan cannot be updated.");
            }

            return Ok("Loan updated successfully.");
        }

        // DELETE: api/loan/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = _loanService.Delete(id);

            if (!result)
            {
                return BadRequest("Loan cannot be deleted.");
            }

            return Ok("Loan deleted successfully.");
        }

        // POST: api/loan/1/submit
        [HttpPost("{id}/submit")]
        public IActionResult Submit(int id)
        {
            var result = _loanService.Submit(id);

            if (!result)
            {
                return BadRequest("Loan cannot be submitted.");
            }

            return Ok("Loan submitted successfully.");
        }

        // POST: api/loan/1/approve
        [HttpPost("{id}/approve")]
        public IActionResult Approve(int id)
        {
            var result = _loanService.Approve(id);

            if (!result)
            {
                return BadRequest("Loan cannot be approved.");
            }

            return Ok("Loan approved successfully.");
        }

        // POST: api/loan/1/reject
        [HttpPost("{id}/reject")]
        public IActionResult Reject(int id)
        {
            var result = _loanService.Reject(id);

            if (!result)
            {
                return BadRequest("Loan cannot be rejected.");
            }

            return Ok("Loan rejected successfully.");
        }

        
    }
}
