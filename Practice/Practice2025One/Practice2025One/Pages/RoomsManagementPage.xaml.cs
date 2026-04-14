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
    public partial class RoomsManagementPage : Page
    {
        public RoomsManagementPage()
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
            
            LoadRooms();
        }
        
        private List<RoomViewModel> allRooms;
        
        private void LoadRooms()
        {
            try
            {
                var rooms = AppConnect.Model1.Rooms
                    .Where(r => r.IsActive == 1)
                    .OrderBy(r => r.RoomNumber)
                    .ToList();
                
                allRooms = rooms.Select(r => new RoomViewModel
                {
                    RoomID = r.RoomID,
                    RoomNumber = r.RoomNumber,
                    RoomTypeName = r.RoomTypes?.TypeName ?? "Неизвестно",
                    FloorNumber = r.FloorNumber,
                    StatusName = r.RoomStatuses?.StatusName ?? "Неизвестно",
                    AreaSquareMeters = r.AreaSquareMeters?.ToString("F2") ?? "—"
                }).ToList();
                
                ApplyFilters();
                
                // Показываем кнопку удаления только для администратора
                DeleteRoomButton.Visibility = CurrentUser.IsAdmin() ? Visibility.Visible : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки номеров: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void ApplyFilters()
        {
            if (allRooms == null) return;
            
            var filtered = allRooms.AsEnumerable();
            
            // Поиск
            string searchText = SearchTextBox?.Text?.ToLower() ?? "";
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filtered = filtered.Where(r => 
                    r.RoomNumber.ToLower().Contains(searchText) ||
                    r.RoomTypeName.ToLower().Contains(searchText) ||
                    r.StatusName.ToLower().Contains(searchText));
            }
            
            RoomsListView.ItemsSource = filtered.ToList();
        }
        
        private void SearchTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            ApplyFilters();
        }
        
        private void ResetSearchButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "";
            ApplyFilters();
        }
        
        private void AddRoomButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                RoomEditWindow window = new RoomEditWindow();
                if (window.ShowDialog() == true)
                {
                    LoadRooms();
                    MessageBox.Show("Номер успешно добавлен.", 
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления номера: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void EditRoomButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selected = RoomsListView.SelectedItem as RoomViewModel;
                if (selected == null)
                {
                    MessageBox.Show("Выберите номер для редактирования.", 
                                  "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                RoomEditWindow window = new RoomEditWindow(selected.RoomID);
                if (window.ShowDialog() == true)
                {
                    LoadRooms();
                    MessageBox.Show("Номер успешно обновлен.", 
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка редактирования номера: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void DeleteRoomButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selected = RoomsListView.SelectedItem as RoomViewModel;
                if (selected == null)
                {
                    MessageBox.Show("Выберите номер для удаления.", 
                                  "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                // Проверка связанных данных (бронирования)
                var room = AppConnect.Model1.Rooms.FirstOrDefault(r => r.RoomID == selected.RoomID);
                if (room != null && room.Reservations != null && room.Reservations.Any())
                {
                    int reservationCount = room.Reservations.Count;
                    MessageBox.Show(
                        $"Невозможно удалить номер. Найдено связанных бронирований: {reservationCount}. " +
                        "Удалите сначала все связанные бронирования.", 
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                
                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить номер {selected.RoomNumber}?", 
                    "Подтверждение удаления", 
                    MessageBoxButton.YesNo, 
                    MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    if (room != null)
                    {
                        // Мягкое удаление (установка IsActive = 0)
                        room.IsActive = 0;
                        AppConnect.Model1.SaveChanges();
                        LoadRooms();
                        MessageBox.Show("Номер успешно удален.", 
                                      "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления номера: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
    
    public class RoomViewModel
    {
        public int RoomID { get; set; }
        public string RoomNumber { get; set; }
        public string RoomTypeName { get; set; }
        public int FloorNumber { get; set; }
        public string StatusName { get; set; }
        public string AreaSquareMeters { get; set; }
    }
}
