using demo3;
using demo3.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;

namespace demo3
{
    public partial class OrdersWindow : Window
    {
        private readonly Пользователи _currentUser;
        public OrdersWindow(Пользователи currentUser)
        {
            _currentUser = currentUser;
            InitializeComponent();
            Loaded += OrdersWindow_Loaded;
            LoadOrdersAsync();
        }

        private void OrdersWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Show/hide Add button (admin only)
            BtnAddOrder.Visibility = IsAdmin() ? Visibility.Visible : Visibility.Collapsed;
        }

        private bool IsAdmin() => _currentUser?.РольСотрудникаNavigation?.Название == "Администратор";

        private async void LoadOrdersAsync()
        {
            try
            {
                using var context = new Dolgdemo3Context();

                // Шаг 1: Асинхронно получаем данные из БД (до GroupBy)
                var groupedData = await context.Заказs
                    .Include(z => z.АдресПунктаВыдачиNavigation)
                    .Join(
                        context.СоставЗаказаs,
                        заказ => заказ.НомерЗаказа,
                        состав => состав.НомерЗаказа,
                        (заказ, состав) => new
                        {
                            Заказ = заказ,
                            Артикул = состав.АртикулЗаказа
                        })
                    .GroupBy(x => x.Заказ.НомерЗаказа)
                    .ToListAsync(); // ← await здесь корректен!

                // Шаг 2: Обрабатываем в памяти (синхронно)
                var orders = groupedData
                    .AsEnumerable()
                    .Select(g => new OrderViewModel
                    {
                        НомерЗаказа = g.Key,
                        АртикулЗаказа = string.Join(", ", g.Select(x => x.Артикул).Where(a => a != null).Take(3)),
                        СтатусЗаказа = g.First().Заказ.СтатусЗаказа,
                        АдресПунктаВыдачи = g.First().Заказ.АдресПунктаВыдачиNavigation?.Адрес,
                        ДатаЗаказа = g.First().Заказ.ДатаЗаказа,
                        ДатаДоставки = g.First().Заказ.ДатаДоставки
                    })
                    .ToList();
                OrdersList.ItemsSource = new ObservableCollection<OrderViewModel>(orders ?? new List<OrderViewModel>());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new OrderCreateWindow(_currentUser, null);
            editWindow.ShowDialog();
            LoadOrdersAsync();
        }

        private void BtnEditOrder_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersList.SelectedItem is OrderViewModel selected)
            {
                var editWindow = new OrderCreateWindow(_currentUser, selected);
                editWindow.ShowDialog();
                LoadOrdersAsync();
            }
        }

        private void BtnDeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersList.SelectedItem is OrderViewModel selected)
            {
                var result = MessageBox.Show($"Удалить заказ №{selected.НомерЗаказа}?", "Подтвердите удаление", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using var context = new Dolgdemo3Context();
                        var order = context.Заказs.FirstOrDefault(z => z.НомерЗаказа == selected.НомерЗаказа);
                        if (order != null)
                        {
                            // Удалить из состава заказа
                            var состав = context.СоставЗаказаs.Where(s => s.НомерЗаказа == order.НомерЗаказа);
                            context.СоставЗаказаs.RemoveRange(состав);
                            // Удалить сам заказ
                            context.Заказs.Remove(order);
                            context.SaveChanges();
                            MessageBox.Show("Заказ удалён.", "Успех");
                            LoadOrdersAsync();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        // Double-click row: edit (admin only)
        private void OrdersList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (IsAdmin())
                BtnEditOrder_Click(sender, e);
        }
    }
 
}