using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Practice2025One.AppData;
using Practice2025One.Class;

namespace Practice2025One.Pages
{
    public partial class CatalogPage : Page
    {
        private List<RoomTypeViewModel> allRoomTypes;
        
        public CatalogPage()
        {
            InitializeComponent();
        }
        
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadRoomTypes();
            LoadServices();
            InitializeFilters();
        }
        
        private void InitializeFilters()
        {
            // Инициализируем фильтры значениями по умолчанию
            if (PriceFilterComboBox != null && PriceFilterComboBox.Items.Count > 0)
                PriceFilterComboBox.SelectedIndex = 0;
            if (OccupancyFilterComboBox != null && OccupancyFilterComboBox.Items.Count > 0)
                OccupancyFilterComboBox.SelectedIndex = 0;
            if (DiscountFilterCheckBox != null)
                DiscountFilterCheckBox.IsChecked = false;
        }
        
        private void LoadRoomTypes()
        {
            try
            {
                var roomTypes = AppConnect.Model1.RoomTypes.ToList();
                
                allRoomTypes = roomTypes.Select(rt => new RoomTypeViewModel
                {
                    RoomTypeID = rt.RoomTypeID,
                    Name = rt.TypeName,
                    Description = rt.Description ?? "",
                    Price = rt.BasePricePerNight,
                    OldPrice = rt.OldPricePerNight,
                    DiscountPercent = rt.DiscountPercent,
                    MaxOccupancy = rt.MaxOccupancy,
                    IsExpensive = rt.BasePricePerNight > 5000,
                    HasDiscount = rt.OldPricePerNight.HasValue && rt.OldPricePerNight.Value > 0 && rt.DiscountPercent.HasValue,
                    FormattedPrice = FormatPrice(CalculateFinalPrice(rt.BasePricePerNight, rt.OldPricePerNight, rt.DiscountPercent)),
                    FormattedOldPrice = rt.OldPricePerNight.HasValue ? FormatPrice(rt.OldPricePerNight.Value) : "",
                    DiscountText = rt.DiscountPercent.HasValue ? $"-{rt.DiscountPercent.Value}%" : "",
                    ImageSource = LoadImage(rt.ImagePath)
                }).ToList();
                
                ProductsListView.ItemsSource = allRoomTypes;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки тарифов: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void LoadServices()
        {
            try
            {
                // Загружаем все тарифы для фильтрации
                var roomTypes = AppConnect.Model1.RoomTypes.ToList();
                SupplierFilterComboBox.Items.Clear();
                SupplierFilterComboBox.Items.Add(new { RoomTypeID = 0, TypeName = "Все тарифы" });
                foreach (var roomType in roomTypes)
                {
                    SupplierFilterComboBox.Items.Add(roomType);
                }
                if (SupplierFilterComboBox.Items.Count > 0)
                {
                    SupplierFilterComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки тарифов: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private int CalculateFinalPrice(int price, int? oldPrice, int? discountPercent)
        {
            if (oldPrice.HasValue && discountPercent.HasValue && oldPrice.Value > 0)
            {
                return (int)(oldPrice.Value * (1 - discountPercent.Value / 100.0));
            }
            return price;
        }
        
        private string FormatPrice(int price)
        {
            return $"{price} руб.";
        }
        
        private BitmapImage LoadImage(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                return null;
            }
            
            try
            {
                // Нормализуем путь (заменяем прямые слэши на системные разделители)
                string normalizedPath = imagePath.Replace('/', Path.DirectorySeparatorChar);
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, normalizedPath);
                
                if (File.Exists(fullPath))
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    return bitmap;
                }
            }
            catch (Exception ex)
            {
                // Логируем ошибку в отладочном режиме, но не показываем пользователю
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки изображения {imagePath}: {ex.Message}");
            }
            
            return null;
        }
        
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }
        
        private void SelectionChanged_Handler(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }
        
        private void DiscountFilterChanged(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }
        
        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }
        
        private void ApplyFilters()
        {
            if (allRoomTypes == null) return;
            
            var filtered = allRoomTypes.AsEnumerable();
            
            // 1. Фильтр по поиску (название/описание)
            string searchText = SearchTextBox?.Text?.ToLower() ?? "";
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filtered = filtered.Where(rt => 
                    rt.Name.ToLower().Contains(searchText) ||
                    rt.Description.ToLower().Contains(searchText));
            }
            
            // 2. Фильтр по тарифу
            if (SupplierFilterComboBox?.SelectedItem != null)
            {
                try
                {
                    var selected = SupplierFilterComboBox.SelectedItem;
                    if (selected is RoomTypes roomType && roomType.RoomTypeID != 0)
                    {
                        filtered = filtered.Where(rt => rt.RoomTypeID == roomType.RoomTypeID);
                    }
                    else
                    {
                        dynamic dynamicSelected = selected;
                        if (dynamicSelected.RoomTypeID != null && (int)dynamicSelected.RoomTypeID == 0)
                        {
                            // "Все тарифы" - не фильтруем
                        }
                    }
                }
                catch
                {
                    // Игнорируем ошибки фильтрации
                }
            }
            
