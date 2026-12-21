using System.Windows;
using System.Windows.Controls;

namespace UserInterface.Popups.Views
{
    /// <summary>
    /// Interaction logic for CourseAddPopup.xaml
    /// </summary>
    public partial class SheetAddPopup : Window
    {
        public SheetAddPopup()
        {
            InitializeComponent();
        }
        private bool DatesValid => startDatePicker.SelectedDate < dueDatePicker.SelectedDate;

        private void DatePicker_SelectedDateChanged(object? sender, SelectionChangedEventArgs e)
        {
            // Can be raised during InitializeComponent, before the button exists
            if (okButton is not null) okButton.IsEnabled = DatesValid;
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (!DatesValid) return;
            startDatePicker.GetBindingExpression(DatePicker.SelectedDateProperty).UpdateSource();
            dueDatePicker.GetBindingExpression(DatePicker.SelectedDateProperty).UpdateSource();
            DialogResult = true;
            Close();
        }
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
