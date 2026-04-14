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
    public partial class ServicesManagementPage : Page
    {
        public ServicesManagementPage()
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
            if (DeleteServiceButton != null)
            {
                DeleteServiceButton.Visibility = CurrentUser.IsAdmin() ? Visibility.Visible : Visibility.Collapsed;
            }
            
            LoadServices();
        }
        
        private List<ServiceViewModel> allServices;
        
        private void LoadServices()
        {
            try
            {
                var services = AppConnect.Model1.Services
                    .OrderBy(s => s.ServiceName)
                    .ToList();
                
                allServices = services.Select(s => new ServiceViewModel
                {
                    ServiceID = s.ServiceID,
                    ServiceName = s.ServiceName,
                    Description = s.Description ?? "",
                    Price = $"{s.Price} руб.",
                    IsActive = s.IsActive == 1 ? "Да" : "Нет"
                }).ToList();
                
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки услуг: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void ApplyFilters()
        {
            if (allServices == null) return;
            
            var filtered = allServices.AsEnumerable();
            
            // Поиск
            string searchText = SearchTextBox?.Text?.ToLower() ?? "";
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filtered = filtered.Where(s => 
                    s.ServiceName.ToLower().Contains(searchText) ||
                    s.Description.ToLower().Contains(searchText));
            }
            
            ServicesListView.ItemsSource = filtered.ToList();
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
        
        private void AddServiceButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ServiceEditWindow window = new ServiceEditWindow();
                if (window.ShowDialog() == true)
                {
                    LoadServices();
                    MessageBox.Show("Услуга успешно добавлена.", 
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления услуги: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void EditServiceButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selected = ServicesListView.SelectedItem as ServiceViewModel;
                if (selected == null)
                {
                    MessageBox.Show("Выберите услугу для редактирования.", 
                                  "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                ServiceEditWindow window = new ServiceEditWindow(selected.ServiceID);
                if (window.ShowDialog() == true)
                {
                    LoadServices();
                    MessageBox.Show("Услуга успешно обновлена.", 
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка редактирования услуги: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void DeleteServiceButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!CurrentUser.IsAdmin())
                {
                    MessageBox.Show("Удаление услуг доступно только администратору.", 
                                  "Доступ запрещен", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                var selected = ServicesListView.SelectedItem as ServiceViewModel;
                if (selected == null)
                {
                    MessageBox.Show("Выберите услугу для удаления.", 
                                  "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                var service = AppConnect.Model1.Services.FirstOrDefault(s => s.ServiceID == selected.ServiceID);
                if (service == null)
                {
                    MessageBox.Show("Услуга не найдена.", 
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                
                // Проверка на использование услуги в бронированиях
                bool isUsed = AppConnect.Model1.ReservationServices.Any(rs => rs.ServiceID == selected.ServiceID);
                if (isUsed)
                {
                    MessageBox.Show("Невозможно удалить услугу, так как она используется в бронированиях.", 
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                var result = MessageBox.Show($"Вы уверены, что хотите удалить услугу \"{selected.ServiceName}\"?", 
                                           "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    AppConnect.Model1.Services.Remove(service);
                    AppConnect.Model1.SaveChanges();
                    
                    LoadServices();
                    MessageBox.Show("Услуга успешно удалена.", 
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления услуги: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
    
    public class ServiceViewModel
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; }
        public string Description { get; set; }
        public string Price { get; set; }
        public string IsActive { get; set; }
    }
}
