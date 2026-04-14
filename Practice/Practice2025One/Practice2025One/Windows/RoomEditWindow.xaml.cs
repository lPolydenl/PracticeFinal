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
    public partial class RoomEditWindow : Window
    {
        private int? roomId;
        private string selectedImagePath;
        
        public RoomEditWindow(int? roomId = null)
        {
            InitializeComponent();
            this.roomId = roomId;
            LoadData();
        }
        
        private void LoadData()
        {
            try
            {
                // Загрузка тарифов
                var roomTypes = AppConnect.Model1.RoomTypes.Where(rt => rt.BasePricePerNight > 0).ToList();
                RoomTypeComboBox.ItemsSource = roomTypes;
                
                // Загрузка статусов
                var statuses = AppConnect.Model1.RoomStatuses.ToList();
                StatusComboBox.ItemsSource = statuses;
                
                if (roomId.HasValue)
                {
                    Title = "Редактирование экземпляра фильма";
                    LoadRoom();
                }
                else
                {
                    Title = "Добавление экземпляра фильма";
                    // Устанавливаем значения по умолчанию
                    if (statuses.Any())
                    {
                        var defaultStatus = statuses.FirstOrDefault(s => s.StatusName == "Доступен") 
                                         ?? statuses.First();
                        StatusComboBox.SelectedItem = defaultStatus;
                    }
                    if (roomTypes.Any())
                    {
                        RoomTypeComboBox.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка загрузки данных: {ex.Message}");
            }
        }
        
        private void LoadRoom()
        {
            try
            {
                var room = AppConnect.Model1.Rooms.FirstOrDefault(r => r.RoomID == roomId.Value);
                if (room == null)
                {
                    MessageBox.Show("Экземпляр не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    DialogResult = false;
                    Close();
                    return;
                }
                
                RoomNumberTextBox.Text = room.RoomNumber;
                RoomTypeComboBox.SelectedItem = room.RoomTypes;
                StatusComboBox.SelectedItem = room.RoomStatuses;
                FloorNumberTextBox.Text = room.FloorNumber.ToString();
                AreaTextBox.Text = room.AreaSquareMeters?.ToString() ?? "";
                CharacteristicsTextBox.Text = room.Characteristics ?? "";
                
                if (!string.IsNullOrWhiteSpace(room.ImagePath))
                {
                    ImagePathTextBox.Text = room.ImagePath;
                    LoadPreviewImage(room.ImagePath);
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка загрузки номера: {ex.Message}");
            }
        }
        
        private void SelectImageButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog
                {
                    Filter = "Изображения (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg|Все файлы (*.*)|*.*",
                    Title = "Выберите изображение постера"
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
                    
                    string destinationPath = Path.Combine(imagesFolder, fileName);
                    
                    // Копируем файл
                    File.Copy(sourcePath, destinationPath, true);
                    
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
                
                // Нормализуем путь (заменяем прямые слэши на системные разделители)
                string normalizedPath = imagePath.Replace('/', Path.DirectorySeparatorChar);
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, normalizedPath);
                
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
                if (!Validators.ValidateRequired(RoomNumberTextBox.Text))
                {
                    ShowError("Введите инвентарный номер экземпляра");
                    return;
                }
                
                if (RoomTypeComboBox.SelectedItem == null)
                {
                    ShowError("Выберите тариф");
                    return;
                }
                
                if (StatusComboBox.SelectedItem == null)
                {
                    ShowError("Выберите статус");
                    return;
                }
                
                if (!int.TryParse(FloorNumberTextBox.Text, out int floorNumber) || floorNumber < 1)
                {
                    ShowError("Введите корректный номер стеллажа (целое число > 0)");
                    return;
                }
                
                decimal? area = null;
                if (!string.IsNullOrWhiteSpace(AreaTextBox.Text))
                {
                    if (!decimal.TryParse(AreaTextBox.Text, out decimal areaValue) || areaValue <= 0)
                    {
                        ShowError("Введите корректную длительность (положительное число минут)");
                        return;
                    }
                    area = areaValue;
                }
                
                // Проверка уникальности инвентарного номера
                string roomNumber = RoomNumberTextBox.Text.Trim();
                var existingRoom = AppConnect.Model1.Rooms.FirstOrDefault(r => r.RoomNumber == roomNumber);
                if (existingRoom != null && (!roomId.HasValue || existingRoom.RoomID != roomId.Value))
                {
                    ShowError("Экземпляр с таким инвентарным номером уже существует");
                    return;
                }
                
                Rooms room;
                if (roomId.HasValue)
                {
                    room = AppConnect.Model1.Rooms.FirstOrDefault(r => r.RoomID == roomId.Value);
                    if (room == null)
                    {
                        ShowError("Экземпляр не найден");
                        return;
                    }
                }
                else
                {
                    room = new Rooms();
                    AppConnect.Model1.Rooms.Add(room);
                    room.IsActive = 1;
                }
                
                room.RoomNumber = roomNumber;
                room.RoomTypes = RoomTypeComboBox.SelectedItem as RoomTypes;
                room.RoomTypeID = (RoomTypeComboBox.SelectedItem as RoomTypes).RoomTypeID;
                room.RoomStatuses = StatusComboBox.SelectedItem as RoomStatuses;
                room.StatusID = (StatusComboBox.SelectedItem as RoomStatuses).StatusID;
                room.FloorNumber = floorNumber;
                room.AreaSquareMeters = area;
                room.Characteristics = CharacteristicsTextBox.Text.Trim();
                
                if (!string.IsNullOrWhiteSpace(selectedImagePath))
                {
                    room.ImagePath = selectedImagePath;
                }
                else if (!roomId.HasValue && string.IsNullOrWhiteSpace(room.ImagePath))
                {
                    room.ImagePath = null;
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

