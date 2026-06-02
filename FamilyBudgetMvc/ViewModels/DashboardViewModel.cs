using FamilyBudgetMvc.Models;

namespace FamilyBudgetMvc.ViewModels
{
    public class DashboardViewModel
    {
        public decimal TotalBalance { get; set; }
        public decimal TotalIncomeThisMonth { get; set; }
        public decimal TotalExpenseThisMonth { get; set; }

        public List<Transaction> RecentTransactions { get; set; } = new();
        public List<CategorySummaryViewModel> CategorySummaries { get; set; } = new();
        public List<string> BudgetWarnings { get; set; } = new();
    }

    public class CategorySummaryViewModel
    {
        public string CategoryName { get; set; } = string.Empty;
        public decimal Spent { get; set; }
        public decimal Limit { get; set; }
        public double ProgressPercentage => Limit > 0 ? (double)(Spent / Limit) * 100 : 0;
    }
}