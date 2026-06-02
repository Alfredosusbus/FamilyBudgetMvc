using System.ComponentModel.DataAnnotations;

namespace FamilyBudgetMvc.Models
{
    public enum CategoryType { Income, Expense }

    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва категорії є обов'язковою")]
        [Display(Name = "Назва категорії")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Тип категорії")]
        public CategoryType Type { get; set; }

        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public virtual ICollection<BudgetLimit> BudgetLimits { get; set; } = new List<BudgetLimit>();
    }
}