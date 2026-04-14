using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Practice2025One.AppData;
using Practice2025One.Class;
using Practice2025One.Windows;

namespace Practice2025One.Pages
{
    public partial class RoomTypesManagementPage : Page
    {
        public RoomTypesManagementPage()
        {
            InitializeComponent();
        }
        
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsManager() && !CurrentUser.IsAdmin())
            {
                MessageBox.Show("Доступ запрещен. Требуются права менеджера или администратора.", 
                              "Доступ запрещен", MessageBoxButton.OK, MessageBoxImage.Warning);
                AppFrame.MainFrame.Navigate(new CatalogPage());
                return;
            }
            
            LoadRoomTypes();
            
            // Показываем кнопку удаления только для администратора
            if (DeleteRoomTypeButton != null)
            {
                DeleteRoomTypeButton.Visibility = CurrentUser.IsAdmin() ? Visibility.Visible : Visibility.Collapsed;
            }
        }
        
        private List<RoomTypeManagementViewModel> allRoomTypes;
        
        private void LoadRoomTypes()
        {
            try
            {
                var roomTypes = AppConnect.Model1.RoomTypes
                    .OrderBy(rt => rt.TypeName)
                    .ToList();
                
                allRoomTypes = roomTypes.Select(rt => new RoomTypeManagementViewModel
                {
                    RoomTypeID = rt.RoomTypeID,
                    TypeName = rt.TypeName,
                    Description = rt.Description ?? "",
                    MaxOccupancy = rt.MaxOccupancy,
                    BasePrice = rt.BasePricePerNight,
                    OldPrice = rt.OldPricePerNight,
                    DiscountPercent = rt.DiscountPercent,
                    HasImage = !string.IsNullOrWhiteSpace(rt.ImagePath) ? "Да" : "Нет"
                }).ToList();
                
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки тарифов: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void ApplyFilters()
        {
            if (allRoomTypes == null) return;
            
            var filtered = allRoomTypes.AsEnumerable();
            
            // Поиск
            string searchText = SearchTextBox?.Text?.ToLower() ?? "";
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filtered = filtered.Where(rt => 
                    rt.TypeName.ToLower().Contains(searchText) ||
                    rt.Description.ToLower().Contains(searchText));
            }
            
            RoomTypesListView.ItemsSource = filtered.ToList();
        }
        
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }
        
        private void ResetSearchButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "";
            ApplyFilters();
        }
        
        private void AddRoomTypeButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                RoomTypeEditWindow window = new RoomTypeEditWindow();
                if (window.ShowDialog() == true)
                {
                    LoadRoomTypes();
                    MessageBox.Show("Тариф успешно добавлен.", 
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления типа номера: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void EditRoomTypeButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selected = RoomTypesListView.SelectedItem as RoomTypeManagementViewModel;
                if (selected == null)
                {
                    MessageBox.Show("Выберите тариф для редактирования.", 
                                  "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                RoomTypeEditWindow window = new RoomTypeEditWindow(selected.RoomTypeID);
                if (window.ShowDialog() == true)
                {
                    LoadRoomTypes();
                    MessageBox.Show("Тариф успешно обновлен.", 
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка редактирования типа номера: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void DeleteRoomTypeButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!CurrentUser.IsAdmin())
                {
                    MessageBox.Show("Удаление тарифов доступно только администратору.", 
                                  "Доступ запрещен", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                var selected = RoomTypesListView.SelectedItem as RoomTypeManagementViewModel;
                if (selected == null)
                {
                    MessageBox.Show("Выберите тариф для удаления.", 
                                  "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                var roomType = AppConnect.Model1.RoomTypes.FirstOrDefault(rt => rt.RoomTypeID == selected.RoomTypeID);
                if (roomType == null)
                {
                    MessageBox.Show("Тариф не найден.", 
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                
                // Проверка на использование тарифа в экземплярах фильмов
                bool isUsed = AppConnect.Model1.Rooms.Any(r => r.RoomTypeID == selected.RoomTypeID);
                if (isUsed)
                {
                    MessageBox.Show("Невозможно удалить тариф, так как он используется в экземплярах фильмов.", 
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                var result = MessageBox.Show($"Вы уверены, что хотите удалить тариф \"{selected.TypeName}\"?", 
                                           "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    AppConnect.Model1.RoomTypes.Remove(roomType);
                    AppConnect.Model1.SaveChanges();
                    
                    LoadRoomTypes();
                    MessageBox.Show("Тариф успешно удален.", 
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления тарифа: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
    
    public class RoomTypeManagementViewModel
    {
        public int RoomTypeID { get; set; }
        public string TypeName { get; set; }
        public string Description { get; set; }
        public int MaxOccupancy { get; set; }
        public int BasePrice { get; set; }
        public int? OldPrice { get; set; }
        public int? DiscountPercent { get; set; }
        public string HasImage { get; set; }
    }
}

