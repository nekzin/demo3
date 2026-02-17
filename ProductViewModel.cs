using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using demo3.Models;

namespace demo3
{
    public class ProductViewModel : INotifyPropertyChanged
    {
        private readonly Товары _source;

        public ProductViewModel(Товары source)
        {
            _source = source;
        }

        // Наименование товара — берём из Артикул (т.к. это строка), 
        // или можно использовать КатегорияТовара, но Артикул — уникальный идентификатор
        public string Name => _source.Артикул ?? "Без артикула";

        // Категория — из связанной таблицы ТипТовара
        public string Category => _source.НаименованиеТовараNavigation?.Наименование ?? "Без категории";

        public string Description => _source.ОписаниеТовара ?? "Описание отсутствует";

        public string Manufacturer => _source.ПроизводительNavigation?.Имя ?? "Не указан";

        public string Supplier => _source.ПоставщикNavigation?.Имя ?? "Не указан";

        // Цена: double? → преобразуем в decimal для отображения
        public decimal Price => Convert.ToDecimal(_source.Цена ?? 0);

        // Скидка: double? → decimal
        public decimal Discount => Convert.ToDecimal(_source.ДействующаяСкидка ?? 0);

        public string Unit => _source.ЕдиницаИзмерения ?? "шт.";

        // Количество: double? → int (округляем или используем floor)
        public int Stock => (int)(_source.КолВоНаСкладе ?? 0);

        public string ImagePath => _source.Фото ?? "";

        /// <summary>
        /// Источник изображения товара. Если изображение отсутствует, используется заглушка из ресурсов
        /// </summary>
        public ImageSource ImageSource
        {
            get
            {
                try
                {
                    // Если путь к изображению задан и файл существует, загружаем его
                    if (!string.IsNullOrEmpty(ImagePath) && File.Exists(ImagePath))
                    {
                        BitmapImage bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(Path.GetFullPath(ImagePath));
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        bitmap.Freeze();
                        return bitmap;
                    }
                }
                catch
                {
                    // В случае ошибки загрузки используем заглушку
                }

                // Используем заглушку из ресурсов приложения, если изображение отсутствует
                try
                {
                    BitmapImage placeholder = new BitmapImage();
                    placeholder.BeginInit();
                    placeholder.UriSource = new Uri("pack://application:,,,/Resources/picture.png");
                    placeholder.CacheOption = BitmapCacheOption.OnLoad;
                    placeholder.EndInit();
                    placeholder.Freeze();
                    return placeholder;
                }
                catch
                {
                    // Если даже заглушку не удалось загрузить, возвращаем null
                    return null;
                }
            }
        }

        public decimal FinalPrice => Price * (1 - Discount / 100m);
        public Visibility FinalPriceVisibility => Discount > 0 ? Visibility.Visible : Visibility.Collapsed;
        public TextDecorationCollection PriceDecoration => Discount > 0 ? TextDecorations.Strikethrough : null;
        public Brush PriceColor => Discount > 0 ? Brushes.Red : Brushes.Black;
        public Товары Source => _source;
        public int SupplierId => _source.Поставщик ?? 0;
        public Brush BackgroundColor
        {
            get
            {
                if (Stock == 0)
                    return new SolidColorBrush(Color.FromRgb(173, 216, 230)); 
                if (Discount > 15)
                    return new SolidColorBrush(Color.FromRgb(46, 139, 87)); 
                return Brushes.White;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}