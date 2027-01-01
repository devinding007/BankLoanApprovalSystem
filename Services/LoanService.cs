
using BankLoanApprovalSystem.DTOs;
using BankLoanApprovalSystem.Models;
using BankLoanApprovalSystem.Repositories.Interfaces;
using BankLoanApprovalSystem.Services.Interfaces;
using System.Threading.Tasks;
using BankLoanApprovalSystem.Exceptions;
using BankLoanApprovalSystem.Enums;
using Microsoft.EntityFrameworkCore;

namespace BankLoanApprovalSystem.Services
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepository;

        // 通过构造函数注入 Repository
        public LoanService(ILoanRepository loanRepository)
        {
            _loanRepository = loanRepository;
        }

        // 获取所有贷款申请
        public List<Loan> GetAll()
        {
            return _loanRepository.GetAll();
        }

        // 根据ID获取贷款申请
        public Loan GetById(int id)
        {
            var loan = _loanRepository.GetById(id);

            if (loan == null)
            {
                throw new BusinessException("Loan not found.", 404);
            }

            return loan;
        }

        // 创建贷款申请
        public Loan Create(LoanCreateRequest request)
        {
            var loan = new Loan
            {
                CustomerName = request.CustomerName,
                Amount = request.Amount,
                TermMonths = request.TermMonths,
                Purpose = request.Purpose,
                Status = LoanStatus.Draft
            };

            return _loanRepository.Add(loan);
        }

        // 更新贷款申请
        public bool Update(int id, LoanCreateRequest request)
        {
            var loan = _loanRepository.GetById(id);

            if (loan == null || loan.Status != LoanStatus.Draft)
            {
                return false;
            }

            loan.CustomerName = request.CustomerName;
            loan.Amount = request.Amount;
            loan.TermMonths = request.TermMonths;
            loan.Purpose = request.Purpose;

            _loanRepository.Update(loan);

            return true;
        }

        // 删除贷款申请
        public bool Delete(int id)
        {
            var loan = _loanRepository.GetById(id);

            if (loan == null || loan.Status != LoanStatus.Draft)
            {
                return false;
            }

            _loanRepository.Delete(id);

            return true;
        }

        // 提交贷款审批
        public bool Submit(int id)
        {
            var loan = _loanRepository.GetById(id);

            if (loan == null)
            {
                throw new BusinessException("Loan not found.", 404);
            }

            if (loan.Status != LoanStatus.Draft)
            {
                throw new BusinessException(
                    "Only Draft loans can be submitted.",
                    400
                );
            }

            loan.Status = LoanStatus.Pending;

            _loanRepository.Update(loan);

            return true;
        }

        // 审批通过
        public bool Approve(int id)
        {
            var loan = _loanRepository.GetById(id);

            if (loan == null || loan.Status != LoanStatus.Pending)
            {
                return false;
            }

            // 修改贷款状态
            loan.Status = LoanStatus.Approved;

            // 创建审批记录
            var approvalRecord = new ApprovalRecord
            {
                LoanId = loan.Id,
                ApproverName = "Admin",
                Action = "Approved",

                Comment = "Approved by senior manager.",
                CreatedAt = DateTime.UtcNow
            };

            // 添加审批记录到贷款对象
            loan.ApprovalRecords.Add(approvalRecord);

            try
                {
                    // 保存数据库
                    _loanRepository.Update(loan);

                    return true;
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw new BusinessException(
                        "This loan has already been processed by another user.",
                        409
                    );
                }

             
        }

        // 审批驳回
        public bool Reject(int id)
        {
            var loan = _loanRepository.GetById(id);

            if (loan == null || loan.Status != LoanStatus.Pending)
            {
                return false;
            }

            loan.Status = LoanStatus.Rejected;

            _loanRepository.Update(loan);

            return true;
        }

        public List<LoanListResponse> GetAllForList()
        {
            return _loanRepository.GetAllForList();
        }
        public async Task<PagedResponse<LoanListResponse>> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? status,
            string? customerName,
            decimal? minAmount,
            decimal? maxAmount)
        {
            // 1. 检查金额范围
            if (minAmount.HasValue && maxAmount.HasValue
                && minAmount.Value > maxAmount.Value)
            {
                throw new BusinessException(
                    "Minimum amount cannot exceed maximum amount.",
                    400
                );
            }

            // 2. 将字符串状态转换为枚举
            LoanStatus? parsedStatus = null;

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (!Enum.TryParse<LoanStatus>(
                        status,
                        true,
                        out var parsed)
                    || !Enum.IsDefined(typeof(LoanStatus), parsed))
                {
                    throw new BusinessException(
                        "Invalid loan status.",
                        400
                    );
                }

                parsedStatus = parsed;
            }

            // 3. 调用 Repository 执行查询
            return await _loanRepository.GetPagedAsync(
                pageNumber,
                pageSize,
                parsedStatus,
                customerName,
                minAmount,
                maxAmount
            );
        }
    }
}
