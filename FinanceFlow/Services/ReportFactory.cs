using System;
using System.Collections.Generic;
using FinanceFlow.Models;

namespace FinanceFlow.Services
{
    /// <summary>
    /// Фабрика для создания отчетов (Factory Method паттерн)
    /// </summary>
    public static class ReportFactory
    {
        /// <summary>
        /// Типы доступных отчетов
        /// </summary>
        public enum ReportType
        {
            Monthly,      // Месячный отчет
            Category,     // Отчет по категориям
            Yearly,       // Годовой отчет
            Custom        // Пользовательский отчет
        }

        /// <summary>
        /// Создает отчет указанного типа
        /// </summary>
        public static IReport CreateReport(
            ReportType type,
            List<Transaction> transactions,
            params object[] parameters)
        {
            return type switch
            {
                ReportType.Monthly => CreateMonthlyReport(transactions, parameters),
                ReportType.Category => CreateCategoryReport(transactions, parameters),
                ReportType.Yearly => CreateYearlyReport(transactions, parameters),
                ReportType.Custom => CreateCustomReport(transactions, parameters),
                _ => throw new ArgumentException($"Неизвестный тип отчета: {type}")
            };
        }

        private static IReport CreateMonthlyReport(List<Transaction> transactions, object[] parameters)
        {
            if (parameters.Length < 2 ||
                !(parameters[0] is int year) ||
                !(parameters[1] is int month))
            {
                // По умолчанию текущий месяц
                var now = DateTime.Now;
                return new MonthlyReport(transactions, now.Year, now.Month);
            }

            return new MonthlyReport(transactions, year, month);
        }

        private static IReport CreateCategoryReport(List<Transaction> transactions, object[] parameters)
        {
            DateTime startDate, endDate;

            if (parameters.Length >= 2 &&
                parameters[0] is DateTime start &&
                parameters[1] is DateTime end)
            {
                startDate = start;
                endDate = end;
            }
            else
            {
                // По умолчанию последние 30 дней
                endDate = DateTime.Now;
                startDate = endDate.AddDays(-30);
            }

            return new CategoryReport(transactions, startDate, endDate);
        }

        private static IReport CreateYearlyReport(List<Transaction> transactions, object[] parameters)
        {
            // Реализацию YearlyReport можно добавить позже
            throw new NotImplementedException("Годовой отчет еще не реализован");
        }

        private static IReport CreateCustomReport(List<Transaction> transactions, object[] parameters)
        {
            // Реализацию CustomReport можно добавить позже
            throw new NotImplementedException("Пользовательский отчет еще не реализован");
        }

        /// <summary>
        /// Получить список доступных типов отчетов
        /// </summary>
        public static Dictionary<ReportType, string> GetAvailableReports()
        {
            return new Dictionary<ReportType, string>
            {
                { ReportType.Monthly, "Месячный отчет" },
                { ReportType.Category, "Отчет по категориям" },
                { ReportType.Yearly, "Годовой отчет" },
                { ReportType.Custom, "Пользовательский отчет" }
            };
        }
    }
}