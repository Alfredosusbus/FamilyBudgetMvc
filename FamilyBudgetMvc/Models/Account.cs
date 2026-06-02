using System.ComponentModel.DataAnnotations;

namespace FamilyBudgetMvc.Models
{
    public class Account
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва рахунку є обов'язковою")]
        [Display(Name = "Назва рахунку")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Початковий баланс")]
        public decimal InitialBalance { get; set; }

        // Навігаційна властивість для зв'язку "один до багатьох"
        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}