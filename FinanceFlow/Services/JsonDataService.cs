using FinanceFlow.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;

namespace FinanceFlow.Services
{
    /// <summary>
    /// Сервис для работы с данными в формате JSON (Singleton)
    /// </summary>
    public sealed class JsonDataService : IDataService
    {
        // Singleton реализация
        private static readonly Lazy<JsonDataService> _instance =
            new Lazy<JsonDataService>(() => new JsonDataService());

        public static JsonDataService Instance => _instance.Value;

        // Приватный конструктор для Singleton
        private JsonDataService()
        {
            _dataFilePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "FinanceFlow",
                "data.json");

            _categoriesFilePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "FinanceFlow",
                "categories.json");

            EnsureDirectoryExists();
            LoadData();
        }

        private readonly string _dataFilePath;
        private readonly string _categoriesFilePath;
        private List<Transaction> _transactions;
        private List<Category> _categories;
        private int _nextTransactionId = 1;
        private int _nextCategoryId = 1;
        private readonly object _lock = new object();

        private void EnsureDirectoryExists()
        {
            var directory = Path.GetDirectoryName(_dataFilePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        private void InitializeDefaultCategories()
        {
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
        }

        private void InitializeDefaultTransactions()
        {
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

        // Реализация IDataService
        public List<Transaction> GetAllTransactions()
        {
            lock (_lock)
            {
                return new List<Transaction>(_transactions);
            }
        }

        public Transaction GetTransactionById(int id)
        {
            lock (_lock)
            {
                return _transactions.FirstOrDefault(t => t.Id == id);
            }
        }

        public void AddTransaction(Transaction transaction)
        {
            lock (_lock)
            {
                transaction.Id = _nextTransactionId++;
                _transactions.Add(transaction);
                SaveData();
            }
        }

        public void UpdateTransaction(Transaction transaction)
        {
            lock (_lock)
            {
                var existing = GetTransactionById(transaction.Id);
                if (existing != null)
                {
                    existing.Date = transaction.Date;
                    existing.Amount = transaction.Amount;
                    existing.Category = transaction.Category;
                    existing.Description = transaction.Description;
                    existing.Type = transaction.Type;
                    SaveData();
                }
            }
        }

        public void DeleteTransaction(int id)
        {
            lock (_lock)
            {
                var transaction = GetTransactionById(id);
                if (transaction != null)
                {
                    _transactions.Remove(transaction);
                    SaveData();
                }
            }
        }

        public List<Category> GetAllCategories()
        {
            lock (_lock)
            {
                return new List<Category>(_categories);
            }
        }

        public Category GetCategoryByName(string name)
        {
            lock (_lock)
            {
                return _categories.FirstOrDefault(c => c.Name == name);
            }
        }

        public void AddCategory(Category category)
        {
            lock (_lock)
            {
                category.Id = _nextCategoryId++;
                _categories.Add(category);
                SaveData();
            }
        }

        public void UpdateCategory(Category category)
        {
            lock (_lock)
            {
                var existing = _categories.FirstOrDefault(c => c.Id == category.Id);
                if (existing != null)
                {
                    existing.Name = category.Name;
                    existing.Type = category.Type;
                    existing.Color = category.Color;
                    SaveData();
                }
            }
        }

        public void DeleteCategory(int id)
        {
            lock (_lock)
            {
                var category = _categories.FirstOrDefault(c => c.Id == id);
                if (category != null)
                {
                    _categories.Remove(category);
                    SaveData();
                }
            }
        }

        public void SaveData()
        {
            lock (_lock)
            {
                try
                {
                    // Сохраняем транзакции
                    var transactionsJson = JsonConvert.SerializeObject(_transactions, Newtonsoft.Json.Formatting.Indented);
                    File.WriteAllText(_dataFilePath, transactionsJson);

                    // Сохраняем категории
                    var categoriesJson = JsonConvert.SerializeObject(_categories, Newtonsoft.Json.Formatting.Indented);
                    File.WriteAllText(_categoriesFilePath, categoriesJson);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Ошибка сохранения данных: {ex.Message}", ex);
                }
            }
        }

        public void LoadData()
        {
            lock (_lock)
            {
                try
                {
                    // Загружаем транзакции
                    if (File.Exists(_dataFilePath))
                    {
                        var transactionsJson = File.ReadAllText(_dataFilePath);
                        _transactions = JsonConvert.DeserializeObject<List<Transaction>>(transactionsJson)
                            ?? new List<Transaction>();

                        if (_transactions.Any())
                        {
                            _nextTransactionId = _transactions.Max(t => t.Id) + 1;
                        }
                    }
                    else
                    {
                        InitializeDefaultTransactions();
                    }

                    // Загружаем категории
                    if (File.Exists(_categoriesFilePath))
                    {
                        var categoriesJson = File.ReadAllText(_categoriesFilePath);
                        _categories = JsonConvert.DeserializeObject<List<Category>>(categoriesJson)
                            ?? new List<Category>();

                        if (_categories.Any())
                        {
                            _nextCategoryId = _categories.Max(c => c.Id) + 1;
                        }
                    }
                    else
                    {
                        InitializeDefaultCategories();
                    }
                }
                catch (Exception ex)
                {
                    // В случае ошибки загрузки инициализируем данные по умолчанию
                    InitializeDefaultTransactions();
                    InitializeDefaultCategories();
                    throw new InvalidOperationException($"Ошибка загрузки данных: {ex.Message}", ex);
                }
            }
        }
    }
}