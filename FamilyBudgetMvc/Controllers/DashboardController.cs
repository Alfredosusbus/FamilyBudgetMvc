using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FamilyBudgetMvc.Data;
using FamilyBudgetMvc.ViewModels;
using FamilyBudgetMvc.Models;

namespace FamilyBudgetMvc.Controllers
{
    public class DashboardController : Controller
    {
        private readonly BudgetDbContext _context;

        public DashboardController(BudgetDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var now = DateTime.Now;

            // 1. Закулісний розрахунок залишків на рахунках
            var accounts = await _context.Accounts.Include(a => a.Transactions).ToListAsync();
            decimal totalBalance = 0;

            foreach (var acc in accounts)
            {
                decimal incomes = acc.Transactions.Where(t => t.Category?.Type == CategoryType.Income).Sum(t => t.Amount);
                decimal expenses = acc.Transactions.Where(t => t.Category?.Type == CategoryType.Expense).Sum(t => t.Amount);
                totalBalance += (acc.InitialBalance + incomes - expenses);
            }

            // 2. Статистика за поточний місяць
            var currentMonthTransactions = await _context.Transactions
                .Include(t => t.Category)
                .Where(t => t.Date.Month == now.Month && t.Date.Year == now.Year)
                .ToListAsync();

            decimal totalIncome = currentMonthTransactions.Where(t => t.Category?.Type == CategoryType.Income).Sum(t => t.Amount);
            decimal totalExpense = currentMonthTransactions.Where(t => t.Category?.Type == CategoryType.Expense).Sum(t => t.Amount);

            // 3. Перевірка перевищення лімітів та формування сповіщень
            var limits = await _context.BudgetLimits.Include(bl => bl.Category)
                .Where(bl => bl.Month == now.Month && bl.Year == now.Year).ToListAsync();

            var summaries = new List<CategorySummaryViewModel>();
            var warnings = new List<string>();

            foreach (var limit in limits)
            {
                decimal spent = currentMonthTransactions
                    .Where(t => t.CategoryId == limit.CategoryId)
                    .Sum(t => t.Amount);

                summaries.Add(new CategorySummaryViewModel
                {
                    CategoryName = limit.Category?.Name ?? "Невідомо",
                    Spent = spent,
                    Limit = limit.LimitAmount
                });

                if (spent > limit.LimitAmount)
                {
                    warnings.Add($"Увага! Перевищено ліміт по категорії '{limit.Category?.Name}' на {spent - limit.LimitAmount} грн!");
                }
            }

            var viewModel = new DashboardViewModel
            {
                TotalBalance = totalBalance,
                TotalIncomeThisMonth = totalIncome,
                TotalExpenseThisMonth = totalExpense,
                RecentTransactions = await _context.Transactions.Include(t => t.Category).Include(t => t.Account)
                    .OrderByDescending(t => t.Date).Take(5).ToListAsync(),
                CategorySummaries = summaries,
                BudgetWarnings = warnings
            };

            return View(viewModel);
        }
    }
}