using System;
using System.Windows;

namespace Karimova_4237_LAB6
{
    public partial class Task2Window : Window
    {
        public Task2Window()
        {
            InitializeComponent();
            podrobnoTextBox.Text = "Введите число для перевода в двоичную систему";
        }

        private void perevodButton_Click(object sender, RoutedEventArgs e)
        {
            string chisloText = chisloTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(chisloText))
            {
                MessageBox.Show("Вы не ввели число!", "Ошибка", MessageBoxButton.OK);
                chisloTextBox.Focus();
                return;
            }

            if (chisloText.StartsWith("-"))
            {
                MessageBox.Show("Введите положительное число!", "Ошибка", MessageBoxButton.OK);
                chisloTextBox.Text = "";
                chisloTextBox.Focus();
                return;
            }

            foreach (char c in chisloText)
            {
                if (!char.IsDigit(c))
                {
                    MessageBox.Show("Число должно содержать только цифры!", "Ошибка", MessageBoxButton.OK);
                    chisloTextBox.Text = "";
                    chisloTextBox.Focus();
                    return;
                }
            }

            if (chisloText.Length > 9)
            {
                MessageBox.Show("Число слишком большое! Введите число меньше 1 миллиарда", "Ошибка", MessageBoxButton.OK);
                chisloTextBox.Text = "";
                chisloTextBox.Focus();
                return;
            }

            try
            {
                int chislo = int.Parse(chisloText);

                if (chislo == 0)
                {
                    resultTextBlock.Text = "0";
                    podrobnoTextBox.Text = "0 в двоичной системе = 0";
                    return;
                }

                int originalnoe = chislo;
                string result = "";

                while (chislo > 0)
                {
                    int ostatok = chislo % 2;
                    result = ostatok + result;
                    chislo = chislo / 2;
                }

                resultTextBlock.Text = result;
                podrobnoTextBox.Text = originalnoe + " в двоичной системе = " + result;
            }
            catch (OverflowException)
            {
                MessageBox.Show("Число слишком большое для обработки!", "Ошибка", MessageBoxButton.OK);
                chisloTextBox.Text = "";
                chisloTextBox.Focus();
            }
            catch
            {
                MessageBox.Show("Произошла неизвестная ошибка!", "Ошибка", MessageBoxButton.OK);
                chisloTextBox.Text = "";
                chisloTextBox.Focus();
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void chisloTextBox_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (!char.IsDigit(c))
                {
                    e.Handled = true;
                    MessageBox.Show("Можно вводить только цифры!", "Предупреждение",
                        MessageBoxButton.OK);
                    return;
                }
            }
        }
    }
}