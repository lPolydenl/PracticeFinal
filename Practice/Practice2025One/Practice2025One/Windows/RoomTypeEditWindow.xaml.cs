using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using Practice2025One.AppData;
using Practice2025One.Class;

namespace Practice2025One.Windows
{
    public partial class RoomTypeEditWindow : Window
    {
        private int? roomTypeId;
        private string selectedImagePath;
        
        public RoomTypeEditWindow(int? roomTypeId = null)
        {
            InitializeComponent();
            this.roomTypeId = roomTypeId;
            LoadData();
        }
        
        private void LoadData()
        {
            try
            {
                if (roomTypeId.HasValue)
                {
                    Title = "Редактирование тарифа";
                    LoadRoomType();
                }
                else
                {
                    Title = "Добавление тарифа";
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка загрузки данных: {ex.Message}");
            }
        }
        
        private void LoadRoomType()
        {
            try
            {
                var roomType = AppConnect.Model1.RoomTypes.FirstOrDefault(rt => rt.RoomTypeID == roomTypeId.Value);
                if (roomType == null)
                {
                    MessageBox.Show("Тариф не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    DialogResult = false;
                    Close();
                    return;
                }
                
                TypeNameTextBox.Text = roomType.TypeName;
                DescriptionTextBox.Text = roomType.Description ?? "";
                MaxOccupancyTextBox.Text = roomType.MaxOccupancy.ToString();
                BasePriceTextBox.Text = roomType.BasePricePerNight.ToString();
                OldPriceTextBox.Text = roomType.OldPricePerNight?.ToString() ?? "";
                DiscountPercentTextBox.Text = roomType.DiscountPercent?.ToString() ?? "";
                
                if (!string.IsNullOrWhiteSpace(roomType.ImagePath))
                {
                    ImagePathTextBox.Text = roomType.ImagePath;
                    selectedImagePath = roomType.ImagePath;
                    LoadPreviewImage(roomType.ImagePath);
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка загрузки типа номера: {ex.Message}");
            }
        }
        
        private void SelectImageButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog
                {
                    Filter = "Изображения (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg|Все файлы (*.*)|*.*",
                    Title = "Выберите изображение тарифа"
                };
                
                if (dialog.ShowDialog() == true)
                {
                    string sourcePath = dialog.FileName;
                    string fileName = Path.GetFileName(sourcePath);
                    string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RoomImages");
                    
                    // Создаем папку, если её нет
                    if (!Directory.Exists(imagesFolder))
                    {
                        Directory.CreateDirectory(imagesFolder);
                    }
                    
                    // Создаем уникальное имя файла, если файл уже существует
                    string destinationPath = Path.Combine(imagesFolder, fileName);
                    int counter = 1;
                    string nameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
                    string extension = Path.GetExtension(fileName);
                    while (File.Exists(destinationPath))
                    {
                        string newFileName = $"{nameWithoutExtension}_{counter}{extension}";
                        destinationPath = Path.Combine(imagesFolder, newFileName);
                        counter++;
                    }
                    
                    // Копируем файл
                    File.Copy(sourcePath, destinationPath, false);
                    
                    // Сохраняем относительный путь (нормализуем для БД - используем прямые слэши)
                    string relativePath = "RoomImages" + "/" + Path.GetFileName(destinationPath);
                    selectedImagePath = relativePath;
                    ImagePathTextBox.Text = selectedImagePath;
                    
                    LoadPreviewImage(selectedImagePath);
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка загрузки изображения: {ex.Message}");
            }
        }
        
        private void LoadPreviewImage(string imagePath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(imagePath))
                {
                    PreviewImage.Source = null;
                    return;
                }
                
                // Преобразуем относительный путь в абсолютный
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, imagePath.Replace('/', Path.DirectorySeparatorChar));
                if (File.Exists(fullPath))
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    PreviewImage.Source = bitmap;
                }
                else
                {
                    PreviewImage.Source = null;
                }
            }
            catch
            {
                PreviewImage.Source = null;
            }
        }
        
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (!Validators.ValidateRequired(TypeNameTextBox.Text))
                {
                    ShowError("Введите название тарифа");
                    return;
                }
                
                if (!int.TryParse(MaxOccupancyTextBox.Text, out int maxOccupancy) || maxOccupancy < 1)
                {
                    ShowError("Введите корректную вместимость (целое число >= 1)");
                    return;
                }
                
                if (!int.TryParse(BasePriceTextBox.Text, out int basePrice) || basePrice < 0)
                {
                    ShowError("Введите корректную базовую цену (неотрицательное число)");
                    return;
                }
                
                int? oldPrice = null;
                if (!string.IsNullOrWhiteSpace(OldPriceTextBox.Text))
                {
                    if (!int.TryParse(OldPriceTextBox.Text, out int oldPriceValue) || oldPriceValue < 0)
                    {
                        ShowError("Введите корректную старую цену (неотрицательное число)");
                        return;
                    }
                    oldPrice = oldPriceValue;
                }
                
                int? discountPercent = null;
                if (!string.IsNullOrWhiteSpace(DiscountPercentTextBox.Text))
                {
                    if (!int.TryParse(DiscountPercentTextBox.Text, out int discountValue) || discountValue < 0 || discountValue > 100)
                    {
                        ShowError("Введите корректный процент скидки (0-100)");
                        return;
                    }
                    discountPercent = discountValue;
                }
                
                // Проверка уникальности названия тарифа
                string typeName = TypeNameTextBox.Text.Trim();
                var existingType = AppConnect.Model1.RoomTypes.FirstOrDefault(rt => rt.TypeName == typeName);
                if (existingType != null && (!roomTypeId.HasValue || existingType.RoomTypeID != roomTypeId.Value))
                {
                    ShowError("Тариф с таким названием уже существует");
                    return;
                }
                
                RoomTypes roomType;
                if (roomTypeId.HasValue)
                {
                    roomType = AppConnect.Model1.RoomTypes.FirstOrDefault(rt => rt.RoomTypeID == roomTypeId.Value);
                    if (roomType == null)
                    {
                        ShowError("Тариф не найден");
                        return;
                    }
                }
                else
                {
                    roomType = new RoomTypes();
                    AppConnect.Model1.RoomTypes.Add(roomType);
                }
                
                roomType.TypeName = typeName;
                roomType.Description = DescriptionTextBox.Text.Trim();
                roomType.MaxOccupancy = maxOccupancy;
                roomType.BasePricePerNight = basePrice;
                roomType.OldPricePerNight = oldPrice;
                roomType.DiscountPercent = discountPercent;
                
                if (!string.IsNullOrWhiteSpace(selectedImagePath))
                {
                    roomType.ImagePath = selectedImagePath;
                }
                else if (!roomTypeId.HasValue && string.IsNullOrWhiteSpace(roomType.ImagePath))
                {
                    roomType.ImagePath = null;
                }
                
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

