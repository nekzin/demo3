using demo3.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace demo3
{
    /// <summary>
    /// Главное окно приложения - список товаров с возможностью поиска, фильтрации и сортировки
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public Пользователи CurrentUser { get; }
        private readonly Dolgdemo3Context _context = new();

        private string _searchText = "";
        private Поставщик? _selectedSupplier;
        private bool _isAscending = true;
        private ObservableCollection<ProductViewModel> _filteredProducts = new();
        private ObservableCollection<ProductViewModel> _allProducts = new();

        /// <summary>
        /// Текст поиска - применяется в реальном времени ко всем текстовым полям товаров
        /// </summary>
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged(nameof(SearchText));
                    // Применяем фильтр в реальном времени
                    ApplyFilter();
                }
            }
        }

        public List<Поставщик> Suppliers { get; set; } = new();
        
        /// <summary>
        /// Выбранный поставщик для фильтрации. null означает "Все поставщики"
        /// </summary>
        public Поставщик? SelectedSupplier
        {
            get => _selectedSupplier;
            set
            {
                if (_selectedSupplier != value)
                {
                    _selectedSupplier = value;
                    OnPropertyChanged(nameof(SelectedSupplier));
                    // Применяем фильтр в реальном времени
                    ApplyFilter();
                }
            }
        }

        public bool IsAdmin => CurrentUser.РольСотрудникаNavigation?.Название == "Администратор";
        
        public bool IsManagerOrAdmin => CurrentUser.РольСотрудникаNavigation?.Название is "Менеджер" or "Администратор";

        /// <summary>
        /// Направление сортировки (true - по возрастанию, false - по убыванию)
        /// </summary>
        public bool IsAscending
        {
            get => _isAscending;
            set
            {
                if (_isAscending != value)
                {
                    _isAscending = value;
                    OnPropertyChanged(nameof(IsAscending));
                    // Применяем фильтр с сохранением параметров сортировки
                    ApplyFilter();
                }
            }
        }

        public ObservableCollection<ProductViewModel> FilteredProducts
        {
            get => _filteredProducts;
            set
            {
                _filteredProducts = value;
                OnPropertyChanged(nameof(FilteredProducts));
            }
        }

        /// <summary>
        /// Показывать ли кнопку "Назад" (не используется в текущей версии, но может быть полезно для будущих расширений)
        /// </summary>
        public bool ShowBackButton { get; set; } = false;

        public MainWindow(Пользователи user)
        {
            CurrentUser = user;
            InitializeComponent();
            DataContext = this;
            
            // Устанавливаем заголовок окна в зависимости от роли пользователя
            string roleName = user.РольСотрудникаNavigation?.Название ?? "Гость";
            Title = $"Система управления товарами - {roleName}";
            
            // Отображаем информацию о текущем пользователе
            txtCurrentUser.Text = $"Пользователь: {user.Фио ?? user.Логин ?? "Гость"}";
            
            LoadDataAsync();
        }

        /// <summary>
        /// Асинхронная загрузка данных из базы данных с обработкой ошибок
        /// </summary>
        private async void LoadDataAsync()
        {
            try
            {
                var products = await _context.Товарыs
                    .Include(t => t.ПроизводительNavigation)
                    .Include(t => t.ПоставщикNavigation)
                    .Include(t => t.НаименованиеТовараNavigation)
                    .ToListAsync();
                
                _allProducts = new ObservableCollection<ProductViewModel>(products.Select(p => new ProductViewModel(p)));
                ApplyFilter();

                // Загружаем список поставщиков для фильтрации
                var suppliersList = await _context.Поставщикs.ToListAsync();
                Suppliers = new List<Поставщик>(suppliersList);
                OnPropertyChanged(nameof(Suppliers));
                
                // Инициализируем ComboBox: сначала "Все поставщики", затем список поставщиков
                SupplierFilter.Items.Clear();
                SupplierFilter.Items.Add("Все поставщики");
                foreach (var supplier in Suppliers)
                {
                    SupplierFilter.Items.Add(supplier);
                }
                SupplierFilter.SelectedIndex = 0;
                SelectedSupplier = null;

                // Скрываем панель поиска/фильтра для гостя и клиента
                SearchPanel.Visibility = IsManagerOrAdmin ? Visibility.Visible : Visibility.Collapsed;

                // Устанавливаем начальную сортировку
                SortCombo.SelectedIndex = 0; // По возрастанию по умолчанию
            }
            catch (DbUpdateException dbEx)
            {
                MessageBox.Show(
                    $"Ошибка при работе с базой данных. Возможно, потеряно подключение к серверу.\n\n" +
                    $"Детали: {dbEx.Message}\n\n" +
                    $"Проверьте подключение к базе данных и повторите попытку.",
                    "Ошибка подключения к базе данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Произошла ошибка при загрузке товаров.\n\n" +
                    $"Детали: {ex.Message}\n\n" +
                    $"Если ошибка повторяется, обратитесь к администратору системы.",
                    "Ошибка загрузки данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Обработчик двойного клика по товару для редактирования (только для администратора)
        /// </summary>
        private void ProductsList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // Редактирование доступно ТОЛЬКО администратору
            if (!IsAdmin)
            {
                MessageBox.Show(
                    "Редактирование товаров доступно только администратору.",
                    "Доступ запрещен",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            if (ProductsList.SelectedItem is ProductViewModel selected)
            {
                try
                {
                    // Находим исходный товар из базы данных
                    var original = _context.Товарыs
                        .Include(t => t.ПроизводительNavigation)
                        .Include(t => t.ПоставщикNavigation)
                        .Include(t => t.НаименованиеТовараNavigation)
                        .FirstOrDefault(t => t.Артикул == selected.Name);
                    
                    if (original != null)
                    {
                        var editWindow = new ProductEditWindow(CurrentUser, original, this);
                        editWindow.Title = $"Редактирование товара: {original.Артикул}";
                        editWindow.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Не удалось найти товар в базе данных. Возможно, он был удален.",
                            "Товар не найден",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        RefreshData(); // Обновляем список
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Ошибка при открытии формы редактирования: {ex.Message}",
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Применяет фильтры поиска и поставщика, а также сортировку к списку товаров
        /// Все параметры работают совместно и в реальном времени
        /// </summary>
        private void ApplyFilter()
        {
            try
            {
                var query = _allProducts.AsEnumerable();

                // Применяем поиск по всем текстовым полям
                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    string term = SearchText.ToLower().Trim();
                    query = query.Where(p =>
                        (p.Name?.ToLower().Contains(term) ?? false) ||
                        (p.Category?.ToLower().Contains(term) ?? false) ||
                        (p.Description?.ToLower().Contains(term) ?? false) ||
                        (p.Manufacturer?.ToLower().Contains(term) ?? false) ||
                        (p.Supplier?.ToLower().Contains(term) ?? false) ||
                        (p.Unit?.ToLower().Contains(term) ?? false));
                }

                // Применяем фильтр по поставщику
                if (SelectedSupplier != null)
                {
                    query = query.Where(p => p.SupplierId == SelectedSupplier.IdПоставщика);
                }

                // Применяем сортировку по количеству на складе (сохраняем выбранное направление)
                query = IsAscending
                    ? query.OrderBy(p => p.Stock)
                    : query.OrderByDescending(p => p.Stock);

                // Обновляем отображаемый список
                FilteredProducts.Clear();
                foreach (var p in query)
                {
                    FilteredProducts.Add(p);
                }

                // Обновляем статус поиска в интерфейсе
                OnPropertyChanged(nameof(FilteredProducts));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при применении фильтров: {ex.Message}",
                    "Ошибка фильтрации",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Обработчик изменения текста в поле поиска - работает в реальном времени
        /// </summary>
        private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            SearchText = SearchBox.Text;
        }

        /// <summary>
        /// Обработчик изменения выбранного поставщика в фильтре
        /// </summary>
        private void SupplierFilter_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Если выбран первый элемент ("Все поставщики"), сбрасываем фильтр
            if (SupplierFilter.SelectedIndex == 0 || SupplierFilter.SelectedItem is string)
            {
                SelectedSupplier = null;
            }
            else
            {
                SelectedSupplier = SupplierFilter.SelectedItem as Поставщик;
            }
        }

        /// <summary>
        /// Обработчик изменения направления сортировки
        /// </summary>
        private void SortCombo_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (SortCombo.SelectedIndex == 0)
                IsAscending = true; // По возрастанию
            else if (SortCombo.SelectedIndex == 1)
                IsAscending = false; // По убыванию
        }

        /// <summary>
        /// Обработчик кнопки "Добавить товар" (только для администратора)
        /// </summary>
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!IsAdmin)
            {
                MessageBox.Show(
                    "Добавление товаров доступно только администратору.",
                    "Доступ запрещен",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            try
            {
                var editWindow = new ProductEditWindow(CurrentUser, null, this);
                editWindow.Title = "Добавление нового товара";
                editWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при открытии формы добавления товара: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Обновляет список товаров из базы данных
        /// Вызывается после добавления/редактирования/удаления товаров
        /// </summary>
        public void RefreshData()
        {
            LoadDataAsync();
        }

        /// <summary>
        /// Обработчик кнопки "Выход" - возвращает к окну входа
        /// </summary>
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var result = MessageBox.Show(
                    "Вы уверены, что хотите выйти из системы?",
                    "Подтверждение выхода",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    var loginWindow = new LoginWindow();
                    loginWindow.Show();
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при выходе из системы: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Обработчик кнопки "Назад" (для будущих расширений навигации)
        /// </summary>
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            // В текущей версии приложения навигация назад не требуется,
            // но функция может быть полезна для будущих расширений
            try
            {
                var result = MessageBox.Show(
                    "Вы уверены, что хотите вернуться назад?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    var loginWindow = new LoginWindow();
                    loginWindow.Show();
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при навигации: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
        private void BtnViewOrders_Click(object sender, RoutedEventArgs e)
        {
            var ordersWindow = new OrdersWindow(CurrentUser);
            ordersWindow.ShowDialog();
        }
        private void BtnCreateOrder_Click(object sender, RoutedEventArgs e)
        {
            var orderWindow = new OrderCreateWindow(CurrentUser, null, this);
            orderWindow.ShowDialog();
        }

        // INotifyPropertyChanged implementation
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
