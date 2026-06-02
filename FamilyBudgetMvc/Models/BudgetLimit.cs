using System.ComponentModel.DataAnnotations;

namespace FamilyBudgetMvc.Models
{
    public class BudgetLimit
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Категорія")]
        public int CategoryId { get; set; }
        public virtual Category? Category { get; set; }

        [Required(ErrorMessage = "Вкажіть ліміт суми")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Ліміт має бути більшим за 0")]
        [Display(Name = "Максимальна сума ліміту")]
        public decimal LimitAmount { get; set; }

        [Required]
        [Range(1, 12)]
        public int Month { get; set; }

        [Required]
        public int Year { get; set; }
    }
}