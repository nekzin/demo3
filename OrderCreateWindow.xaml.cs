// OrderCreateWindow.xaml.cs
using demo3.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;


namespace demo3
{
    // Простая модель строки в корзине
    public class CartItem : INotifyPropertyChanged
    {
        public Товары Товар { get; set; }
        private int _quantity = 1;
        public int Количество
        {
            get => _quantity;
            set { _quantity = Math.Max(1, value); OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public partial class OrderCreateWindow : Window
    {
        private readonly Пользователи _currentUser;
        private readonly MainWindow? _parent;
        private readonly OrderViewModel? _orderToEdit;
        private List<ПунктыВыдачи> _pickupPoints = new();
        private List<Товары> _availableProducts = new();
        private BindingList<CartItem> _cart = new();
        private bool IsAdmin => _currentUser?.РольСотрудникаNavigation?.Название == "Администратор";
        public OrderCreateWindow(Пользователи user, OrderViewModel? orderToEdit, MainWindow? parent = null)
        {
            _currentUser = user;
            _parent = parent;
            _orderToEdit = orderToEdit;
            InitializeComponent();
            Title = orderToEdit == null ? "Оформление заказа" : "Редактирование заказа";
            LoadDataAsync();
            Loaded += OrderCreateWindow_Loaded;
        }
        private void OrderCreateWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (!IsAdmin)
            {
                BtnPlaceOrder.IsEnabled = false;
                BtnAddToCart.IsEnabled = false;
                BtnRemoveFromCart.IsEnabled = false;
            }
        }
        private async void LoadDataAsync()
        {
            try
            {
                using var context = new Dolgdemo3Context();
                _pickupPoints = await context.ПунктыВыдачиs.ToListAsync();
                _availableProducts = await context.Товарыs
                    .Include(t => t.НаименованиеТовараNavigation)
                    .Include(t => t.ПроизводительNavigation)
                    .Include(t => t.ПоставщикNavigation)
                    .Where(t => t.КолВоНаСкладе > 0)
                    .ToListAsync();
                PickupPointCombo.ItemsSource = _pickupPoints;
                ProductsList.ItemsSource = _availableProducts;
                CartItemsList.ItemsSource = _cart;
                if (_orderToEdit != null)
                {
                    // Fill form fields from _orderToEdit
                    DeliveryDatePicker.SelectedDate = _orderToEdit.ДатаДоставки;
                    // Find and select pickup point by address
                    PickupPointCombo.SelectedItem = _pickupPoints.FirstOrDefault(p => p.Адрес == _orderToEdit.АдресПунктаВыдачи);
                    // Load cart from DB
                    _cart.Clear();
                    var orderNum = _orderToEdit.НомерЗаказа;
                    var состав = context.СоставЗаказаs
                        .Where(s => s.НомерЗаказа == orderNum)
                        .Include(s => s.АртикулЗаказаNavigation)
                        .ToList();
                    foreach (var line in состав)
                    {
                        if (line.АртикулЗаказаNavigation != null)
                            _cart.Add(new CartItem { Товар = line.АртикулЗаказаNavigation, Количество = line.Количество ?? 1 });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsList.SelectedItem is not Товары selectedProduct)
            {
                MessageBox.Show("Выберите товар из списка.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (_cart.Any(c => c.Товар.Артикул == selectedProduct.Артикул))
            {
                MessageBox.Show("Этот товар уже добавлен в заказ.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            _cart.Add(new CartItem { Товар = selectedProduct });
        }

        private void BtnRemoveFromCart_Click(object sender, RoutedEventArgs e)
        {
            if (CartItemsList.SelectedItem is CartItem item)
                _cart.Remove(item);
        }

        private async void BtnPlaceOrder_Click(object sender, RoutedEventArgs e)
        {
            if (!IsAdmin) return;
            if (_cart.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один товар в заказ.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (PickupPointCombo.SelectedItem is not ПунктыВыдачи selectedPoint)
            {
                MessageBox.Show("Выберите пункт выдачи.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            using var context = new Dolgdemo3Context();
            if (_orderToEdit == null)
            {
                // Adding new order (original logic)
                var order = new Заказ
                {
                    ДатаЗаказа = DateTime.Now,
                    ДатаДоставки = DeliveryDatePicker.SelectedDate,
                    АдресПунктаВыдачи = selectedPoint.IdПунктаВыдачи,
                    ФиоАвторизированногоКлиента = _currentUser.Фио ?? _currentUser.Логин,
                    КодДляПолучения = new Random().Next(100000, 999999),
                    СтатусЗаказа = "В обработке"
                };
                int maxOrderNumber = await context.Заказs.AnyAsync()
                    ? await context.Заказs.MaxAsync(o => o.НомерЗаказа)
                    : 0;
                order.НомерЗаказа = maxOrderNumber + 1;
                context.Заказs.Add(order);
                foreach (var cartItem in _cart)
                {
                    var orderLine = new СоставЗаказа
                    {
                        НомерЗаказа = order.НомерЗаказа,
                        АртикулЗаказа = cartItem.Товар.Артикул,
                        Количество = cartItem.Количество
                    };
                    context.СоставЗаказаs.Add(orderLine);
                    var product = await context.Товарыs.FindAsync(cartItem.Товар.Артикул);
                    if (product != null)
                        product.КолВоНаСкладе -= cartItem.Количество;
                }
                await context.SaveChangesAsync();
                MessageBox.Show($"Заказ №{order.НомерЗаказа} успешно оформлен!\nВаш код получения: {order.КодДляПолучения}","Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                // Editing existing order
                var order = await context.Заказs.FirstOrDefaultAsync(z => z.НомерЗаказа == _orderToEdit.НомерЗаказа);
                if (order == null)
                {
                    MessageBox.Show("Заказ не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                order.ДатаДоставки = DeliveryDatePicker.SelectedDate;
                order.АдресПунктаВыдачи = selectedPoint.IdПунктаВыдачи;
                //order.СтатусЗаказа = ??; // (optionally add drop-down to edit status)
                // Replace состав заказа
                var oldItems = context.СоставЗаказаs.Where(s => s.НомерЗаказа == order.НомерЗаказа);
                context.СоставЗаказаs.RemoveRange(oldItems);
                foreach (var cartItem in _cart)
                {
                    var orderLine = new СоставЗаказа
                    {
                        НомерЗаказа = order.НомерЗаказа,
                        АртикулЗаказа = cartItem.Товар.Артикул,
                        Количество = cartItem.Количество
                    };
                    context.СоставЗаказаs.Add(orderLine);
                }
                await context.SaveChangesAsync();
                MessageBox.Show($"Заказ №{order.НомерЗаказа} обновлён.", "Успех");
            }
            _parent?.RefreshData();
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}