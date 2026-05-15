using System;
using System.Windows;

namespace Karimova_4237_LAB6
{
    public partial class Task5Window : Window
    {
        double[,] matrix;

        public Task5Window()
        {
            InitializeComponent();
        }

        private void sozdatButton_Click(object sender, RoutedEventArgs e)
        {
            string strokiText = strokiTextBox.Text.Trim();
            string stolbciText = stolbciTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(strokiText) || string.IsNullOrWhiteSpace(stolbciText))
            {
                MessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButton.OK);
                return;
            }

            int stroki, stolbci;

            if (!int.TryParse(strokiText, out stroki))
            {
                MessageBox.Show("Количество строк должно быть целым числом", "Ошибка", MessageBoxButton.OK);
                return;
            }

            if (!int.TryParse(stolbciText, out stolbci))
            {
                MessageBox.Show("Количество столбцов должно быть целым числом", "Ошибка", MessageBoxButton.OK);
                return;
            }

            if (stroki <= 0 || stolbci <= 0)
            {
                MessageBox.Show("Размеры матрицы должны быть положительными числами", "Ошибка", MessageBoxButton.OK);
                return;
            }

            Random rand = new Random();
            matrix = new double[stroki, stolbci];

            for (int i = 0; i < stroki; i++)
            {
                for (int j = 0; j < stolbci; j++)
                {
                    matrix[i, j] = rand.NextDouble() * 100;
                }
            }

            string ishodnayaText = "";
            for (int i = 0; i < stroki; i++)
            {
                for (int j = 0; j < stolbci; j++)
                {
                    ishodnayaText += matrix[i, j].ToString("F2").PadLeft(8);
                }
                ishodnayaText += "\r\n";
            }
            ishodnayaTextBox.Text = ishodnayaText;

            double[,] povorot = new double[stolbci, stroki];

            for (int i = 0; i < stroki; i++)
            {
                for (int j = 0; j < stolbci; j++)
                {
                    povorot[stolbci - 1 - j, i] = matrix[i, j];
                }
            }

            string povorotText = "";
            for (int i = 0; i < stolbci; i++)
            {
                for (int j = 0; j < stroki; j++)
                {
                    povorotText += povorot[i, j].ToString("F2").PadLeft(8);
                }
                povorotText += "\n";
            }
            povorotTextBox.Text = povorotText;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}