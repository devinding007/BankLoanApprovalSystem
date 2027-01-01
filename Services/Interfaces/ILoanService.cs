
using BankLoanApprovalSystem.DTOs;
using BankLoanApprovalSystem.Models;
using System.Threading.Tasks;

namespace BankLoanApprovalSystem.Services.Interfaces
{
    public interface ILoanService
    {
        // 获取所有贷款申请
        List<Loan> GetAll();

        // 根据ID获取贷款申请
        Loan GetById(int id);

        // 创建贷款申请
        Loan Create(LoanCreateRequest request);

        // 更新贷款申请
        bool Update(int id, LoanCreateRequest request);

        // 删除贷款申请
        bool Delete(int id);

        // 提交贷款审批
        bool Submit(int id);

        // 审批通过
        bool Approve(int id);

        // 审批驳回
        bool Reject(int id);

        // 新增：贷款列表 DTO 查询
        List<LoanListResponse> GetAllForList();

        Task<PagedResponse<LoanListResponse>> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? status,
            string? customerName,
            decimal? minAmount,
            decimal? maxAmount
        );
    }
}
