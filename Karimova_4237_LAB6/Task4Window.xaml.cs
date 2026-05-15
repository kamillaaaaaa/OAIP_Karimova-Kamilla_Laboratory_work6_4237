using System;
using System.Windows;

namespace Karimova_4237_LAB6
{
    public partial class Task4Window : Window
    {
        public Task4Window()
        {
            InitializeComponent();
            podrobnoTextBox.Text = "Введите размер и элементы матрицы";
        }

        private void proverkaButton_Click(object sender, RoutedEventArgs e)
        {
            string razmerText = razmerTextBox.Text.Trim();
            string matricaText = matricaTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(razmerText) || string.IsNullOrWhiteSpace(matricaText))
            {
                MessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButton.OK);
                return;
            }

            int n;
            if (!int.TryParse(razmerText, out n))
            {
                MessageBox.Show("Размер матрицы должен быть целым числом", "Ошибка", MessageBoxButton.OK);
                return;
            }

            if (n <= 0)
            {
                MessageBox.Show("Размер матрицы должен быть положительным числом", "Ошибка", MessageBoxButton.OK);
                return;
            }

            string[] stroki = matricaText.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            if (stroki.Length != n)
            {
                MessageBox.Show($"Количество строк должно быть {n}", "Ошибка", MessageBoxButton.OK);
                return;
            }

            double[,] matrix = new double[n, n];

            for (int i = 0; i < n; i++)
            {
                string[] chisla = stroki[i].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (chisla.Length != n)
                {
                    MessageBox.Show($"В строке {i + 1} должно быть {n} чисел", "Ошибка", MessageBoxButton.OK);
                    return;
                }

                for (int j = 0; j < n; j++)
                {
                    if (!double.TryParse(chisla[j], out matrix[i, j]))
                    {
                        MessageBox.Show($"В строке {i + 1} позиция {j + 1}: введите корректное число (целое или с плавающей точкой)", "Ошибка", MessageBoxButton.OK);
                        return;
                    }
                }
            }

            bool simmetrichno = true;
            string neSovpadeniya = "";

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (Math.Abs(matrix[i, j] - matrix[j, i]) > 0.000001)
                    {
                        simmetrichno = false;
                        neSovpadeniya += $"matrix[{i},{j}] != matrix[{j},{i}] ({matrix[i, j]} != {matrix[j, i]})\n";
                    }
                }
            }

            if (simmetrichno)
            {
                resultTextBlock.Text = "Симметрична";
                podrobnoTextBox.Text = "Матрица симметрична относительно главной диагонали";
            }
            else
            {
                resultTextBlock.Text = "Не симметрична";
                podrobnoTextBox.Text = "Матрица не симметрична:\n" + neSovpadeniya;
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