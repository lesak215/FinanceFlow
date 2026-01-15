using System;
using System.Collections.Generic;
using System.Linq;
using FinanceFlow.Models;

namespace FinanceFlow.Services
{
    /// Сервис для работы с финансовыми данными
    /// Использует JsonDataService (Singleton) для хранения данных
    public class FinanceService
    {
        private readonly IDataService _dataService;

        public FinanceService()
        {
            // Используем Singleton экземпляр JsonDataService
            _dataService = JsonDataService.Instance;
        }

        // CRUD операции для транзакций
        public List<Transaction> GetAllTransactions()
        {
            return _dataService.GetAllTransactions();
        }

        public Transaction GetTransactionById(int id)
        {
            return _dataService.GetTransactionById(id);
        }

        public void AddTransaction(Transaction transaction)
        {
            _dataService.AddTransaction(transaction);
        }

        public void UpdateTransaction(Transaction transaction)
        {
            _dataService.UpdateTransaction(transaction);
        }

        public void DeleteTransaction(int id)
        {
            _dataService.DeleteTransaction(id);
        }

        // Методы для категорий
        public List<Category> GetAllCategories()
        {
            return _dataService.GetAllCategories();
        }

        public Category GetCategoryByName(string name)
        {
            return _dataService.GetCategoryByName(name);
        }

        public void AddCategory(Category category)
        {
            _dataService.AddCategory(category);
        }

        public void UpdateCategory(Category category)
        {
            _dataService.UpdateCategory(category);
        }

        public void DeleteCategory(int id)
        {
            _dataService.DeleteCategory(id);
        }
        public class Report
        {
            public string Period { get; set; }
            public int TotalTransactions { get; set; }
            public decimal TotalIncome { get; set; }
            public decimal TotalExpense { get; set; }
            public decimal Balance { get; set; }
        }
        // Методы фильтрации
        public List<Transaction> GetFilteredTransactions(
            bool? type = null,
            string category = null,
            string dateFrom = null,
            string dateTo = null)
        {
            var transactions = _dataService.GetAllTransactions();
            var query = transactions.AsEnumerable();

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
        /// Создает отчет с помощью Factory Method
        public IReport CreateReport(
            ReportFactory.ReportType reportType,
            params object[] parameters)
        {
            var transactions = GetAllTransactions();
            return ReportFactory.CreateReport(reportType, transactions, parameters);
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
}