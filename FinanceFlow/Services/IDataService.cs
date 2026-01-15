using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinanceFlow.Models;

namespace FinanceFlow.Services
{
    /// Интерфейс для сервиса работы с данными
    public interface IDataService
    {
        // Транзакции
        List<Transaction> GetAllTransactions();
        Transaction GetTransactionById(int id);
        void AddTransaction(Transaction transaction);
        void UpdateTransaction(Transaction transaction);
        void DeleteTransaction(int id);

        // Категории
        List<Category> GetAllCategories();
        Category GetCategoryByName(string name);
        void AddCategory(Category category);
        void UpdateCategory(Category category);
        void DeleteCategory(int id);

        // Сохранение/загрузка
        void SaveData();
        void LoadData();
    }
}