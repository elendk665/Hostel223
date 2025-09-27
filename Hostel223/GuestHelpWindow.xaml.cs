using System.Windows;

namespace Hostel223
{
    public partial class GuestHelpWindow : Window
    {
        public GuestHelpWindow()
        {
            InitializeComponent();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}