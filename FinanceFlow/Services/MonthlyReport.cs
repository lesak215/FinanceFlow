using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FinanceFlow.Models;

namespace FinanceFlow.Services
{
    /// <summary>
    /// Месячный финансовый отчет
    /// </summary>
    public class MonthlyReport : IReport
    {
        private readonly List<Transaction> _transactions;
        private readonly int _year;
        private readonly int _month;

        public string Title => $"Месячный отчет за {_month:00}.{_year}";

        public MonthlyReport(List<Transaction> transactions, int year, int month)
        {
            _transactions = transactions;
            _year = year;
            _month = month;
        }

        public string Generate()
        {
            var filtered = _transactions
                .Where(t => t.Date.Year == _year && t.Date.Month == _month)
                .ToList();

            if (!filtered.Any())
                return $"Нет данных за {_month:00}.{_year}";

            var income = filtered
                .Where(t => t.Type == TransactionType.Income)
                .Sum(t => t.Amount);

            var expense = filtered
                .Where(t => t.Type == TransactionType.Expense)
                .Sum(t => t.Amount);

            var sb = new StringBuilder();
            sb.AppendLine($"МЕСЯЧНЫЙ ОТЧЕТ за {_month:00}.{_year}");
            sb.AppendLine("=".PadRight(40, '='));
            sb.AppendLine($"Всего операций: {filtered.Count}");
            sb.AppendLine($"Доходы: {income:N2} ₽");
            sb.AppendLine($"Расходы: {expense:N2} ₽");
            sb.AppendLine($"Баланс: {income - expense:N2} ₽");
            sb.AppendLine();

            // Группировка по категориям доходов
            var incomeByCategory = filtered
                .Where(t => t.Type == TransactionType.Income)
                .GroupBy(t => t.Category)
                .Select(g => new { Category = g.Key, Amount = g.Sum(t => t.Amount) })
                .OrderByDescending(x => x.Amount);

            if (incomeByCategory.Any())
            {
                sb.AppendLine("ДОХОДЫ ПО КАТЕГОРИЯМ:");
                foreach (var item in incomeByCategory)
                {
                    sb.AppendLine($"  {item.Category}: {item.Amount:N2} ₽");
                }
                sb.AppendLine();
            }

            // Группировка по категориям расходов
            var expenseByCategory = filtered
                .Where(t => t.Type == TransactionType.Expense)
                .GroupBy(t => t.Category)
                .Select(g => new { Category = g.Key, Amount = g.Sum(t => t.Amount) })
                .OrderByDescending(x => x.Amount);

            if (expenseByCategory.Any())
            {
                sb.AppendLine("РАСХОДЫ ПО КАТЕГОРИЯМ:");
                foreach (var item in expenseByCategory)
                {
                    sb.AppendLine($"  {item.Category}: {item.Amount:N2} ₽");
                }
            }

            return sb.ToString();
        }

        public Dictionary<string, decimal> GetChartData()
        {
            var filtered = _transactions
                .Where(t => t.Date.Year == _year && t.Date.Month == _month)
                .ToList();

            var result = new Dictionary<string, decimal>();

            // Доходы по категориям
            var incomeData = filtered
                .Where(t => t.Type == TransactionType.Income)
                .GroupBy(t => t.Category)
                .ToDictionary(g => $"Доход: {g.Key}", g => g.Sum(t => t.Amount));

            // Расходы по категориям
            var expenseData = filtered
                .Where(t => t.Type == TransactionType.Expense)
                .GroupBy(t => t.Category)
                .ToDictionary(g => $"Расход: {g.Key}", g => g.Sum(t => t.Amount));

            foreach (var item in incomeData)
                result[item.Key] = item.Value;

            foreach (var item in expenseData)
                result[item.Key] = item.Value;

            return result;
        }
    }
}