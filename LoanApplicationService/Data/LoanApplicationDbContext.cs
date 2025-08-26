using Microsoft.EntityFrameworkCore;
using LoanApplicationService.Models;


namespace LoanApplicationService.Data
{
    public class LoanApplicationDbContext : DbContext
    {
        public LoanApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<LoanApplication> LoanApplications { get; set; }
    }
}
