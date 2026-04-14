using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Practice2025One.AppData;
using Practice2025One.Class;

namespace Practice2025One.Pages
{
    public partial class ReservationsManagementPage : Page
    {
        public ReservationsManagementPage()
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
            
            // Показываем кнопку удаления только для админа
            if (DeleteReservationButton != null)
            {
                DeleteReservationButton.Visibility = CurrentUser.IsAdmin() ? Visibility.Visible : Visibility.Collapsed;
            }
            
            LoadStatusFilter();
            LoadReservations();
        }
        
        private void LoadStatusFilter()
        {
            try
            {
                var statuses = AppConnect.Model1.ReservationStatuses.ToList();
                StatusFilterComboBox.Items.Clear();
                StatusFilterComboBox.Items.Add("Все статусы");
                foreach (var status in statuses)
                {
                    StatusFilterComboBox.Items.Add(status.StatusName);
                }
                StatusFilterComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статусов: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void LoadReservations()
        {
            try
            {
                var reservations = AppConnect.Model1.Reservations
                    .OrderByDescending(r => r.ReservationDate)
                    .ToList();
                
                // Фильтрация по статусу
                string selectedStatus = StatusFilterComboBox.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(selectedStatus) && selectedStatus != "Все статусы")
                {
                    reservations = reservations.Where(r => 
                        r.ReservationStatuses != null && 
                        r.ReservationStatuses.StatusName == selectedStatus).ToList();
                }
                
                var reservationViewModels = reservations.Select(r => new ReservationManagementViewModel
                {
                    ReservationID = r.ReservationID,
                    ReservationNumber = r.ReservationNumber,
                    UserName = r.Users?.FullName ?? "Неизвестно",
                    RoomNumber = r.Rooms?.RoomNumber ?? "Неизвестно",
                    CheckInDate = r.CheckInDate,
                    CheckOutDate = r.CheckOutDate,
                    Status = r.ReservationStatuses?.StatusName ?? "Неизвестно",
                    TotalPrice = $"{r.TotalPrice} руб."
                }).ToList();
                
                ReservationsListView.ItemsSource = reservationViewModels;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки бронирований: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void FilterChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadReservations();
        }
        
        private void ResetFilterButton_Click(object sender, RoutedEventArgs e)
        {
            StatusFilterComboBox.SelectedIndex = 0;
            LoadReservations();
        }
        
        private void ReservationsListView_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ViewDetailsButton_Click(sender, e);
        }
        
        private void ViewDetailsButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int reservationId;
                
                if (sender is Button button && button.Tag is int id)
                {
                    reservationId = id;
                }
                else
                {
                    var selected = ReservationsListView.SelectedItem as ReservationManagementViewModel;
                    if (selected == null)
                    {
                        MessageBox.Show("Выберите бронирование для просмотра деталей.", 
                                      "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    reservationId = selected.ReservationID;
                }
                
                AppFrame.MainFrame.Navigate(new ReservationDetailsPage(reservationId));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия деталей бронирования: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void ConfirmReservationButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selected = ReservationsListView.SelectedItem as ReservationManagementViewModel;
                if (selected == null)
                {
                    MessageBox.Show("Выберите бронирование для подтверждения.", 
                                  "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                var reservation = AppConnect.Model1.Reservations.FirstOrDefault(r => r.ReservationID == selected.ReservationID);
                if (reservation == null)
                {
                    MessageBox.Show("Бронирование не найдено.", 
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                
                // Ищем статус "Подтверждено"
                var confirmedStatus = AppConnect.Model1.ReservationStatuses.FirstOrDefault(s => s.StatusName == "Подтверждено");
                if (confirmedStatus == null)
                {
                    MessageBox.Show("Статус \"Подтверждено\" не найден в базе данных.", 
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                
                var result = MessageBox.Show($"Подтвердить бронирование {selected.ReservationNumber}?", 
                                           "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    EFHelper.SetReservationStatus(reservation, confirmedStatus);
                    AppConnect.Model1.SaveChanges();
                    
                    LoadReservations();
                    MessageBox.Show("Бронирование успешно подтверждено.", 
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подтверждения бронирования: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void CancelReservationButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selected = ReservationsListView.SelectedItem as ReservationManagementViewModel;
                if (selected == null)
                {
                    MessageBox.Show("Выберите бронирование для отклонения.", 
                                  "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                var reservation = AppConnect.Model1.Reservations.FirstOrDefault(r => r.ReservationID == selected.ReservationID);
                if (reservation == null)
                {
                    MessageBox.Show("Бронирование не найдено.", 
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                
                // Ищем статус "Отменено"
                var cancelledStatus = AppConnect.Model1.ReservationStatuses.FirstOrDefault(s => s.StatusName == "Отменено");
                if (cancelledStatus == null)
                {
                    MessageBox.Show("Статус \"Отменено\" не найден в базе данных.", 
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                
                var result = MessageBox.Show($"Отклонить бронирование {selected.ReservationNumber}?", 
                                           "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    EFHelper.SetReservationStatus(reservation, cancelledStatus);
                    AppConnect.Model1.SaveChanges();
                    
                    LoadReservations();
                    MessageBox.Show("Бронирование успешно отклонено.", 
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка отклонения бронирования: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void DeleteReservationButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!CurrentUser.IsAdmin())
                {
                    MessageBox.Show("Удаление бронирований доступно только администратору.", 
                                  "Доступ запрещен", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                var selected = ReservationsListView.SelectedItem as ReservationManagementViewModel;
                if (selected == null)
                {
                    MessageBox.Show("Выберите бронирование для удаления.", 
                                  "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                var reservation = AppConnect.Model1.Reservations.FirstOrDefault(r => r.ReservationID == selected.ReservationID);
                if (reservation == null)
                {
                    MessageBox.Show("Бронирование не найдено.", 
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                
                var result = MessageBox.Show($"Вы уверены, что хотите удалить бронирование {selected.ReservationNumber}?\n\nЭто действие необратимо!", 
                                           "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                
                if (result == MessageBoxResult.Yes)
                {
                    AppConnect.Model1.Reservations.Remove(reservation);
                    AppConnect.Model1.SaveChanges();
                    
                    LoadReservations();
                    MessageBox.Show("Бронирование успешно удалено.", 
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления бронирования: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
    
    public class ReservationManagementViewModel
    {
        public int ReservationID { get; set; }
        public string ReservationNumber { get; set; }
        public string UserName { get; set; }
        public string RoomNumber { get; set; }
        public string CheckInDate { get; set; }
        public string CheckOutDate { get; set; }
        public string Status { get; set; }
        public string TotalPrice { get; set; }
    }
}
