using demo3.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.IO;
using Microsoft.Win32;

namespace demo3
{
    /// <summary>
    /// Окно для добавления и редактирования товаров
    /// Доступно только администратору
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        /// <summary>
        /// Статический флаг для предотвращения открытия нескольких окон редактирования одновременно
        /// </summary>
        private static bool _isOpen = false;
        
        private readonly Пользователи _user;
        private readonly MainWindow _parent;
        private readonly Товары _product;
        private readonly bool _isNew;
        private string? _newImagePath;
        private readonly string _placeholderImagePath = "pack://application:,,,/Resources/picture.png";

        /// <summary>
        /// Конструктор окна редактирования/добавления товара
        /// </summary>
        /// <param name="user">Текущий пользователь (должен быть администратором)</param>
        /// <param name="product">Товар для редактирования (null при добавлении нового)</param>
        /// <param name="parent">Родительское окно (MainWindow) для обновления списка</param>
        public ProductEditWindow(Пользователи user, Товары? product, MainWindow parent)
        {
            // Проверяем, что окно редактирования не открыто
            if (_isOpen)
            {
                MessageBox.Show(
                    "Окно редактирования товара уже открыто.\n\n" +
                    "Нельзя открыть несколько окон редактирования одновременно. " +
                    "Закройте текущее окно редактирования перед открытием нового.",
                    "Предупреждение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }
            
            _isOpen = true;
            _user = user;
            _parent = parent;
            _product = product ?? new Товары();
            _isNew = product == null;
            
            InitializeComponent();
            
            // Устанавливаем заголовок окна
            Title = _isNew ? "Добавление нового товара" : $"Редактирование товара: {_product.Артикул}";
            
            // Скрываем кнопку удаления при добавлении нового товара
            BtnDelete.Visibility = _isNew ? Visibility.Collapsed : Visibility.Visible;
            
            // Показываем ID при редактировании (read-only) и делаем Артикул read-only
            if (!_isNew)
            {
                IdLabel.Visibility = Visibility.Visible;
                IdBox.Visibility = Visibility.Visible;
                IdBox.Text = _product.Артикул ?? "";
                // При редактировании артикул (ID) не может быть изменен
                NameBox.IsReadOnly = true;
                NameBox.Background = System.Windows.Media.Brushes.LightGray;
            }
            
            LoadLists();
            if (!_isNew) LoadData();
        }

        /// <summary>
        /// Освобождаем флаг при закрытии окна
        /// </summary>
        protected override void OnClosed(EventArgs e)
        {
            _isOpen = false;
            base.OnClosed(e);
        }

        /// <summary>
        /// Устанавливает источник изображения для товара
        /// Если изображение отсутствует или не найдено, используется заглушка из ресурсов
        /// </summary>
        private void SetImageSource(string? imagePath)
        {
            try
            {
                BitmapImage bitmap = new BitmapImage();
                
                // Если путь пустой или файл не существует, используем заглушку
                if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
                {
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(_placeholderImagePath);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    bitmap.Freeze();
                    ProductImage.Source = bitmap;
                    return;
                }

                // Загружаем изображение из файла
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(Path.GetFullPath(imagePath));
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();
                ProductImage.Source = bitmap;
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show(
                    "Файл изображения не найден по указанному пути.\n\n" +
                    $"Путь: {imagePath}\n\n" +
                    "Будет использована заглушка изображения.",
                    "Файл не найден",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                SetImageSource(null); // Используем заглушку
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось загрузить изображение товара.\n\n" +
                    $"Детали: {ex.Message}\n\n" +
                    "Будет использована заглушка изображения.",
                    "Ошибка загрузки изображения",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                SetImageSource(null); // Используем заглушку
            }
        }

        /// <summary>
        /// Обработчик выбора изображения товара
        /// </summary>
        private void BtnSelectImage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new OpenFileDialog
                {
                    Filter = "Изображения (*.png;*.jpeg;*.jpg;*.bmp)|*.png;*.jpeg;*.jpg;*.bmp|Все файлы (*.*)|*.*",
                    Title = "Выберите изображение товара"
                };

                if (dialog.ShowDialog() == true)
                {
                    // Проверяем размер файла (не более 10 МБ)
                    var fileInfo = new FileInfo(dialog.FileName);
                    if (fileInfo.Length > 10 * 1024 * 1024)
                    {
                        MessageBox.Show(
                            "Размер выбранного файла превышает 10 МБ.\n\n" +
                            "Пожалуйста, выберите файл меньшего размера.",
                            "Слишком большой файл",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }

                    _newImagePath = dialog.FileName;
                    SetImageSource(_newImagePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при выборе изображения: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Загружает справочники (категории, производители, поставщики) в выпадающие списки
        /// </summary>
        private async void LoadLists()
        {
            try
            {
                using var context = new Dolgdemo3Context();
                
                var categories = await context.ТипТовараs.ToListAsync();
                var manufacturers = await context.Производительs.ToListAsync();
                var suppliers = await context.Поставщикs.ToListAsync();

                CategoryCombo.ItemsSource = categories;
                ManufacturerCombo.ItemsSource = manufacturers;
                SupplierCombo.ItemsSource = suppliers;
            }
            catch (DbUpdateException dbEx)
            {
                MessageBox.Show(
                    $"Ошибка подключения к базе данных при загрузке справочников.\n\n" +
                    $"Детали: {dbEx.Message}\n\n" +
                    "Проверьте подключение к базе данных и повторите попытку.",
                    "Ошибка подключения к базе данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка загрузки справочников.\n\n" +
                    $"Детали: {ex.Message}\n\n" +
                    "Если ошибка повторяется, обратитесь к администратору.",
                    "Ошибка загрузки данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Загружает данные существующего товара в поля формы при редактировании
        /// </summary>
        private void LoadData()
        {
            try
            {
                NameBox.Text = _product.Артикул ?? "";
                DescriptionBox.Text = _product.ОписаниеТовара ?? "";
                PriceBox.Text = _product.Цена?.ToString("F2") ?? "0.00";
                DiscountBox.Text = _product.ДействующаяСкидка?.ToString("F2") ?? "0.00";
                UnitBox.Text = _product.ЕдиницаИзмерения ?? "";
                StockBox.Text = _product.КолВоНаСкладе?.ToString("F0") ?? "0";

                if (_product.НаименованиеТовара.HasValue)
                    CategoryCombo.SelectedValue = _product.НаименованиеТовара.Value;
                if (_product.Производитель.HasValue)
                    ManufacturerCombo.SelectedValue = _product.Производитель.Value;
                if (_product.Поставщик.HasValue)
                    SupplierCombo.SelectedValue = _product.Поставщик.Value;

                SetImageSource(_product.Фото);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при загрузке данных товара: {ex.Message}",
                    "Ошибка загрузки данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Валидация данных перед сохранением
        /// </summary>
        private bool ValidateInput(out string errorMessage)
        {
            errorMessage = "";

            // Проверка артикула (обязательное поле)
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                errorMessage = "Артикул (наименование товара) является обязательным полем.\n\n" +
                               "Пожалуйста, введите артикул товара.";
                NameBox.Focus();
                return false;
            }

            // Проверка цены (обязательное поле, должно быть положительным числом)
            if (!decimal.TryParse(PriceBox.Text, out decimal price) || price <= 0)
            {
                errorMessage = "Цена товара должна быть положительным числом.\n\n" +
                               "Введите корректную цену в рублях (например, 99.99).\n" +
                               "Цена не может быть отрицательной или равной нулю.";
                PriceBox.Focus();
                return false;
            }

            // Проверка количества на складе (должно быть неотрицательным числом)
            if (!int.TryParse(StockBox.Text, out int stock) || stock < 0)
            {
                errorMessage = "Количество на складе должно быть неотрицательным числом.\n\n" +
                               "Введите корректное количество (например, 0, 10, 100).\n" +
                               "Количество не может быть отрицательным.";
                StockBox.Focus();
                return false;
            }

            // Проверка скидки (должна быть неотрицательным числом)
            if (!string.IsNullOrWhiteSpace(DiscountBox.Text))
            {
                if (!double.TryParse(DiscountBox.Text, out double discount) || discount < 0 || discount > 100)
                {
                    errorMessage = "Скидка должна быть числом от 0 до 100 процентов.\n\n" +
                                   "Введите корректное значение скидки (например, 10 для 10%).";
                    DiscountBox.Focus();
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Обработчик сохранения товара (добавление или редактирование)
        /// </summary>
        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация данных
                if (!ValidateInput(out string errorMessage))
                {
                    MessageBox.Show(
                        errorMessage,
                        "Ошибка валидации данных",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                // Обработка изображения
                // Обработка изображения
                string? imagePath = _product.Фото;

                if (!string.IsNullOrEmpty(_newImagePath))
                {
                    // Удаляем старое изображение, если оно существует
                    if (!string.IsNullOrEmpty(imagePath))
                    {
                        string oldFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, imagePath);
                        try
                        {
                            if (File.Exists(oldFilePath))
                                File.Delete(oldFilePath);
                        }
                        catch (Exception ex)
                        {
                            // Опционально: можно вывести предупреждение, но не останавливать сохранение
                            MessageBox.Show(
                                $"Не удалось удалить старое изображение:\n{ex.Message}\n\n" +
                                "Новое изображение будет сохранено, но старое останется на диске.",
                                "Предупреждение",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                        }
                    }

                    // Копируем новое изображение в Resources и сохраняем относительный путь
                    string resourcesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");
                    Directory.CreateDirectory(resourcesFolder);
                    string safeName = NameBox.Text?.Trim() ?? "product";
                    foreach (char invalidChar in Path.GetInvalidFileNameChars())
                        safeName = safeName.Replace(invalidChar, '_');
                    string fileName = $"{safeName}_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(_newImagePath)}";
                    string destPath = Path.Combine(resourcesFolder, fileName);
                    File.Copy(_newImagePath, destPath, true);
                    imagePath = $"Resources\\{fileName}";
                }

                // Обновление модели товара
                string article = NameBox.Text.Trim();
                
                // При добавлении нового товара проверяем уникальность артикула
                if (_isNew)
                {
                    using var checkContext = new Dolgdemo3Context();
                    bool exists = await checkContext.Товарыs.AnyAsync(t => t.Артикул == article);
                    if (exists)
                    {
                        MessageBox.Show(
                            $"Товар с артикулом '{article}' уже существует в базе данных.\n\n" +
                            "Пожалуйста, введите другой артикул.",
                            "Артикул уже существует",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        NameBox.Focus();
                        return;
                    }
                    _product.Артикул = article;
                }

                _product.ОписаниеТовара = DescriptionBox.Text?.Trim();
                _product.Цена = (double)decimal.Parse(PriceBox.Text);
                _product.ДействующаяСкидка = double.TryParse(DiscountBox.Text, out var discount) ? discount : 0;
                _product.ЕдиницаИзмерения = UnitBox.Text?.Trim();
                _product.КолВоНаСкладе = int.Parse(StockBox.Text);
                _product.НаименованиеТовара = (CategoryCombo.SelectedItem as ТипТовара)?.Id;
                _product.Производитель = (ManufacturerCombo.SelectedItem as Производитель)?.IdПроизводителя;
                _product.Поставщик = (SupplierCombo.SelectedItem as Поставщик)?.IdПоставщика;
                _product.Фото = imagePath;

                // Сохранение в базу данных
                using var context = new Dolgdemo3Context();

                if (_isNew)
                {
                    context.Товарыs.Add(_product);
                }
                else
                {
                    // При редактировании подключаем существующий объект к контексту
                    context.Товарыs.Attach(_product);
                    context.Entry(_product).State = EntityState.Modified;
                }

                await context.SaveChangesAsync();

                // Обновляем изображение на экране
                SetImageSource(imagePath);

                MessageBox.Show(
                    _isNew ? "Товар успешно добавлен в базу данных." : "Изменения успешно сохранены.",
                    "Успешно",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                _parent?.RefreshData();
                Close();
            }
            catch (DbUpdateException dbEx)
            {
                MessageBox.Show(
                    $"Ошибка при сохранении данных в базу данных.\n\n" +
                    $"Детали: {dbEx.Message}\n\n" +
                    "Проверьте подключение к базе данных и повторите попытку.",
                    "Ошибка сохранения в базу данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (FormatException formatEx)
            {
                MessageBox.Show(
                    $"Ошибка формата данных: {formatEx.Message}\n\n" +
                    "Пожалуйста, проверьте корректность введенных данных.",
                    "Ошибка формата данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось сохранить товар.\n\n" +
                    $"Детали: {ex.Message}\n\n" +
                    "Если ошибка повторяется, обратитесь к администратору.",
                    "Ошибка сохранения",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Сохраняет изображение товара с изменением размера до 300x200 пикселей (сохраняя пропорции)
        /// Все операции с BitmapImage выполняются на UI потоке.
        /// </summary>
        private async Task<string> SaveResizedImageAsync(string sourcePath)
        {
            try
            {
                // Создаем папку для изображений товаров, если её нет
                string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductImages");
                Directory.CreateDirectory(imagesFolder);

                // Генерируем уникальное имя файла на основе артикула и времени
                string safeName = NameBox.Text?.Trim() ?? "product";
                foreach (char invalidChar in Path.GetInvalidFileNameChars())
                {
                    safeName = safeName.Replace(invalidChar, '_');
                }
                string fileName = $"{safeName}_{DateTime.Now:yyyyMMddHHmmss}.jpg";
                string destPath = Path.Combine(imagesFolder, fileName);

                // Загружаем исходное изображение и обрабатываем - всё на UI потоке
                BitmapImage originalBitmap = new BitmapImage();
                originalBitmap.BeginInit();
                originalBitmap.UriSource = new Uri(Path.GetFullPath(sourcePath));
                originalBitmap.CacheOption = BitmapCacheOption.OnLoad;
                originalBitmap.EndInit();
                originalBitmap.Freeze();

                // Вычисляем масштаб для изменения размера до 300x200 (сохраняя пропорции)
                double scaleX = 300.0 / originalBitmap.PixelWidth;
                double scaleY = 200.0 / originalBitmap.PixelHeight;
                double scale = Math.Min(scaleX, scaleY); // Используем меньший масштаб для сохранения пропорций

                // Применяем трансформацию масштабирования
                TransformedBitmap transformedBitmap = new TransformedBitmap();
                transformedBitmap.BeginInit();
                transformedBitmap.Source = originalBitmap;
                transformedBitmap.Transform = new ScaleTransform(scale, scale);
                transformedBitmap.EndInit();
                transformedBitmap.Freeze();

                // Создаем фрейм из преобразованного изображения
                BitmapFrame frame = BitmapFrame.Create(transformedBitmap);

                // Сохраняем как JPEG (файловые операции можно выполнять в фоновом потоке, но здесь мы делаем это сразу)
                JpegBitmapEncoder encoder = new JpegBitmapEncoder();
                encoder.Frames.Add(frame);

                // Сохраняем файл (это можно сделать и в фоновом потоке, но для простоты оставим в основном)
                using (FileStream destStream = new FileStream(destPath, FileMode.Create))
                {
                    encoder.Save(destStream);
                }

                return destPath;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при обработке изображения: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Обработчик кнопки "Отмена" - закрывает окно без сохранения
        /// </summary>
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var result = MessageBox.Show(
                    "Вы уверены, что хотите отменить изменения?\n\n" +
                    "Все несохраненные данные будут потеряны.",
                    "Подтверждение отмены",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    Close();
                }
            }
            catch (Exception ex)
            {
                Close(); // В случае ошибки все равно закрываем окно
            }
        }

        /// <summary>
        /// Обработчик кнопки "Удалить" - удаляет товар из базы данных
        /// Товары, присутствующие в заказах, удалить нельзя
        /// </summary>
        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_isNew)
                return;

            try
            {
                var result = MessageBox.Show(
                    "Вы уверены, что хотите удалить этот товар?\n\n" +
                    "Это действие нельзя отменить.\n\n" +
                    "Товар, присутствующий в заказах, удалить нельзя.",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result != MessageBoxResult.Yes)
                    return;

                using var context = new Dolgdemo3Context();
                
                // Проверяем, есть ли товар в заказах
                bool hasOrders = await context.СоставЗаказаs.AnyAsync(o => o.АртикулЗаказа == _product.Артикул);
                if (hasOrders)
                {
                    MessageBox.Show(
                        "Нельзя удалить товар, который присутствует в заказах.\n\n" +
                        "Сначала удалите товар из всех заказов, затем повторите попытку.",
                        "Удаление запрещено",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                    return;
                }

                // Удаляем изображение товара, если оно есть
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _product.Фото);
                if (!string.IsNullOrEmpty(_product.Фото) && File.Exists(fullPath))
                {
                    try
                    {
                        File.Delete(fullPath);
                    }
                    catch (Exception deleteEx)
                    {
                        MessageBox.Show(
                            $"Предупреждение: Не удалось удалить изображение товара.\n\n" +
                            $"Детали: {deleteEx.Message}\n\n" +
                            "Товар будет удален из базы данных, но изображение останется в папке.",
                            "Предупреждение",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                    }
                }

                // Удаляем товар из базы данных
                context.Товарыs.Remove(_product);
                await context.SaveChangesAsync();

                MessageBox.Show(
                    "Товар успешно удален из базы данных.",
                    "Успешно",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                _parent?.RefreshData();
                Close();
            }
            catch (DbUpdateException dbEx)
            {
                MessageBox.Show(
                    $"Ошибка при удалении товара из базы данных.\n\n" +
                    $"Детали: {dbEx.Message}\n\n" +
                    "Проверьте подключение к базе данных и повторите попытку.",
                    "Ошибка удаления",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при удалении товара.\n\n" +
                    $"Детали: {ex.Message}\n\n" +
                    "Если ошибка повторяется, обратитесь к администратору.",
                    "Ошибка удаления",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
