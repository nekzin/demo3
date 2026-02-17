using System;
using System.Globalization;
using System.Windows.Data;
using demo3.Models;

namespace demo3.Converters
{
    /// <summary>
    /// Конвертер для отображения элементов в ComboBox поставщиков
    /// Обрабатывает как строки ("Все поставщики"), так и объекты Поставщик
    /// </summary>
    public class SupplierDisplayConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Если это строка, возвращаем её как есть
            if (value is string str)
                return str;
            
            // Если это объект Поставщик, возвращаем его имя
            if (value is Поставщик supplier)
                return supplier.Имя ?? "Не указан";
            
            // Для всех остальных типов возвращаем строковое представление
            return value?.ToString() ?? "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Обратное преобразование не требуется для ComboBox
            throw new NotImplementedException();
        }
    }
}

