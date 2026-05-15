using System;
using System.Windows;

namespace Karimova_4237_LAB6
{
    public partial class Task3Window : Window
    {
        public Task3Window()
        {
            InitializeComponent();
            statusTextBox.Text = "Введите числа через пробел";
        }

        private void poiskButton_Click(object sender, RoutedEventArgs e)
        {
            string vvod = massivTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(vvod))
            {
                MessageBox.Show("Введите числа", "Ошибка", MessageBoxButton.OK);
                return;
            }

            string[] chislaStr = vvod.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            double[] massiv = new double[chislaStr.Length];

            for (int i = 0; i < chislaStr.Length; i++)
            {
                if (!double.TryParse(chislaStr[i], out massiv[i]))
                {
                    MessageBox.Show($"Ошибка! '{chislaStr[i]}' не является числом", "Ошибка", MessageBoxButton.OK);
                    return;
                }
            }

            double summa = 0;
            for (int i = 0; i < massiv.Length; i++)
            {
                summa += massiv[i];
            }

            double srednee = summa / massiv.Length;
            srednee = Math.Round(srednee, 2);
            sredneeTextBlock.Text = srednee.ToString();

            int index = -1;
            for (int i = 0; i < massiv.Length; i++)
            {
                if (massiv[i] > srednee)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                indexTextBlock.Text = index.ToString();
                statusTextBox.Text = "Найден элемент с индексом " + index + " (значение " + massiv[index] + ")";
            }
            else
            {
                indexTextBlock.Text = "не найден";
                statusTextBox.Text = "Нет элементов больше среднего арифметического";
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}