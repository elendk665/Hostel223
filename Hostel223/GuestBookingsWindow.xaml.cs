using System.Linq;
using System.Windows;

namespace Hostel223
{
    public partial class GuestBookingsWindow : Window
    {
        private Database.User _currentUser;

        public GuestBookingsWindow(Database.User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadBookings();
        }

        private void LoadBookings()
        {
            var userBookings = Database.Bookings
                .Where(b => b.UserId == _currentUser.Id)
                .Join(Database.Rooms,
                    booking => booking.RoomId,
                    room => room.Id,
                    (booking, room) => new
                    {
                        RoomNumber = room.Number,
                        RoomType = room.Type,
                        booking.CheckInDate,
                        booking.CheckOutDate,
                        booking.Status,
                        TotalPrice = (booking.CheckOutDate - booking.CheckInDate).Days * room.Price
                    })
                .ToList();

            BookingsListView.ItemsSource = userBookings;
        }

        private void CancelBookingButton_Click(object sender, RoutedEventArgs e)
        {
            // Функционал отмены бронирования можно добавить позже
            MessageBox.Show("Для отмены бронирования свяжитесь с администрацией", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}