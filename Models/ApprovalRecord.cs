namespace BankLoanApprovalSystem.Models
{
    public class ApprovalRecord
    {
        public int Id { get; set; }

        // 贷款外键
        public int LoanId { get; set; }

        // 贷款导航属性
        public Loan Loan { get; set; } = null!;

        // 审批人
        public string ApproverName { get; set; } = string.Empty;

        // 审批操作
        public string Action { get; set; } = string.Empty;

        // 审批意见
        public string Comment { get; set; } = string.Empty;

        // 操作时间
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}