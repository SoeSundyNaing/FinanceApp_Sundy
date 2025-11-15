using FinanceApp_Sundy.Models;
using System.Collections;

namespace FinanceApp_Sundy.Data.Service
{
    public interface IExpensesService
    {
        Task<IEnumerable<Expense>> GetAll();
        Task Add(Expense expense);
        IQueryable GetChartData();
    }
}
