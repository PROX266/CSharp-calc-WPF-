using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CalcWpf
{
    public partial class MainWindow : Window
    {
        private double _firstOperand = 0;
        private string _operation = "";
        private bool _isNewEntry = true;
        private string _numSystem = "DEC";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void InputBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "[0-9\\.-]");
        }

        private void InputBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) Equal_Click(sender, e);
        }

        private double GetCurrentValue()
        {
            double.TryParse(InputBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double v);
            return v;
        }

        private void SetCurrentValue(double v)
        {
            InputBox.Text = v.ToString("G10", CultureInfo.InvariantCulture);
        }

        private void AppendText(string t)
        {
            if (_isNewEntry || InputBox.Text == "0")
            {
                InputBox.Text = t;
                _isNewEntry = false;
            }
            else
            {
                InputBox.Text += t;
            }
        }

        private void Digit_Click(object sender, RoutedEventArgs e)
        {
            AppendText(((Button)sender).Content.ToString());
        }

        private void Dot_Click(object sender, RoutedEventArgs e)
        {
            if (!InputBox.Text.Contains(".")) AppendText(".");
        }

        private void Op_Click(object sender, RoutedEventArgs e)
        {
            _firstOperand = GetCurrentValue();
            _operation = ((Button)sender).Content.ToString();
            _isNewEntry = true;
        }

        private void Equal_Click(object sender, RoutedEventArgs e)
        {
            double secondOperand = GetCurrentValue();
            double result = 0;
            try
            {
                switch (_operation)
                {
                    case "+": result = _firstOperand + secondOperand; break;
                    case "-": result = _firstOperand - secondOperand; break;
                    case "*": result = _firstOperand * secondOperand; break;
                    case "/":
                        if (secondOperand == 0) throw new Exception("Деление на 0 невозможно");
                        result = _firstOperand / secondOperand;
                        break;
                    case "%":
                        result = _firstOperand * (secondOperand / 100.0);
                        break;
                    default:
                        result = secondOperand;
                        break;
                }

                SetCurrentValue(result);
                ConvertSystem(result);
                _isNewEntry = true;
                _operation = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Clear_Click(sender, e);
            }
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            InputBox.Text = "0";
            _firstOperand = 0;
            _operation = "";
            _isNewEntry = true;
        }

        private void ClearEntry_Click(object sender, RoutedEventArgs e)
        {
            InputBox.Text = "0";
            _isNewEntry = true;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (InputBox.Text.Length > 1 && !(InputBox.Text.Length == 2 && InputBox.Text.StartsWith("-")))
                InputBox.Text = InputBox.Text.Substring(0, InputBox.Text.Length - 1);
            else
            {
                InputBox.Text = "0";
                _isNewEntry = true;
            }
        }

        private void Sign_Click(object sender, RoutedEventArgs e)
        {
            SetCurrentValue(-GetCurrentValue());
        }

        private void Sqrt_Click(object sender, RoutedEventArgs e)
        {
            double v = GetCurrentValue();
            if (v < 0)
            {
                MessageBox.Show("Недопустимый ввод (корень из отрицательного числа)", "Ошибка");
                return;
            }
            SetCurrentValue(Math.Sqrt(v));
            _isNewEntry = true;
        }

        private void Square_Click(object sender, RoutedEventArgs e)
        {
            double v = GetCurrentValue();
            SetCurrentValue(v * v);
            _isNewEntry = true;
        }

        private void Inverse_Click(object sender, RoutedEventArgs e)
        {
            double v = GetCurrentValue();
            if (v == 0)
            {
                MessageBox.Show("Деление на 0 невозможно", "Ошибка");
                return;
            }
            SetCurrentValue(1 / v);
            _isNewEntry = true;
        }

        private void System_Checked(object sender, RoutedEventArgs e)
        {
            if (InputBox == null) return;
            _numSystem = ((RadioButton)sender).Content.ToString();
            ConvertSystem(GetCurrentValue());
        }

        private void ConvertSystem(double v)
        {
            int n = (int)Math.Round(v);
            if (_numSystem == "BIN") InputBox.Text = Convert.ToString(n, 2);
            else if (_numSystem == "HEX") InputBox.Text = Convert.ToString(n, 16).ToUpper();
            else SetCurrentValue(v);
        }

        private void Color_Checked(object sender, RoutedEventArgs e)
        {
            if (InputBox == null) return;
            string c = ((RadioButton)sender).Content.ToString();
            if (c == "Белый") InputBox.Background = Brushes.White;
            else if (c == "Серый") InputBox.Background = Brushes.LightGray;
            else if (c == "Жёлтый") InputBox.Background = Brushes.LightYellow;
            else if (c == "Зелёный") InputBox.Background = Brushes.LightGreen;
        }

        private void Font_Checked(object sender, RoutedEventArgs e)
        {
            if (InputBox == null) return;
            int size = int.Parse(((RadioButton)sender).Tag.ToString());
            InputBox.FontSize = size;
        }

        private void Style_Changed(object sender, RoutedEventArgs e)
        {
            bool bold = false;
            bool italic = false;
            var panel = ((CheckBox)sender).Parent as StackPanel;
            foreach (var item in panel.Children)
            {
                if (item is CheckBox cb)
                {
                    if (cb.Content.ToString() == "Жирный" && cb.IsChecked == true) bold = true;
                    if (cb.Content.ToString() == "Курсив" && cb.IsChecked == true) italic = true;
                }
            }
            InputBox.FontWeight = bold ? FontWeights.Bold : FontWeights.Normal;
            InputBox.FontStyle = italic ? FontStyles.Italic : FontStyles.Normal;
        }

        private void Theme_Toggled(object sender, RoutedEventArgs e)
        {
            if (DarkMode.IsChecked == true)
            {
                Background = new SolidColorBrush(Color.FromRgb(40, 40, 40));
                InputBox.Foreground = Brushes.White;
            }
            else
            {
                Background = Brushes.White;
                InputBox.Foreground = Brushes.Black;
            }
        }

        private void Align_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (AlignBox == null) return;
            string val = ((ComboBoxItem)AlignBox.SelectedItem).Content.ToString();
            if (val == "Лево") InputBox.TextAlignment = TextAlignment.Left;
            else if (val == "Центр") InputBox.TextAlignment = TextAlignment.Center;
            else if (val == "Право") InputBox.TextAlignment = TextAlignment.Right;
        }
    }
}