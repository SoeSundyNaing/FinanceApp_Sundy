using FinanceApp_Sundy.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceApp_Sundy.Data
{
    public class FinanceAppContext :DbContext
    {
        public FinanceAppContext(DbContextOptions<FinanceAppContext> options):base (options){}
    

        public DbSet<Expense> Expenses { get; set; }

    }
}
