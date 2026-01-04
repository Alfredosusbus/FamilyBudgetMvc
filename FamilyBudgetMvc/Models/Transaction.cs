using System;
using System.ComponentModel.DataAnnotations;

namespace FamilyBudgetMvc.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введіть опис")]
        public string Description { get; set; }

        [Required]
        [Range(0.01, 1000000, ErrorMessage = "Сума має бути більше 0")]
        public decimal Amount { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        public string Category { get; set; }


        public string? AiVerdict { get; set; }
    }
}