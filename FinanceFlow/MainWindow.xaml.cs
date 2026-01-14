using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using FinanceFlow.Models;
using FinanceFlow.Views;

namespace FinanceFlow
{
    public partial class MainWindow : Window, IMainView
    {
        public MainWindow()
        {
            InitializeComponent();

            // Инициализируем списки (они будут заполнены через Presenter)
            Transactions = new List<Transaction>();
            Categories = new List<Category>();

            // Заполняем фильтр категорий начальным значением
            cmbFilterCategory.Items.Add("Все категории");
            cmbFilterCategory.SelectedIndex = 0;

            // Устанавливаем текущую дату в фильтры
            txtDateFrom.Text = DateTime.Now.AddDays(-30).ToString("dd.MM.yyyy");
            txtDateTo.Text = DateTime.Now.ToString("dd.MM.yyyy");
        }

        // Реализация IMainView
        public List<Transaction> Transactions { get; set; }
        public List<Category> Categories { get; set; }

        public Transaction SelectedTransaction => dgTransactions.SelectedItem as Transaction;
        public Category SelectedCategory => lstCategories.SelectedItem as Category;
        public decimal SelectedTransactionAmount => SelectedTransaction?.Amount ?? 0;

        public string FilterCategory => cmbFilterCategory.Text;
        public bool? FilterType
        {
            get
            {
                return cmbFilterType.SelectedIndex switch
                {
                    0 => null,          // Все
                    1 => true,          // Доходы
                    2 => false,         // Расходы
                    _ => null
                };
            }
        }
        public string FilterDateFrom => txtDateFrom.Text;
        public string FilterDateTo => txtDateTo.Text;

        public decimal TotalIncome { set => txtIncome.Text = value.ToString("N2"); }
        public decimal TotalExpense { set => txtExpense.Text = value.ToString("N2"); }
        public decimal Balance { set => txtBalance.Text = value.ToString("N2"); }

        // События
        public event EventHandler LoadData;
        public event EventHandler AddTransaction;
        public event EventHandler EditTransaction;
        public event EventHandler DeleteTransaction;
        public event EventHandler FilterChanged;
        public event EventHandler ShowReport;

        // Обработчики событий UI
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddTransaction?.Invoke(this, EventArgs.Empty);
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            EditTransaction?.Invoke(this, EventArgs.Empty);
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DeleteTransaction?.Invoke(this, EventArgs.Empty);
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData?.Invoke(this, EventArgs.Empty);
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            FilterChanged?.Invoke(this, EventArgs.Empty);
        }

        private void DgTransactions_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Можно добавить логику при выборе, например:
            // - Активировать кнопку "Изменить" только когда есть выбранная транзакция
            // - Показывать детали выбранной транзакции
        }

        private void BtnReport_Click(object sender, RoutedEventArgs e)
        {
            ShowReport?.Invoke(this, EventArgs.Empty);
        }

        private void BtnManageCategories_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Управление категориями будет реализовано позже",
                "В разработке", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Методы интерфейса
        public void ShowMessage(string message, string caption)
        {
            MessageBox.Show(message, caption, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public void ShowError(string error)
        {
            MessageBox.Show(error, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public void UpdateTransactionsList()
        {
            dgTransactions.ItemsSource = null;
            dgTransactions.ItemsSource = Transactions;
        }

        public void ClearSelection()
        {
            dgTransactions.SelectedIndex = -1;
        }

        // Метод для обновления списка категорий в UI
        public void UpdateCategoriesList()
        {
            lstCategories.ItemsSource = null;
            lstCategories.ItemsSource = Categories;

            // Обновляем список категорий в фильтре
            cmbFilterCategory.Items.Clear();
            cmbFilterCategory.Items.Add("Все категории");
            foreach (var category in Categories)
            {
                cmbFilterCategory.Items.Add(category.Name);
            }
            cmbFilterCategory.SelectedIndex = 0;
        }
    }
}