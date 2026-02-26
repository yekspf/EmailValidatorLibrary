using EmailValidatorLibrary;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace EmailValidatorWPF
{

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void ValidateButton_Click(object sender, RoutedEventArgs e)
        {
            ValidateEmail();
        }

        private void EmailTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }

        private void ValidateEmail()
        {
            string email = EmailTextBox.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                ShowResult("Введите email для проверки", false);
                return;
            }
          
            var result = EmailValidator.ValidateEmailWithDetails(email);

            ShowResult(result.ErrorMessage, result.IsValid);
        }

        private void ShowResult(string message, bool isValid)
        {
            ResultMessage.Text = message;

            if (isValid)
            {
                ResultBorder.Background = new SolidColorBrush(Colors.LightGreen);
                ResultBorder.BorderBrush = new SolidColorBrush(Colors.Green);
                ResultTitle.Text = "Email корректен:";
            }
            else
            {
                ResultBorder.Background = new SolidColorBrush(Colors.LightPink);
                ResultBorder.BorderBrush = new SolidColorBrush(Colors.Red);
                ResultTitle.Text = "Ошибка валидации:";
            }
        }
    }
}