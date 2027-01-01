
using BankLoanApprovalSystem.Models;
using BankLoanApprovalSystem.Repositories.Interfaces;
using BankLoanApprovalSystem.Data;
using Microsoft.EntityFrameworkCore;
using BankLoanApprovalSystem.DTOs;
using System.Threading.Tasks;
using BankLoanApprovalSystem.Enums;

namespace BankLoanApprovalSystem.Repositories
{
    public class LoanRepository : ILoanRepository
    {
        // 暂时使用内存集合保存数据
        //private readonly List<Loan> _loans = new List<Loan>();

        private readonly ApplicationDbContext _context;

        public LoanRepository(ApplicationDbContext context)
        {
            _context = context;
        }


       

        // 获取所有贷款申请
        public List<Loan> GetAll()
        {
            return _context.Loans.ToList();
        }

        // 根据ID获取贷款申请
        public Loan? GetById(int id)
        {
            return _context.Loans
                .Include(x => x.Customer)
                .Include(x => x.ApprovalRecords)
                .FirstOrDefault(x => x.Id == id);
        }

        // 新增贷款申请
        public Loan Add(Loan loan)
        {
            _context.Loans.Add(loan);
            _context.SaveChanges();
            return loan;
        }

        // 更新贷款申请
        public void Update(Loan loan)
        {
             _context.Loans.Update(loan);
            _context.SaveChanges();
        }

        // 删除贷款申请
        public void Delete(int id)
        {
            var loan = _context.Loans.Find(id);

            if (loan != null)
            {
                _context.Loans.Remove(loan);
                _context.SaveChanges();
            }
        }
        public List<LoanListResponse> GetAllForList()
        {
            return _context.Loans
                .OrderBy(x => x.Id)
                .Select(x => new LoanListResponse
                {
                    LoanId = x.Id,

                    CustomerName = x.Customer != null
                        ? x.Customer.Name
                        : x.CustomerName,

                    Amount = x.Amount,

                    Status = x.Status.ToString()
                })
                .ToList();
        }

        public async Task<PagedResponse<LoanListResponse>> GetPagedAsync(
            int pageNumber,
            int pageSize,
            LoanStatus? status,
            string? customerName,
            decimal? minAmount,
            decimal? maxAmount)
        {
            // 1. 创建基础查询
            var query = _context.Loans.AsQueryable();

            // 2. 客户姓名筛选
            if (!string.IsNullOrWhiteSpace(customerName))
            {
                query = query.Where(x =>
                    x.Customer != null
                        ? x.Customer.Name.Contains(customerName)
                        : x.CustomerName.Contains(customerName)
                );
            }

            // 3. 贷款状态筛选
            if (status.HasValue)
            {
                query = query.Where(x => x.Status == status.Value);
            }

            // 4. 最低金额筛选
            if (minAmount.HasValue)
            {
                query = query.Where(x => x.Amount >= minAmount.Value);
            }

            // 5. 最高金额筛选
            if (maxAmount.HasValue)
            {
                query = query.Where(x => x.Amount <= maxAmount.Value);
            }

            // 6. 获取筛选后的总记录数
            var totalCount = await query.CountAsync();

            // 7. 排序、分页、DTO 投影
            var items = await query
                .OrderBy(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new LoanListResponse
                {
                    LoanId = x.Id,
                    CustomerName = x.Customer != null
                        ? x.Customer.Name
                        : x.CustomerName,
                    Amount = x.Amount,
                    Status = x.Status.ToString()
                })
                .ToListAsync();

            // 8. 计算总页数
            var totalPages = (int)Math.Ceiling(
                (double)totalCount / pageSize
            );

            return new PagedResponse<LoanListResponse>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages
            };
        }
    }
}
