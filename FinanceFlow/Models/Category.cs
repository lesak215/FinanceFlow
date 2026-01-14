using System;


namespace FinanceFlow.Models
{
    /// Модель категории транзакций
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public TransactionType Type { get; set; }
        public string Color { get; set; }

        public Category()
        {
            Name = string.Empty;
            Color = "#808080"; 
        }

        public Category(string name, TransactionType type, string color = "#808080")
        {
            Name = name;
            Type = type;
            Color = color;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}