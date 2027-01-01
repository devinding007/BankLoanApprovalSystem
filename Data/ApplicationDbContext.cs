using BankLoanApprovalSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BankLoanApprovalSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Loan> Loans { get; set; } = null!;

        public DbSet<Customer> Customers { get; set; } = null!;


        public DbSet<ApprovalRecord> ApprovalRecords { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Loan>()
                .Property(x => x.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Loan>()
                .UseXminAsConcurrencyToken();
        }
    }
}