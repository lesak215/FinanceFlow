using System;

namespace FinanceFlow.Models
{
    /// Модель финансовой операции (транзакции)
    public class Transaction
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public TransactionType Type { get; set; }

        public Transaction()
        {
            Date = DateTime.Now;
            Category = "Other";
            Description = string.Empty;
        }

        public Transaction(decimal amount, string category, string description, TransactionType type)
        {
            Date = DateTime.Now;
            Amount = amount;
            Category = category;
            Description = description;
            Type = type;
        }
    }

    /// Тип транзакции
    public enum TransactionType
    {
        Income,   // Доход
        Expense   // Расход
    }
}