using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FinanceFlow.Models;

namespace FinanceFlow.Services
{
    /// <summary>
    /// Отчет по категориям за период
    /// </summary>
    public class CategoryReport : IReport
    {
        private readonly List<Transaction> _transactions;
        private readonly DateTime _startDate;
        private readonly DateTime _endDate;

        public string Title => $"Отчет по категориям с {_startDate:dd.MM.yyyy} по {_endDate:dd.MM.yyyy}";

        public CategoryReport(List<Transaction> transactions, DateTime startDate, DateTime endDate)
        {
            _transactions = transactions;
            _startDate = startDate;
            _endDate = endDate;
        }

        public string Generate()
        {
            var filtered = _transactions
                .Where(t => t.Date >= _startDate && t.Date <= _endDate)
                .ToList();

            if (!filtered.Any())
                return $"Нет данных за указанный период";

            var sb = new StringBuilder();
            sb.AppendLine($"ОТЧЕТ ПО КАТЕГОРИЯМ");
            sb.AppendLine($"Период: с {_startDate:dd.MM.yyyy} по {_endDate:dd.MM.yyyy}");
            sb.AppendLine("=".PadRight(50, '='));

            // Все категории с суммами
            var allCategories = filtered
                .GroupBy(t => t.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Type = g.First().Type,
                    Amount = g.Sum(t => t.Amount),
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Amount);

            var totalIncome = filtered
                .Where(t => t.Type == TransactionType.Income)
                .Sum(t => t.Amount);

            var totalExpense = filtered
                .Where(t => t.Type == TransactionType.Expense)
                .Sum(t => t.Amount);

            sb.AppendLine($"Общие доходы: {totalIncome:N2} ₽");
            sb.AppendLine($"Общие расходы: {totalExpense:N2} ₽");
            sb.AppendLine($"Баланс: {totalIncome - totalExpense:N2} ₽");
            sb.AppendLine();

            // Детали по категориям
            sb.AppendLine("ДЕТАЛИЗАЦИЯ ПО КАТЕГОРИЯМ:");
            foreach (var category in allCategories)
            {
                var percentage = category.Type == TransactionType.Income
                    ? (totalIncome > 0 ? category.Amount / totalIncome * 100 : 0)
                    : (totalExpense > 0 ? category.Amount / totalExpense * 100 : 0);

                sb.AppendLine($"{category.Type.ToString().ToUpper()}: {category.Category}");
                sb.AppendLine($"  Сумма: {category.Amount:N2} ₽");
                sb.AppendLine($"  Количество операций: {category.Count}");
                sb.AppendLine($"  Доля: {percentage:F1}%");
                sb.AppendLine();
            }

            return sb.ToString();
        }

        public Dictionary<string, decimal> GetChartData()
        {
            var filtered = _transactions
                .Where(t => t.Date >= _startDate && t.Date <= _endDate)
                .ToList();

            var result = new Dictionary<string, decimal>();

            // Группируем по категориям
            var categoryData = filtered
                .GroupBy(t => $"{t.Type}: {t.Category}")
                .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));

            return categoryData;
        }
    }
}