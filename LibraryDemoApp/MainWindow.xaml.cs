using System;
using System.Windows;
using StringTools;
using Newtonsoft.Json;

namespace LibraryDemoApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // ── StringHelper ──────────

        private void BtnReverse_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ResultBox.Text = StringHelper.(InputBox.Text);
                StatusLabel.Text = "StringHelper.Reverse()";
            }
            catch (ArgumentNullException ex)
            {
                ResultBox.Text = string.Empty;
                StatusLabel.Text = "Ошибка: " + ex.Message;
            }
        }

        private void BtnWordCount_Click(object sender, RoutedEventArgs e)
        {
            int count = StringHelper.WordCount(InputBox.Text);
            ResultBox.Text = count.ToString();
            StatusLabel.Text = $"StringHelper.WordCount() → {count}";
        }

        private void BtnTitleCase_Click(object sender, RoutedEventArgs e)
        {
            ResultBox.Text = StringHelper.ToTitleCase(InputBox.Text);
            StatusLabel.Text = "StringHelper.ToTitleCase()";
        }

        private void BtnPalindrome_Click(object sender, RoutedEventArgs e)
        {
            bool result = StringHelper.IsPalindrome(InputBox.Text);
            ResultBox.Text = result ? "Да, это палиндром." : "Нет, не палиндром.";
            StatusLabel.Text = $"StringHelper.IsPalindrome() → {result}";
        }

        // ── MathHelper ─────────────

        private void BtnFactorial_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(NumberBox.Text, out int n))
            {
                MathResultBox.Text = string.Empty;
                MathStatusLabel.Text = "Ошибка: введите целое число.";
                return;
            }

            try
            {
                long result = MathHelper.Factorial(n);
                MathResultBox.Text = result.ToString();
                MathStatusLabel.Text = $"MathHelper.Factorial({n}) = {result}";
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MathResultBox.Text = string.Empty;
                MathStatusLabel.Text = "Ошибка: " + ex.Message;
            }
        }

        private void BtnPrime_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(NumberBox.Text, out int n))
            {
                MathResultBox.Text = string.Empty;
                MathStatusLabel.Text = "Ошибка: введите целое число.";
                return;
            }

            bool result = MathHelper.IsPrime(n);

            MathResultBox.Text = result
                ? $"{n} — простое число."
                : $"{n} — не простое.";

            MathStatusLabel.Text = $"MathHelper.IsPrime({n}) → {result}";
        }

        private void BtnCircle_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(NumberBox.Text,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.CurrentCulture,
                out double r))
            {
                MathResultBox.Text = string.Empty;
                MathStatusLabel.Text = "Ошибка: введите число.";
                return;
            }

            try
            {
                double area = MathHelper.CircleArea(r);
                MathResultBox.Text = $"{area:F4}";
                MathStatusLabel.Text = $"MathHelper.CircleArea({r}) = {area:F4}";
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MathResultBox.Text = string.Empty;
                MathStatusLabel.Text = "Ошибка: " + ex.Message;
            }
        }

        // ── Newtonsoft.Json ─────────────

        private void BtnJson_Click(object sender, RoutedEventArgs e)
        {
            var data = new
            {
                SourceText = "программирование",
                Reversed = StringHelper.Reverse("программирование"),
                WordCount = StringHelper.WordCount("один два три четыре"),
                TitleCase = StringHelper.ToTitleCase("инструментальные средства"),
                IsPalindrome = StringHelper.IsPalindrome("а роза упала на лапу азора"),
                Factorial5 = MathHelper.Factorial(5),
                IsPrime7 = MathHelper.IsPrime(7),
                CircleArea5 = Math.Round(MathHelper.CircleArea(5), 4)
            };

            JsonResultBox.Text = JsonConvert.SerializeObject(data, Formatting.Indented);
        }
    }
}