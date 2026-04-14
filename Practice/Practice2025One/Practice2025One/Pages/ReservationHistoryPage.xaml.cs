using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Practice2025One.AppData;
using Practice2025One.Class;

namespace Practice2025One.Pages
{
    public partial class ReservationHistoryPage : Page
    {
        public ReservationHistoryPage()
        {
            InitializeComponent();
        }
        
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.IsGuest())
            {
                MessageBox.Show("Для просмотра истории бронирований необходимо войти в систему.", 
                              "Требуется авторизация", MessageBoxButton.OK, MessageBoxImage.Information);
                AppFrame.MainFrame.Navigate(new LoginPage());
                return;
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
                    .Where(r => r.Users != null && r.Users.UserID == CurrentUser.User.UserID)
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
                
                var reservationViewModels = reservations.Select(r => new ReservationViewModel
                {
                    ReservationID = r.ReservationID,
                    ReservationNumber = r.ReservationNumber,
                    ReservationDate = r.ReservationDate,
                    CheckInDate = r.CheckInDate,
                    CheckOutDate = r.CheckOutDate,
                    NumberOfGuests = r.NumberOfGuests,
                    Status = r.ReservationStatuses?.StatusName ?? "Неизвестно",
                    TotalPrice = $"{r.TotalPrice} руб.",
                    RoomNumber = r.Rooms?.RoomNumber ?? "Неизвестно"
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
        
        private void ViewDetailsButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            int reservationId = (int)button.Tag;
            AppFrame.MainFrame.Navigate(new ReservationDetailsPage(reservationId));
        }
        
        private void ReservationsListView_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (ReservationsListView.SelectedItem != null)
            {
                ReservationViewModel selected = ReservationsListView.SelectedItem as ReservationViewModel;
                if (selected != null)
                {
                    AppFrame.MainFrame.Navigate(new ReservationDetailsPage(selected.ReservationID));
                }
            }
        }
    }
    
    public class ReservationViewModel
    {
        public int ReservationID { get; set; }
        public string ReservationNumber { get; set; }
        public string ReservationDate { get; set; }
        public string CheckInDate { get; set; }
        public string CheckOutDate { get; set; }
        public int NumberOfGuests { get; set; }
        public string Status { get; set; }
        public string TotalPrice { get; set; }
        public string RoomNumber { get; set; }
    }
}

