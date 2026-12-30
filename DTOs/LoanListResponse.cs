namespace BankLoanApprovalSystem.DTOs
{
    public class LoanListResponse
    {
        public int LoanId { get; set; }

        public string CustomerName { get; set; }
            = string.Empty;

        public decimal Amount { get; set; }

        public string Status { get; set; }
            = string.Empty;
    }
}