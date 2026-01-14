using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinanceFlow.Models;
using System.Collections.Generic;

namespace FinanceFlow.Views
{
    /// Интерфейс главного окна для MVP
    public interface IMainView
    {
        // Свойства для данных
        List<Transaction> Transactions { get; set; }
        List<Category> Categories { get; set; }

        // Выбранные элементы
        Transaction SelectedTransaction { get; }
        Category SelectedCategory { get; }

        // Фильтры
        string FilterCategory { get; }
        bool? FilterType { get; } // null - все, true - доход, false - расход
        string FilterDateFrom { get; }
        string FilterDateTo { get; }

        // Статистика
        decimal TotalIncome { set; }
        decimal TotalExpense { set; }
        decimal Balance { set; }
        decimal SelectedTransactionAmount { get; }
        // События
        event EventHandler LoadData;
        event EventHandler AddTransaction;
        event EventHandler EditTransaction;
        event EventHandler DeleteTransaction;
        event EventHandler FilterChanged;
        event EventHandler ShowReport;

        void ShowMessage(string message, string caption);
        void ShowError(string error);
        void UpdateTransactionsList();
        void ClearSelection();
    }
}