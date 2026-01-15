using FinanceFlow.Models;
using FinanceFlow.Views;
using System;
using System.Linq;
using System.Windows;
using FinanceFlow.Services;
namespace FinanceFlow.Presenters
{
    /// Презентер для главного окна
    public class MainPresenter : BasePresenter<IMainView>
    {
        private readonly FinanceService _financeService;

        public MainPresenter(IMainView view) : base(view)
        {
            _financeService = new FinanceService();

            // Подписываемся на события View
            SubscribeToEvents();

            // Загружаем начальные данные
            LoadInitialData();
        }

        private void SubscribeToEvents()
        {
            View.LoadData += OnLoadData;
            View.AddTransaction += OnAddTransaction;
            View.EditTransaction += OnEditTransaction;
            View.DeleteTransaction += OnDeleteTransaction;
            View.FilterChanged += OnFilterChanged;
            View.ShowReport += OnShowReport;
        }

        private void LoadInitialData()
        {
            try
            {
                // Загружаем транзакции
                View.Transactions = _financeService.GetAllTransactions();

                // Загружаем категории
                View.Categories = _financeService.GetAllCategories();
                // Обновляем UI списка категорий
                if (View is MainWindow mainWindow)
                {
                    mainWindow.UpdateCategoriesList();
                }
                // Обновляем статистику
                UpdateStatistics();

            }
            catch (Exception ex)
            {
                View.ShowError($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void OnLoadData(object sender, EventArgs e)
        {
            LoadInitialData();
        }

        private void OnAddTransaction(object sender, EventArgs e)
        {
            try
            {
                // Открыть диалоговое окно добавления транзакции
                View.ShowMessage("Функция добавления транзакции будет реализована в следующем шаге",
                    "В разработке");
            }
            catch (Exception ex)
            {
                View.ShowError($"Ошибка при добавлении транзакции: {ex.Message}");
            }
        }

        private void OnEditTransaction(object sender, EventArgs e)
        {
            try
            {
                if (View.SelectedTransaction == null)
                {
                    View.ShowMessage("Выберите транзакцию для редактирования", "Внимание");
                    return;
                }

                // Открыть диалоговое окно редактирования транзакции
                View.ShowMessage($"Редактирование транзакции #{View.SelectedTransaction.Id}",
                    "В разработке");
            }
            catch (Exception ex)
            {
                View.ShowError($"Ошибка при редактировании транзакции: {ex.Message}");
            }
        }

        private void OnDeleteTransaction(object sender, EventArgs e)
        {
            try
            {
                if (View.SelectedTransaction == null)
                {
                    View.ShowMessage("Выберите транзакцию для удаления", "Внимание");
                    return;
                }

                // Подтверждение удаления
                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить транзакцию от {View.SelectedTransaction.Date:dd.MM.yyyy} " +
                    $"на сумму {View.SelectedTransactionAmount}?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _financeService.DeleteTransaction(View.SelectedTransaction.Id);
                    View.Transactions.Remove(View.SelectedTransaction);
                    View.UpdateTransactionsList();
                    UpdateStatistics();
                    View.ClearSelection();
                    View.ShowMessage("Транзакция успешно удалена", "Успех");
                }
            }
            catch (Exception ex)
            {
                View.ShowError($"Ошибка при удалении транзакции: {ex.Message}");
            }
        }

        private void OnFilterChanged(object sender, EventArgs e)
        {
            try
            {
                // Применяем фильтры
                var filteredTransactions = _financeService.GetFilteredTransactions(
                    View.FilterType,
                    View.FilterCategory,
                    View.FilterDateFrom,
                    View.FilterDateTo);

                View.Transactions = filteredTransactions;
                View.UpdateTransactionsList();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                View.ShowError($"Ошибка при применении фильтров: {ex.Message}");
            }
        }

        private void OnShowReport(object sender, EventArgs e)
        {
            try
            {
                // Получаем данные для фильтров
                var dateFrom = View.FilterDateFrom;
                var dateTo = View.FilterDateTo;

                // Создаем отчет по категориям за выбранный период
                if (DateTime.TryParse(dateFrom, out DateTime startDate) &&
                    DateTime.TryParse(dateTo, out DateTime endDate))
                {
                    var report = _financeService.CreateReport(
                        ReportFactory.ReportType.Category,
                        startDate,
                        endDate);

                    // Показываем отчет
                    ShowReportDialog(report);
                }
                else
                {
                    // Или месячный отчет по умолчанию
                    var now = DateTime.Now;
                    var report = _financeService.CreateReport(
                        ReportFactory.ReportType.Monthly,
                        now.Year,
                        now.Month);

                    ShowReportDialog(report);
                }
            }
            catch (Exception ex)
            {
                View.ShowError($"Ошибка при формировании отчета: {ex.Message}");
            }
        }

        private void ShowReportDialog(IReport report)
        {
            // Создаем диалоговое окно для отчета
            var reportWindow = new ReportWindow(report);
            reportWindow.Owner = (Window)View;
            reportWindow.ShowDialog();
        }

        private void UpdateStatistics()
        {
            if (View.Transactions == null || !View.Transactions.Any())
            {
                View.TotalIncome = 0;
                View.TotalExpense = 0;
                View.Balance = 0;
                return;
            }

            var income = View.Transactions
                .Where(t => t.Type == TransactionType.Income)
                .Sum(t => t.Amount);

            var expense = View.Transactions
                .Where(t => t.Type == TransactionType.Expense)
                .Sum(t => t.Amount);

            View.TotalIncome = income;
            View.TotalExpense = expense;
            View.Balance = income - expense;
        }
    }
}