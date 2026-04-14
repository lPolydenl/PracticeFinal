using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Practice2025One.AppData;

namespace Practice2025One.Pages
{
    public partial class ReservationDetailsPage : Page
    {
        private int reservationId;
        
        public ReservationDetailsPage(int reservationId)
        {
            InitializeComponent();
            this.reservationId = reservationId;
        }
        
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadReservationDetails();
        }
        
        private void LoadReservationDetails()
        {
            try
            {
                var reservation = AppConnect.Model1.Reservations.FirstOrDefault(r => r.ReservationID == reservationId);
                
                if (reservation == null)
                {
                    MessageBox.Show("Бронирование не найдено.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    AppFrame.MainFrame.GoBack();
                    return;
                }
                
                ReservationNumberTextBlock.Text = reservation.ReservationNumber;
                ReservationDateTextBlock.Text = reservation.ReservationDate;
                CheckInDateTextBlock.Text = reservation.CheckInDate;
                CheckOutDateTextBlock.Text = reservation.CheckOutDate;
                NumberOfGuestsTextBlock.Text = reservation.NumberOfGuests.ToString();
                StatusTextBlock.Text = reservation.ReservationStatuses?.StatusName ?? "Неизвестно";
                RoomNumberTextBlock.Text = reservation.Rooms?.RoomNumber ?? "Неизвестно";
                SpecialRequestsTextBlock.Text = reservation.SpecialRequests ?? "Нет";
                
                // Загрузка услуг
                var reservationServices = AppConnect.Model1.ReservationServices
                    .Where(rs => rs.ReservationID == reservationId)
                    .ToList()
                    .Select(rs => new ReservationServiceViewModel
                    {
                        ServiceID = rs.Services != null ? rs.Services.ServiceID : 0,
                        ServiceName = rs.Services?.ServiceName ?? "Неизвестная услуга",
                        Quantity = rs.Quantity,
                        PriceAtMoment = rs.PriceAtMoment,
                        TotalPrice = rs.Quantity * rs.PriceAtMoment
                    }).ToList();
                
                ServicesListView.ItemsSource = reservationServices;
                
                int servicesTotal = reservationServices.Sum(s => s.TotalPrice);
                TotalPriceTextBlock.Text = $"Итого: {reservation.TotalPrice} руб.\n" +
                                          $"(Номер: {reservation.TotalPrice - servicesTotal} руб. + Услуги: {servicesTotal} руб.)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.MainFrame.GoBack();
        }
    }
    
    public class ReservationServiceViewModel
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; }
        public int Quantity { get; set; }
        public int PriceAtMoment { get; set; }
        public int TotalPrice { get; set; }
    }
}

