using System;
using System.Linq;
using System.Windows;
using Practice2025One.AppData;
using Practice2025One.Class;

namespace Practice2025One.Windows
{
    public partial class ServiceEditWindow : Window
    {
        private int? serviceId;
        
        public ServiceEditWindow(int? serviceId = null)
        {
            InitializeComponent();
            this.serviceId = serviceId;
            
            if (serviceId.HasValue)
            {
                Title = "Редактирование услуги";
                LoadService();
            }
            else
            {
                Title = "Добавление услуги";
            }
        }
        
        private void LoadService()
        {
            try
            {
                var service = AppConnect.Model1.Services.FirstOrDefault(s => s.ServiceID == serviceId.Value);
                if (service == null)
                {
                    MessageBox.Show("Услуга не найдена.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    DialogResult = false;
                    Close();
                    return;
                }
                
                ServiceNameTextBox.Text = service.ServiceName;
                DescriptionTextBox.Text = service.Description ?? "";
                PriceTextBox.Text = service.Price.ToString();
                IsActiveCheckBox.IsChecked = service.IsActive == 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки услуги: {ex.Message}", 
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (!Validators.ValidateRequired(ServiceNameTextBox.Text))
                {
                    ShowError("Введите название услуги");
                    return;
                }
                
                if (!decimal.TryParse(PriceTextBox.Text, out decimal price) || price < 0)
                {
                    ShowError("Введите корректную цену (неотрицательное число)");
                    return;
                }
                
                Services service;
                if (serviceId.HasValue)
                {
                    service = AppConnect.Model1.Services.FirstOrDefault(s => s.ServiceID == serviceId.Value);
                    if (service == null)
                    {
                        ShowError("Услуга не найдена");
                        return;
                    }
                }
                else
                {
                    service = new Services();
                    AppConnect.Model1.Services.Add(service);
                    service.IsActive = 1;
                }
                
                service.ServiceName = ServiceNameTextBox.Text.Trim();
                service.Description = DescriptionTextBox.Text.Trim();
                service.Price = (int)price;
                service.IsActive = IsActiveCheckBox.IsChecked == true ? 1 : 0;
                
                AppConnect.Model1.SaveChanges();
                
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка сохранения: {ex.Message}");
            }
        }
        
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
        
        private void ShowError(string message)
        {
            ErrorTextBlock.Text = message;
            ErrorTextBlock.Visibility = Visibility.Visible;
        }
    }
}

