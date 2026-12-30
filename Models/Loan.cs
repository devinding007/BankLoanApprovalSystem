
using BankLoanApprovalSystem.Enums;

namespace BankLoanApprovalSystem.Models
{
    public class Loan
    {
        // 贷款申请ID
        public int Id { get; set; }


        // 客户外键
        public int? CustomerId { get; set; }

        // 客户导航属性
        public Customer? Customer { get; set; }

        // 审批记录集合导航属性
        public ICollection<ApprovalRecord> ApprovalRecords { get; set; }
            = new List<ApprovalRecord>();


        // 客户姓名
        public string CustomerName { get; set; } = string.Empty;

        // 贷款金额
        public decimal Amount { get; set; }

        // 贷款期限（月）
        public int TermMonths { get; set; }

        // 贷款用途
        public string Purpose { get; set; } = string.Empty;

        // 申请状态
        public LoanStatus Status { get; set; } = LoanStatus.Draft;
    }
}
