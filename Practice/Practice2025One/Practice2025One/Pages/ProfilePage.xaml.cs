using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Practice2025One.AppData;
using Practice2025One.Class;

namespace Practice2025One.Pages
{
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();
        }
        
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.IsGuest())
            {
                MessageBox.Show("Для просмотра личного кабинета необходимо войти в систему.", 
                              "Требуется авторизация", MessageBoxButton.OK, MessageBoxImage.Information);
                AppFrame.MainFrame.Navigate(new LoginPage());
                return;
            }
            
            LoadUserData();
            LoadStatusFilter();
            LoadReservations();
        }
        
        private void LoadUserData()
        {
            try
            {
                var user = AppConnect.Model1.Users
                    .FirstOrDefault(u => u.UserID == CurrentUser.User.UserID);
                
                if (user != null)
                {
                    FullNameTextBox.Text = user.FullName;
                    EmailTextBox.Text = user.Email;
                    PhoneTextBox.Text = user.Phone;
                    RoleTextBox.Text = CurrentUser.Role?.RoleName ?? "Не определена";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string fullName = FullNameTextBox.Text.Trim();
                string phone = PhoneTextBox.Text.Trim();
                
                // Валидация
                if (!Validators.ValidateRequired(fullName))
                {
                    ShowError("Введите ФИО");
                    return;
                }
                
                if (!Validators.ValidatePhone(phone))
                {
                    ShowError("Введите корректный номер телефона");
                    return;
                }
                
                if (UserManager.UpdateUser(CurrentUser.User.UserID, fullName, phone))
                {
                    ShowSuccess("Данные успешно сохранены!");
                    
                    // Обновляем информацию в главном окне
                    var mainWindow = Application.Current.MainWindow as MainWindow;
                    if (mainWindow != null)
                    {
                        mainWindow.RefreshNavigation();
                    }
                }
                else
                {
                    ShowError("Ошибка сохранения данных");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка: {ex.Message}");
            }
        }
        
        private void ShowError(string message)
        {
            ErrorTextBlock.Text = message;
            ErrorTextBlock.Visibility = Visibility.Visible;
            SuccessTextBlock.Visibility = Visibility.Collapsed;
        }
        
        private void ShowSuccess(string message)
        {
            SuccessTextBlock.Text = message;
            SuccessTextBlock.Visibility = Visibility.Visible;
            ErrorTextBlock.Visibility = Visibility.Collapsed;
        }
        
        private void LoadStatusFilter()
        {
            try
            {
                if (StatusFilterComboBox == null) return;
                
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
                if (ReservationsListView == null || CurrentUser.User == null) return;
                
                var reservations = AppConnect.Model1.Reservations
                    .Where(r => r.Users != null && r.Users.UserID == CurrentUser.User.UserID)
                    .OrderByDescending(r => r.ReservationDate)
                    .ToList();
                
                // Фильтрация по статусу
                string selectedStatus = StatusFilterComboBox?.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(selectedStatus) && selectedStatus != "Все статусы")
                {
                    reservations = reservations.Where(r => 
                        r.ReservationStatuses != null && 
                        r.ReservationStatuses.StatusName == selectedStatus).ToList();
                }
                
                var reservationViewModels = reservations.Select(r => new ReservationHistoryViewModel
                {
                    ReservationID = r.ReservationID,
                    ReservationNumber = r.ReservationNumber,
                    RoomNumber = r.Rooms?.RoomNumber ?? "Неизвестно",
                    CheckInDate = r.CheckInDate,
                    CheckOutDate = r.CheckOutDate,
                    NumberOfGuests = r.NumberOfGuests,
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
        
        private void StatusFilterChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadReservations();
        }
        
        private void ResetStatusFilterButton_Click(object sender, RoutedEventArgs e)
        {
            if (StatusFilterComboBox != null)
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
                    var selected = ReservationsListView.SelectedItem as ReservationHistoryViewModel;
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
    }
    
    public class ReservationHistoryViewModel
    {
        public int ReservationID { get; set; }
        public string ReservationNumber { get; set; }
        public string RoomNumber { get; set; }
        public string CheckInDate { get; set; }
        public string CheckOutDate { get; set; }
        public int NumberOfGuests { get; set; }
        public string Status { get; set; }
        public string TotalPrice { get; set; }
    }
}

