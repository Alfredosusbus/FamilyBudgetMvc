using FamilyBudgetMvc.Models;
using System.Collections.Generic;
using System.Linq;

namespace FamilyBudgetMvc.Services
{
    
    public static class FakeDb
    {
        public static List<Transaction> Transactions { get; set; } = new List<Transaction>()
        {
            new Transaction { Id = 1, Description = "Зарплата", Amount = 20000, Category = "Дохід", AiVerdict = "Супер" },
            new Transaction { Id = 2, Description = "Цигарки та алкоголь", Amount = 300, Category = "Шкідливе", AiVerdict = "Марнотратство" }
        };

        private static int _lastId = 2;

        public static void Add(Transaction t)
        {
            t.Id = ++_lastId;
            Transactions.Add(t);
        }

        public static void Delete(int id)
        {
            var item = Transactions.FirstOrDefault(x => x.Id == id);
            if (item != null) Transactions.Remove(item);
        }
    }
}