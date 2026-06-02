using Microsoft.AspNetCore.Mvc;
using FamilyBudgetMvc.Data; // Шлях до твого BudgetDbContext

namespace FamilyBudgetMvc.Controllers
{
    public class BudgetController : Controller
    {
        private readonly BudgetDbContext _context;

        // Впроваджуємо реальний контекст БД замість FakeDb
        public BudgetController(BudgetDbContext context)
        {
            _context = context;
        }

        // Твоя дія: тепер усередині методів (Index, Create тощо) 
        // заміни слова "FakeDb.Transactions" на "_context.Transactions"
    }
}