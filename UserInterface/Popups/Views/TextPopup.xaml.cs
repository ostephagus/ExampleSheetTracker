using System.ComponentModel;
using System.Windows;

namespace UserInterface.Popups.Views
{
    /// <summary>
    /// Interaction logic for TextPopup.xaml
    /// </summary>
    public partial class TextPopup : Window, IDataErrorInfo
    {
        public string Prompt
        {
            get { return (string)GetValue(PromptProperty); }
            set { SetValue(PromptProperty, value); }
        }

        public static readonly DependencyProperty PromptProperty =
            DependencyProperty.Register("Prompt", typeof(string), typeof(TextPopup), new PropertyMetadata(""));



        public string InputText
        {
            get { return (string)GetValue(InputTextProperty); }
            set { SetValue(InputTextProperty, value); }
        }

        public static readonly DependencyProperty InputTextProperty =
            DependencyProperty.Register("InputText", typeof(string), typeof(TextPopup), new PropertyMetadata("", (popup, _) => ((TextPopup)popup).UpdateOkButton()));

        private bool IsValid => !string.IsNullOrWhiteSpace(InputText);

        string IDataErrorInfo.Error => "";

        string IDataErrorInfo.this[string propertyName] =>
            propertyName == nameof(InputText) && !IsValid ? "Cannot be blank" : "";

        private void UpdateOkButton()
        {
            // Can be called before InitializeComponent has created the button
            if (okButton is not null) okButton.IsEnabled = IsValid;
        }



        public TextPopup()
        {
            InitializeComponent();
            DataContext = this;
            UpdateOkButton();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (!IsValid) return;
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
