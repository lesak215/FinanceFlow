using System;
using System.Linq;
using System.Windows;

namespace FinanceFlow
{
    public partial class ReportWindow : Window
    {
        private readonly Services.IReport _report;

        public ReportWindow(Services.IReport report)
        {
            InitializeComponent();
            _report = report;
            InitializeReport();
        }

        private void InitializeReport()
        {
            txtTitle.Text = _report.Title;
            txtReportType.Text = _report.Title;
            txtReportContent.Text = _report.Generate();
        }

        private void BtnCopy_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Clipboard.SetText(txtReportContent.Text);
                MessageBox.Show("Отчет скопирован в буфер обмена",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось скопировать отчет: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            // Используем WPF SaveFileDialog
            var saveDialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Текстовый файл (*.txt)|*.txt|Все файлы (*.*)|*.*",
                FileName = $"Отчет_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };

            if (saveDialog.ShowDialog() == true)  // В WPF возвращает bool
            {
                try
                {
                    System.IO.File.WriteAllText(saveDialog.FileName, txtReportContent.Text);
                    MessageBox.Show($"Отчет сохранен в файл:\n{saveDialog.FileName}",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось сохранить файл: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnChart_Click(object sender, RoutedEventArgs e)
        {
            var chartData = _report.GetChartData();
            if (chartData.Any())
            {
                MessageBox.Show($"Данные для диаграммы загружены\n" +
                    $"Элементов: {chartData.Count}\n" +
                    $"Сумма: {chartData.Values.Sum():N2} ₽",
                    "Данные диаграммы", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Нет данных для построения диаграммы",
                    "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}