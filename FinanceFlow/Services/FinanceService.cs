using System;
using System.Collections.Generic;
using System.Linq;
using FinanceFlow.Models;

namespace FinanceFlow.Services
{
    /// Сервис для работы с финансовыми данными
    public class FinanceService
    {
        private List<Transaction> _transactions;
        private List<Category> _categories;
        private int _nextTransactionId = 1;
        private int _nextCategoryId = 1;

        public FinanceService()
        {
            InitializeData();
        }

        private void InitializeData()
        {
            // Инициализируем категории
            _categories = new List<Category>
            {
                new Category("Зарплата", TransactionType.Income, "#27AE60") { Id = _nextCategoryId++ },
                new Category("Фриланс", TransactionType.Income, "#2ECC71") { Id = _nextCategoryId++ },
                new Category("Инвестиции", TransactionType.Income, "#3498DB") { Id = _nextCategoryId++ },
                new Category("Аренда", TransactionType.Expense, "#E74C3C") { Id = _nextCategoryId++ },
                new Category("Продукты", TransactionType.Expense, "#E67E22") { Id = _nextCategoryId++ },
                new Category("Транспорт", TransactionType.Expense, "#F39C12") { Id = _nextCategoryId++ },
                new Category("Развлечения", TransactionType.Expense, "#9B59B6") { Id = _nextCategoryId++ },
                new Category("Образование", TransactionType.Expense, "#1ABC9C") { Id = _nextCategoryId++ }
            };

            // Инициализируем тестовые транзакции
            _transactions = new List<Transaction>
            {
                new Transaction(50000, "Зарплата", "Оклад за январь", TransactionType.Income)
                    { Id = _nextTransactionId++, Date = new DateTime(2024, 1, 25) },
                new Transaction(15000, "Фриланс", "Разработка сайта", TransactionType.Income)
                    { Id = _nextTransactionId++, Date = new DateTime(2024, 1, 20) },
                new Transaction(30000, "Аренда", "Оплата аренды квартиры", TransactionType.Expense)
                    { Id = _nextTransactionId++, Date = new DateTime(2024, 1, 5) },
                new Transaction(12000, "Продукты", "Супермаркет", TransactionType.Expense)
                    { Id = _nextTransactionId++, Date = new DateTime(2024, 1, 10) },
                new Transaction(5000, "Транспорт", "Бензин и такси", TransactionType.Expense)
                    { Id = _nextTransactionId++, Date = new DateTime(2024, 1, 15) },
                new Transaction(8000, "Развлечения", "Ресторан и кино", TransactionType.Expense)
                    { Id = _nextTransactionId++, Date = new DateTime(2024, 1, 18) }
            };
        }

        // CRUD операции для транзакций
        public List<Transaction> GetAllTransactions()
        {
            return new List<Transaction>(_transactions);
        }

        public Transaction GetTransactionById(int id)
        {
            return _transactions.FirstOrDefault(t => t.Id == id);
        }

        public void AddTransaction(Transaction transaction)
        {
            transaction.Id = _nextTransactionId++;
            _transactions.Add(transaction);
        }

        public void UpdateTransaction(Transaction transaction)
        {
            var existing = GetTransactionById(transaction.Id);
            if (existing != null)
            {
                existing.Date = transaction.Date;
                existing.Amount = transaction.Amount;
                existing.Category = transaction.Category;
                existing.Description = transaction.Description;
                existing.Type = transaction.Type;
            }
        }

        public void DeleteTransaction(int id)
        {
            var transaction = GetTransactionById(id);
            if (transaction != null)
            {
                _transactions.Remove(transaction);
            }
        }

        // Методы для категорий
        public List<Category> GetAllCategories()
        {
            return new List<Category>(_categories);
        }

        public Category GetCategoryByName(string name)
        {
            return _categories.FirstOrDefault(c => c.Name == name);
        }

        // Методы фильтрации
        public List<Transaction> GetFilteredTransactions(
            bool? type = null,
            string category = null,
            string dateFrom = null,
            string dateTo = null)
        {
            var query = _transactions.AsEnumerable();

            // Фильтр по типу
            if (type.HasValue)
            {
                query = query.Where(t =>
                    (type.Value && t.Type == TransactionType.Income) ||
                    (!type.Value && t.Type == TransactionType.Expense));
            }

            // Фильтр по категории
            if (!string.IsNullOrEmpty(category) && category != "Все категории")
            {
                query = query.Where(t => t.Category == category);
            }

            // Фильтр по дате
            if (DateTime.TryParse(dateFrom, out DateTime fromDate))
            {
                query = query.Where(t => t.Date >= fromDate);
            }

            if (DateTime.TryParse(dateTo, out DateTime toDate))
            {
                query = query.Where(t => t.Date <= toDate);
            }

            return query.OrderByDescending(t => t.Date).ToList();
        }

        // Генерация отчета
        public Report GenerateReport(string dateFrom = null, string dateTo = null)
        {
            var filtered = GetFilteredTransactions(null, null, dateFrom, dateTo);

            var income = filtered
                .Where(t => t.Type == TransactionType.Income)
                .Sum(t => t.Amount);

            var expense = filtered
                .Where(t => t.Type == TransactionType.Expense)
                .Sum(t => t.Amount);

            return new Report
            {
                Period = $"с {dateFrom ?? "начала"} по {dateTo ?? "сегодня"}",
                TotalTransactions = filtered.Count,
                TotalIncome = income,
                TotalExpense = expense,
                Balance = income - expense
            };
        }
    }

    public class Report
    {
        public string Period { get; set; }
        public int TotalTransactions { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal Balance { get; set; }
    }
}