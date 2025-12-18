using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace BankomatApp
{
    public partial class MainWindow : Window
    {
        private UserManager _userManager;
        private string _currentPin = string.Empty;

        public MainWindow()
        {
            InitializeComponent();
            _userManager = new UserManager();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string pin = PinInput.Text;

            if (string.IsNullOrWhiteSpace(pin))
            {
                ShowError("Введите PIN-код");
                return;
            }

            if (pin.Length != 6 || !pin.All(char.IsDigit))
            {
                ShowError("PIN-код должен состоять из 6 цифр");
                return;
            }

            if (_userManager.Login(pin))
            {
                _currentPin = pin;
                ShowMainWindow();
                ClearInputs();
            }
            else
            {
                ShowError("No Users with this code not found");
                PinInput.Clear();
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string pin = PinInput.Text;

            if (string.IsNullOrWhiteSpace(pin))
            {
                ShowError("Введите PIN-код");
                return;
            }

            if (pin.Length != 6 || !pin.All(char.IsDigit))
            {
                ShowError("PIN-код должен состоять из 6 цифр");
                return;
            }

            if (_userManager.Register(pin))
            {
                ShowError("Успешно зарегистрирован! Используйте этот PIN для входа");
                PinInput.Clear();
            }
            else
            {
                ShowError("Этот PIN-код уже зарегистрирован");
                PinInput.Clear();
            }
        }

        private void DepositButton_Click(object sender, RoutedEventArgs e)
        {
            ProcessTransaction("deposit");
        }

        private void WithdrawButton_Click(object sender, RoutedEventArgs e)
        {
            ProcessTransaction("withdraw");
        }

        private void ProcessTransaction(string type)
        {
            string amountText = AmountInput.Text;

            if (string.IsNullOrWhiteSpace(amountText))
            {
                ShowOperationMessage("Введите сумму", true);
                return;
            }

            if (!decimal.TryParse(amountText, out decimal amount) || amount <= 0)
            {
                ShowOperationMessage("Введите корректную сумму", true);
                return;
            }

            bool success = false;
            string message = string.Empty;

            if (type == "deposit")
            {
                success = _userManager.Deposit(_currentPin, amount);
                message = success ? $"Пополнено на {amount} ₽" : "Ошибка при пополнении";
            }
            else if (type == "withdraw")
            {
                success = _userManager.Withdraw(_currentPin, amount);
                if (!success)
                {
                    message = "Недостаточно средств или ошибка при снятии";
                }
                else
                {
                    message = $"Снято {amount} ₽";
                }
            }

            ShowOperationMessage(message, !success);
            if (success)
            {
                UpdateBalance();
                AmountInput.Clear();
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            _currentPin = string.Empty;
            ShowLoginWindow();
            ClearInputs();
        }

        private void ShowLoginWindow()
        {
            LoginPanel.Visibility = Visibility.Visible;
            MainPanel.Visibility = Visibility.Hidden;
            ErrorMessage.Text = string.Empty;
        }

        private void ShowMainWindow()
        {
            LoginPanel.Visibility = Visibility.Hidden;
            MainPanel.Visibility = Visibility.Visible;
            UpdateBalance();
            OperationMessage.Text = string.Empty;
        }

        private void UpdateBalance()
        {
            decimal balance = _userManager.GetBalance(_currentPin);
            BalanceDisplay.Text = $"{balance:F2} ₽";
        }

        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorMessage.Foreground = message.Contains("Успешно")
                ? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 255, 100))
                : new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 107, 107));
        }

        private void ShowOperationMessage(string message, bool isError)
        {
            OperationMessage.Text = message;
            OperationMessage.Foreground = isError
                ? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 107, 107))
                : new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 255, 100));
        }

        private void ClearInputs()
        {
            PinInput.Clear();
            AmountInput.Clear();
        }

        private void AmountInput_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[0-9.,]$");
        }
    }
}