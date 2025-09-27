using System;
using System.Linq;
using System.Windows;

namespace Hostel223
{
    public partial class GuestBookingWindow : Window
    {
        private Database.User _currentUser;
        private Database.Room _selectedRoom;

        public GuestBookingWindow(Database.User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadRooms();
            CheckInDatePicker.SelectedDate = DateTime.Today;
            CheckOutDatePicker.SelectedDate = DateTime.Today.AddDays(1);
        }

        private void LoadRooms()
        {
            var availableRooms = Database.Rooms.Where(r => r.Status == "Свободен").ToList();
            RoomsComboBox.ItemsSource = availableRooms;
            if (availableRooms.Any())
                RoomsComboBox.SelectedIndex = 0;
        }

        private void RoomsComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            UpdateRoomInfo();
        }

        private void UpdateRoomInfo()
        {
            _selectedRoom = RoomsComboBox.SelectedItem as Database.Room;
            if (_selectedRoom != null)
            {
                RoomInfoText.Text = $"{_selectedRoom.Type} номер\n" +
                                  $"Цена: {_selectedRoom.Price} руб/ночь\n" +
                                  $"Вместимость: {_selectedRoom.Capacity} чел.\n" +
                                  $"Описание: {_selectedRoom.Description}";
            }
        }

        private void CheckAvailabilityButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateDates()) return;

            var checkIn = CheckInDatePicker.SelectedDate.Value;
            var checkOut = CheckOutDatePicker.SelectedDate.Value;
            var room = RoomsComboBox.SelectedItem as Database.Room;

            if (room != null)
            {
                var isAvailable = Database.GetAvailableRooms(checkIn, checkOut)
                    .Any(r => r.Id == room.Id);

                AvailabilityText.Text = isAvailable ? "Номер доступен" : "Номер занят в выбранные даты";
                AvailabilityText.Foreground = isAvailable ? System.Windows.Media.Brushes.Green : System.Windows.Media.Brushes.Red;
            }
        }

        private void BookButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateDates()) return;

            var room = RoomsComboBox.SelectedItem as Database.Room;
            if (room == null)
            {
                ShowError("Выберите номер для бронирования");
                return;
            }

            var checkIn = CheckInDatePicker.SelectedDate.Value;
            var checkOut = CheckOutDatePicker.SelectedDate.Value;

            // Проверяем доступность
            var isAvailable = Database.GetAvailableRooms(checkIn, checkOut)
                .Any(r => r.Id == room.Id);

            if (!isAvailable)
            {
                ShowError("Номер недоступен в выбранные даты");
                return;
            }

            // Создаем бронирование
            bool success = Database.AddBooking(_currentUser.Id, room.Id, checkIn, checkOut, "Активно");

            if (success)
            {
                MessageBox.Show($"Номер {room.Number} успешно забронирован!\n" +
                              $"Даты: {checkIn:dd.MM.yyyy} - {checkOut:dd.MM.yyyy}\n" +
                              $"Стоимость: {(checkOut - checkIn).Days * room.Price} руб.",
                              "Бронирование подтверждено",
                              MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            else
            {
                ShowError("Ошибка при бронировании");
            }
        }

        private bool ValidateDates()
        {
            if (CheckInDatePicker.SelectedDate == null || CheckOutDatePicker.SelectedDate == null)
            {
                ShowError("Выберите даты заезда и выезда");
                return false;
            }

            var checkIn = CheckInDatePicker.SelectedDate.Value;
            var checkOut = CheckOutDatePicker.SelectedDate.Value;

            if (checkIn < DateTime.Today)
            {
                ShowError("Дата заезда не может быть в прошлом");
                return false;
            }

            if (checkOut <= checkIn)
            {
                ShowError("Дата выезда должна быть позже даты заезда");
                return false;
            }

            ClearError();
            return true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
        }

        private void ClearError()
        {
            ErrorText.Text = "";
        }
    }
}