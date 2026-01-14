using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using FinanceFlow.Models;

namespace FinanceFlow.Utils
{
    /// Конвертер для отображения цвета суммы в зависимости от типа транзакции
    public class AmountToColorConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length >= 2 && values[0] is TransactionType type)
            {
                return type == TransactionType.Income
                    ? new SolidColorBrush(Color.FromRgb(39, 174, 96))    // Зелёный 
                    : new SolidColorBrush(Color.FromRgb(231, 76, 60));   // Красный 
            }

            return Brushes.Black; // По умолчанию чёрный
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}