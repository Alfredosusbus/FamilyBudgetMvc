using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FamilyBudgetMvc.Data;
using FamilyBudgetMvc.Models;

namespace FamilyBudgetMvc.Controllers
{
    public class TransactionController : Controller
    {
        private readonly BudgetDbContext _context;

        public TransactionController(BudgetDbContext context)
        {
            _context = context;
        }

        public IActionResult Create()
        {
            ViewData["AccountId"] = new SelectList(_context.Accounts, "Id", "Name");
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Amount,Date,Description,AccountId,CategoryId")] Transaction transaction)
        {
            if (ModelState.IsValid)
            {
                _context.Add(transaction);
                await _context.SaveChangesAsync();

                // Автоматична перевірка ліміту після фіксації операції в системі
                var category = await _context.Categories.FindAsync(transaction.CategoryId);
                if (category != null && category.Type == CategoryType.Expense)
                {
                    var limit = await _context.BudgetLimits
                        .FirstOrDefaultAsync(bl => bl.CategoryId == transaction.CategoryId && bl.Month == transaction.Date.Month && bl.Year == transaction.Date.Year);

                    if (limit != null)
                    {
                        decimal totalSpent = await _context.Transactions
                            .Where(t => t.CategoryId == transaction.CategoryId && t.Date.Month == transaction.Date.Month && t.Date.Year == transaction.Date.Year)
                            .SumAsync(t => t.Amount);

                        if (totalSpent > limit.LimitAmount)
                        {
                            // Передаємо інтелектуальне попередження через TempData безпосередньо на Dashboard
                            TempData["LimitAlert"] = $"Операцію додано, але витрати за категорією '{category.Name}' перевищили встановлений ліміт!";
                        }
                    }
                }

                return RedirectToAction("Index", "Dashboard");
            }
            ViewData["AccountId"] = new SelectList(_context.Accounts, "Id", "Name", transaction.AccountId);
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", transaction.CategoryId);
            return View(transaction);
        }
    }
}