            // 3. Фильтр по цене
            if (PriceFilterComboBox?.SelectedItem != null)
            {
                var selectedItem = PriceFilterComboBox.SelectedItem as ComboBoxItem;
                string priceTag = selectedItem?.Tag?.ToString();
                
                if (!string.IsNullOrWhiteSpace(priceTag))
                {
                    var priceParts = priceTag.Split('-');
                    if (priceParts.Length == 2 && 
                        int.TryParse(priceParts[0], out int minPrice) && 
                        int.TryParse(priceParts[1], out int maxPrice))
                    {
                        filtered = filtered.Where(rt => rt.Price >= minPrice && rt.Price <= maxPrice);
                    }
                }
            }
            
            // 4. Фильтр по вместимости
            if (OccupancyFilterComboBox?.SelectedItem != null)
            {
                var selectedItem = OccupancyFilterComboBox.SelectedItem as ComboBoxItem;
                string occupancyTag = selectedItem?.Tag?.ToString();
                
                if (!string.IsNullOrWhiteSpace(occupancyTag) && int.TryParse(occupancyTag, out int minOccupancy))
                {
                    if (minOccupancy > 0)
                    {
                        if (minOccupancy == 3)
                        {
                            // 3+ человека
                            filtered = filtered.Where(rt => rt.MaxOccupancy >= minOccupancy);
                        }
                        else
                        {
                            // Точно указанное количество
                            filtered = filtered.Where(rt => rt.MaxOccupancy == minOccupancy);
                        }
                    }
                }
            }
            
            // 5. Фильтр по наличию скидки
            if (DiscountFilterCheckBox?.IsChecked == true)
            {
                filtered = filtered.Where(rt => rt.HasDiscount);
            }
            
            // 6. Сортировка (применяется в конце)
            if (SortComboBox?.SelectedItem != null)
            {
                var selected = SortComboBox.SelectedItem as ComboBoxItem;
                string tag = selected?.Tag?.ToString();
                
                switch (tag)
                {
                    case "Name":
                        filtered = filtered.OrderBy(rt => rt.Name);
                        break;
                    case "PriceAsc":
                        filtered = filtered.OrderBy(rt => rt.Price);
                        break;
                    case "PriceDesc":
                        filtered = filtered.OrderByDescending(rt => rt.Price);
                        break;
                    case "MaxOccupancy":
                        filtered = filtered.OrderBy(rt => rt.MaxOccupancy);
                        break;
                }
            }
            
            ProductsListView.ItemsSource = filtered.ToList();
        }
        
        private void ResetFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "";
            if (SupplierFilterComboBox.Items.Count > 0)
                SupplierFilterComboBox.SelectedIndex = 0;
            if (PriceFilterComboBox.Items.Count > 0)
                PriceFilterComboBox.SelectedIndex = 0;
            if (OccupancyFilterComboBox.Items.Count > 0)
                OccupancyFilterComboBox.SelectedIndex = 0;
            DiscountFilterCheckBox.IsChecked = false;
            if (SortComboBox.Items.Count > 0)
                SortComboBox.SelectedIndex = 0;
            ApplyFilters();
        }
        
        private void AddToCartButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
            if (CurrentUser.IsGuest())
            {
                MessageBox.Show("Для оформления аренды необходимо войти в систему.", 
                              "Требуется авторизация", MessageBoxButton.OK, MessageBoxImage.Information);
                    AppFrame.MainFrame.Navigate(new LoginPage());
                    return;
                }
                
                Button button = sender as Button;
                int roomTypeId = (int)button.Tag;
                
                var roomType = AppConnect.Model1.RoomTypes.FirstOrDefault(rt => rt.RoomTypeID == roomTypeId);
                if (roomType == null)
                {
                    MessageBox.Show("Тариф не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                
                // Переходим на страницу аренды с выбранным тарифом
                // Вместо корзины используем прямое оформление аренды
                AppFrame.MainFrame.Navigate(new ReservationPage(roomTypeId));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
    
    public class RoomTypeViewModel
    {
        public int RoomTypeID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        public int? OldPrice { get; set; }
        public int? DiscountPercent { get; set; }
        public int MaxOccupancy { get; set; }
        public bool IsExpensive { get; set; }
        public bool HasDiscount { get; set; }
        public string FormattedPrice { get; set; }
        public string FormattedOldPrice { get; set; }
        public string DiscountText { get; set; }
        public BitmapImage ImageSource { get; set; }
    }
}

