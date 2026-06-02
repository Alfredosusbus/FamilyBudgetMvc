using System.ComponentModel.DataAnnotations;

namespace FamilyBudgetMvc.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Вкажіть суму")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Сума повинна бути більшою за 0")]
        [Display(Name = "Сума")]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Дата операції")]
        public DateTime Date { get; set; } = DateTime.Now;

        [MaxLength(200)]
        [Display(Name = "Коментар")]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Рахунок")]
        public int AccountId { get; set; }
        public virtual Account? Account { get; set; }

        [Required]
        [Display(Name = "Категорія")]
        public int CategoryId { get; set; }
        public virtual Category? Category { get; set; }

        [Display(Name = "Аналітичний вердикт")]
        public string? AiVerdict { get; set; }
    }
}