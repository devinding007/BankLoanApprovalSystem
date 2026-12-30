using System.ComponentModel.DataAnnotations;

namespace BankLoanApprovalSystem.DTOs
{
    public class LoanCreateRequest
    {
        [Required(ErrorMessage = "Customer name is required.")]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [Range(1, 100000000,
            ErrorMessage = "Loan amount must be between 1 and 100000000.")]
        public decimal Amount { get; set; }

        [Range(1, 360,
            ErrorMessage = "Loan term must be between 1 and 360 months.")]
        public int TermMonths { get; set; }

        [Required(ErrorMessage = "Loan purpose is required.")]
        [StringLength(200)]
        public string Purpose { get; set; } = string.Empty;
    }
}