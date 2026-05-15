using System;
using System.Windows;

namespace Karimova_4237_LAB6
{
    public partial class Task6Window : Window
    {
        public Task6Window()
        {
            InitializeComponent();
        }

        private void raschetButton_Click(object sender, RoutedEventArgs e)
        {
            string okladText = okladTextBox.Text.Trim();
            string dniText = dniTextBox.Text.Trim();
            string dniVMesyaceText = dniVMesyaceTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(okladText) || string.IsNullOrWhiteSpace(dniText) || string.IsNullOrWhiteSpace(dniVMesyaceText))
            {
                MessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButton.OK);
                return;
            }

            double oklad;
            int dni;
            int dniVMesyace;

            try
            {
                oklad = Convert.ToDouble(okladText);
            }
            catch
            {
                MessageBox.Show("Ошибка! В поле 'Оклад' можно вводить только числа", "Ошибка", MessageBoxButton.OK);
                return;
            }

            try
            {
                dni = Convert.ToInt32(dniText);
            }
            catch
            {
                MessageBox.Show("Ошибка! В поле 'Отработанные дни' можно вводить только целые числа", "Ошибка", MessageBoxButton.OK);
                return;
            }

            try
            {
                dniVMesyace = Convert.ToInt32(dniVMesyaceText);
            }
            catch
            {
                MessageBox.Show("Ошибка! В поле 'Дней в месяце' можно вводить только целые числа", "Ошибка", MessageBoxButton.OK);
                return;
            }

            if (oklad <= 0)
            {
                MessageBox.Show("Оклад должен быть положительным числом", "Ошибка", MessageBoxButton.OK);
                return;
            }

            if (dni <= 0)
            {
                MessageBox.Show("Отработанные дни должны быть положительным числом", "Ошибка", MessageBoxButton.OK);
                return;
            }

            if (dniVMesyace <= 0)
            {
                MessageBox.Show("Дни в месяце должны быть положительным числом", "Ошибка", MessageBoxButton.OK);
                return;
            }

            if (dni > dniVMesyace)
            {
                MessageBox.Show("Отработанные дни не могут быть больше дней в месяце", "Ошибка", MessageBoxButton.OK);
                return;
            }

            double summa = oklad / dniVMesyace * dni;
            summa = Math.Round(summa, 2);

            resultTextBlock.Text = summa.ToString("0.00") + " руб.";
            podrobnoTextBox.Text = oklad + " / " + dniVMesyace + " * " + dni + " = " + summa + " руб.";
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}