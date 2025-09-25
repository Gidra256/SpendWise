using Microsoft.EntityFrameworkCore;


namespace SpendWise.Models
{
    public class ExpensesDbContext : DbContext

    {
        public DbSet<Expence> Expences { get; set; }
        public ExpensesDbContext(DbContextOptions<ExpensesDbContext> options) : base(options)
        {

        }
    }
}
