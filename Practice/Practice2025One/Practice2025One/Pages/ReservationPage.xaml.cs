using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Practice2025One.AppData;
using Practice2025One.Class;

namespace Practice2025One.Pages
{
    public partial class ReservationPage : Page
    {
        private int? roomTypeId;
        private RoomTypes selectedRoomType;
        private List<SelectedServiceViewModel> selectedServices;
        private int nightsCount = 1;
        
        public ReservationPage(int? roomTypeId = null)
        {
            InitializeComponent();
            this.roomTypeId = roomTypeId;
            selectedServices = new List<SelectedServiceViewModel>();
        }
        
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.IsGuest())
            {
                MessageBox.Show("Для оформления бронирования необходимо войти в систему.", 
                              "Требуется авторизация", MessageBoxButton.OK, MessageBoxImage.Information);
                AppFrame.MainFrame.Navigate(new LoginPage());
                return;
            }
            
            if (roomTypeId.HasValue)
            {
                LoadRoomType();
            }
            else
            {
                MessageBox.Show("Тип номера не выбран.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                AppFrame.MainFrame.Navigate(new CatalogPage());
                return;
            }
            
            LoadServices();
            InitializeControls();
            UpdateTotalPrice();
        }
        
        private void LoadRoomType()
        {
            try
            {
                selectedRoomType = AppConnect.Model1.RoomTypes.FirstOrDefault(rt => rt.RoomTypeID == roomTypeId.Value);
                if (selectedRoomType == null)
                {
                    MessageBox.Show("Тип номера не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    AppFrame.MainFrame.Navigate(new CatalogPage());
                    return;
                }
                
                RoomTypeNameTextBlock.Text = selectedRoomType.TypeName;
                RoomTypeDescriptionTextBlock.Text = selectedRoomType.Description ?? "";
                
                int finalPrice = CalculateFinalPrice(selectedRoomType.BasePricePerNight, 
                    selectedRoomType.OldPricePerNight, selectedRoomType.DiscountPercent);
                
                string priceText = $"Цена за ночь: {finalPrice} руб.";
                if (selectedRoomType.OldPricePerNight.HasValue && selectedRoomType.DiscountPercent.HasValue)
                {
                    priceText += $" (было {selectedRoomType.OldPricePerNight.Value} руб., скидка {selectedRoomType.DiscountPercent.Value}%)";
                }
                RoomTypePriceTextBlock.Text = priceText;
                
                // Устанавливаем максимальное количество гостей
                for (int i = NumberOfGuestsComboBox.Items.Count - 1; i >= 0; i--)
                {
                    var item = NumberOfGuestsComboBox.Items[i] as ComboBoxItem;
                    if (item != null)
                    {
                        int guests = int.Parse(item.Tag.ToString());
                        if (guests > selectedRoomType.MaxOccupancy)
                        {
                            NumberOfGuestsComboBox.Items.RemoveAt(i);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки типа номера: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void LoadServices()
        {
            try
            {
                var services = AppConnect.Model1.Services
                    .Where(s => s.IsActive == 1)
                    .ToList()
                    .Select(s => new ServiceSelectionViewModel
                    {
                        ServiceID = s.ServiceID,
                        ServiceName = s.ServiceName,
                        Description = s.Description ?? "",
                        Price = CalculateFinalPrice(s.Price, s.OldPrice, s.DiscountPercent)
                    }).ToList();
                
                ServicesListView.ItemsSource = services;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки услуг: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void InitializeControls()
        {
            CheckInDatePicker.SelectedDate = DateTime.Now;
            CheckOutDatePicker.SelectedDate = DateTime.Now.AddDays(1);
            NumberOfGuestsComboBox.SelectedIndex = 0;
            UpdateNightsCount();
        }
        
        private void CheckInDatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CheckInDatePicker.SelectedDate.HasValue && CheckOutDatePicker.SelectedDate.HasValue)
            {
                if (CheckOutDatePicker.SelectedDate.Value <= CheckInDatePicker.SelectedDate.Value)
                {
                    CheckOutDatePicker.SelectedDate = CheckInDatePicker.SelectedDate.Value.AddDays(1);
                }
            }
            UpdateNightsCount();
            UpdateTotalPrice();
        }
        
        private void CheckOutDatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CheckInDatePicker.SelectedDate.HasValue && CheckOutDatePicker.SelectedDate.HasValue)
            {
                if (CheckOutDatePicker.SelectedDate.Value <= CheckInDatePicker.SelectedDate.Value)
                {
                    MessageBox.Show("Дата выезда должна быть позже даты заезда.", 
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    CheckOutDatePicker.SelectedDate = CheckInDatePicker.SelectedDate.Value.AddDays(1);
                }
            }
            UpdateNightsCount();
            UpdateTotalPrice();
        }
        
        private void NumberOfGuestsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateTotalPrice();
        }
        
        private void UpdateNightsCount()
        {
            if (CheckInDatePicker.SelectedDate.HasValue && CheckOutDatePicker.SelectedDate.HasValue)
            {
                nightsCount = (CheckOutDatePicker.SelectedDate.Value - CheckInDatePicker.SelectedDate.Value).Days;
                if (nightsCount < 1) nightsCount = 1;
            }
            else
            {
                nightsCount = 1;
            }
        }
        
        private void AddServiceButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button button = sender as Button;
                int serviceId = (int)button.Tag;
                
                var service = AppConnect.Model1.Services.FirstOrDefault(s => s.ServiceID == serviceId);
                if (service == null)
                {
                    MessageBox.Show("Услуга не найдена.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                
                int finalPrice = CalculateFinalPrice(service.Price, service.OldPrice, service.DiscountPercent);
                
                var existingService = selectedServices.FirstOrDefault(s => s.ServiceID == serviceId);
                if (existingService != null)
                {
                    existingService.Quantity += 1;
                    existingService.TotalPrice = existingService.Quantity * existingService.PriceAtMoment;
                }
                else
                {
                    selectedServices.Add(new SelectedServiceViewModel
                    {
                        ServiceID = serviceId,
                        ServiceName = service.ServiceName,
                        PriceAtMoment = finalPrice,
                        Quantity = 1,
                        TotalPrice = finalPrice
                    });
                }
                
                RefreshSelectedServices();
                UpdateTotalPrice();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления услуги: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void IncreaseServiceQuantity_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            int serviceId = (int)button.Tag;
            
            var service = selectedServices.FirstOrDefault(s => s.ServiceID == serviceId);
            if (service != null)
            {
                service.Quantity += 1;
                service.TotalPrice = service.Quantity * service.PriceAtMoment;
                RefreshSelectedServices();
                UpdateTotalPrice();
            }
        }
        
        private void DecreaseServiceQuantity_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            int serviceId = (int)button.Tag;
            
            var service = selectedServices.FirstOrDefault(s => s.ServiceID == serviceId);
            if (service != null)
            {
                if (service.Quantity > 1)
                {
                    service.Quantity -= 1;
                    service.TotalPrice = service.Quantity * service.PriceAtMoment;
                }
                else
                {
                    selectedServices.Remove(service);
                }
                RefreshSelectedServices();
                UpdateTotalPrice();
            }
        }
        
        private void RemoveServiceButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            int serviceId = (int)button.Tag;
            
            var service = selectedServices.FirstOrDefault(s => s.ServiceID == serviceId);
            if (service != null)
            {
                selectedServices.Remove(service);
                RefreshSelectedServices();
                UpdateTotalPrice();
            }
        }
        
        private void RefreshSelectedServices()
        {
            SelectedServicesListView.ItemsSource = null;
            SelectedServicesListView.ItemsSource = selectedServices;
        }
        
        private int CalculateFinalPrice(int price, int? oldPrice, int? discountPercent)
        {
            if (oldPrice.HasValue && discountPercent.HasValue && oldPrice.Value > 0)
            {
                return (int)(oldPrice.Value * (1 - discountPercent.Value / 100.0));
            }
            return price;
        }
        
        private void UpdateTotalPrice()
        {
            if (selectedRoomType == null) return;
            
            int roomPricePerNight = CalculateFinalPrice(selectedRoomType.BasePricePerNight, 
                selectedRoomType.OldPricePerNight, selectedRoomType.DiscountPercent);
            
            int roomTotal = roomPricePerNight * nightsCount;
            int servicesTotal = selectedServices.Sum(s => s.TotalPrice);
            int total = roomTotal + servicesTotal;
            
            TotalPriceTextBlock.Text = $"Итого к оплате: {total} руб.\n" +
                                       $"(Номер: {roomTotal} руб. за {nightsCount} ноч. + Услуги: {servicesTotal} руб.)";
        }
        
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.MainFrame.Navigate(new CatalogPage());
        }
        
        private void ConfirmReservationButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (!CheckInDatePicker.SelectedDate.HasValue)
                {
                    MessageBox.Show("Выберите дату заезда.", 
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                if (!CheckOutDatePicker.SelectedDate.HasValue)
                {
                    MessageBox.Show("Выберите дату выезда.", 
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                if (CheckOutDatePicker.SelectedDate.Value <= CheckInDatePicker.SelectedDate.Value)
                {
                    MessageBox.Show("Дата выезда должна быть позже даты заезда.", 
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                if (NumberOfGuestsComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Выберите количество гостей.", 
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                ComboBoxItem selectedGuests = NumberOfGuestsComboBox.SelectedItem as ComboBoxItem;
                int numberOfGuests = int.Parse(selectedGuests.Tag.ToString());
                
                if (numberOfGuests > selectedRoomType.MaxOccupancy)
                {
                    MessageBox.Show($"Максимальная вместимость номера: {selectedRoomType.MaxOccupancy} гостей.", 
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                // Находим доступный номер выбранного типа
                var availableRoom = AppConnect.Model1.Rooms
                    .FirstOrDefault(r => r.RoomTypeID == roomTypeId.Value && 
                                         r.StatusID == 1 && // Доступен
                                         r.IsActive == 1);
                
                if (availableRoom == null)
                {
                    MessageBox.Show("К сожалению, номера данного типа сейчас недоступны.", 
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                // Генерация номера бронирования
                string reservationNumber = GenerateReservationNumber();
                
                // Расчет общей стоимости
                int roomPricePerNight = CalculateFinalPrice(selectedRoomType.BasePricePerNight, 
                    selectedRoomType.OldPricePerNight, selectedRoomType.DiscountPercent);
                int roomTotal = roomPricePerNight * nightsCount;
                int servicesTotal = selectedServices.Sum(s => s.TotalPrice);
                int totalPrice = roomTotal + servicesTotal;
                
                // Создание бронирования
                Reservations newReservation = new Reservations();
                newReservation.ReservationNumber = reservationNumber;
                newReservation.CheckInDate = CheckInDatePicker.SelectedDate.Value.ToString("yyyy-MM-dd");
                newReservation.CheckOutDate = CheckOutDatePicker.SelectedDate.Value.ToString("yyyy-MM-dd");
                newReservation.NumberOfGuests = numberOfGuests;
                newReservation.TotalPrice = totalPrice;
                newReservation.ReservationDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                newReservation.SpecialRequests = SpecialRequestsTextBox.Text.Trim();
                
                EFHelper.SetReservationUser(newReservation, CurrentUser.User);
                EFHelper.SetReservationRoom(newReservation, availableRoom);
                
                // Статус: Ожидает подтверждения (StatusID = 1)
                var status = AppConnect.Model1.ReservationStatuses.FirstOrDefault(s => s.StatusID == 1);
                if (status != null)
                {
                    EFHelper.SetReservationStatus(newReservation, status);
                }
                
                AppConnect.Model1.Reservations.Add(newReservation);
                AppConnect.Model1.SaveChanges();
                
                // Добавление услуг в бронирование
                foreach (var selectedService in selectedServices)
                {
                    ReservationServices reservationService = new ReservationServices();
                    reservationService.Quantity = selectedService.Quantity;
                    reservationService.PriceAtMoment = selectedService.PriceAtMoment;
                    EFHelper.SetReservationServiceReservation(reservationService, newReservation);
                    
                    var service = AppConnect.Model1.Services.FirstOrDefault(s => s.ServiceID == selectedService.ServiceID);
                    if (service != null)
                    {
                        EFHelper.SetReservationServiceService(reservationService, service);
                    }
                    
                    AppConnect.Model1.ReservationServices.Add(reservationService);
                }
                
                // Обновление статуса номера на "Забронирован"
                availableRoom.StatusID = 4; // Забронирован
                AppConnect.Model1.SaveChanges();
                
                MessageBox.Show($"Бронирование успешно оформлено!\nНомер бронирования: {reservationNumber}", 
                              "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                
                AppFrame.MainFrame.Navigate(new ReservationHistoryPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка оформления бронирования: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private string GenerateReservationNumber()
        {
            string prefix = "RES";
            string date = DateTime.Now.ToString("yyyyMMdd");
            int random = new Random().Next(1000, 9999);
            return $"{prefix}-{date}-{random}";
        }
    }
    
    public class ServiceSelectionViewModel
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
    }
    
    public class SelectedServiceViewModel
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; }
        public int PriceAtMoment { get; set; }
        public int Quantity { get; set; }
        public int TotalPrice { get; set; }
    }
}

