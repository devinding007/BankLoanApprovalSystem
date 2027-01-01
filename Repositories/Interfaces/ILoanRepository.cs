
using BankLoanApprovalSystem.Models;
using BankLoanApprovalSystem.DTOs;
using BankLoanApprovalSystem.Enums;

namespace BankLoanApprovalSystem.Repositories.Interfaces
{
    public interface ILoanRepository
    {
        // 获取所有贷款申请
        List<Loan> GetAll();

        // 根据ID获取贷款申请
        Loan? GetById(int id);

        // 新增贷款申请
        Loan Add(Loan loan);

        // 更新贷款申请
        void Update(Loan loan);

        // 删除贷款申请
        void Delete(int id);

        // 新增：查询贷款列表 DTO
        List<LoanListResponse> GetAllForList();

        Task<PagedResponse<LoanListResponse>> GetPagedAsync(
            int pageNumber,
            int pageSize,
            LoanStatus? status,
            string? customerName,
            decimal? minAmount,
            decimal? maxAmount
        );
    }
}
