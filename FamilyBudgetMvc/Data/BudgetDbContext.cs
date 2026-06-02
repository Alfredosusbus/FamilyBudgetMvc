using FamilyBudgetMvc.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace FamilyBudgetMvc.Data
{
    public class BudgetDbContext : DbContext
    {
        public BudgetDbContext(DbContextOptions<BudgetDbContext> options) : base(options) { }

        public DbSet<Account> Accounts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<BudgetLimit> BudgetLimits { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Account>()
                .Property(a => a.InitialBalance)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<BudgetLimit>()
                .Property(bl => bl.LimitAmount)
                .HasColumnType("decimal(18,2)");

            // Налаштування зв'язків через Fluent API відповідно до вимог проектування
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Category)
                .WithMany(c => c.Transactions)
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BudgetLimit>()
                .HasOne(bl => bl.Category)
                .WithMany(c => c.BudgetLimits)
                .HasForeignKey(bl => bl.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed початкових даних для демонстрації роботи без ручного заповнення
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Продукти", Type = CategoryType.Expense },
                new Category { Id = 2, Name = "Зарплата", Type = CategoryType.Income },
                new Category { Id = 3, Name = "Комунальні послуги", Type = CategoryType.Expense }
            );

            modelBuilder.Entity<Account>().HasData(
                new Account { Id = 1, Name = "Основна Картка", InitialBalance = 10000 },
                new Account { Id = 2, Name = "Готівка", InitialBalance = 2000 }
            );
        }
    }
}