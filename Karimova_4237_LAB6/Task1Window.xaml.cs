using System;
using System.Windows;

namespace Karimova_4237_LAB6
{
    public partial class Task1Window : Window
    {
        public Task1Window()
        {
            InitializeComponent();
            infoTextBox.Text = "Введите рост и вес";
        }

        private void raschetButton_Click(object sender, RoutedEventArgs e)
        {
            string rostText = rostTextBox.Text.Trim();
            string vesText = vesTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(rostText) || string.IsNullOrWhiteSpace(vesText))
            {
                MessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButton.OK);
                return;
            }

            double rost, ves;

            if (!double.TryParse(rostText, out rost))
            {
                MessageBox.Show("Рост должен быть числом", "Ошибка", MessageBoxButton.OK);
                return;
            }

            if (!double.TryParse(vesText, out ves))
            {
                MessageBox.Show("Вес должен быть числом", "Ошибка", MessageBoxButton.OK);
                return;
            }

            if (rost <= 0 || ves <= 0)
            {
                MessageBox.Show("Числа должны быть положительными", "Ошибка", MessageBoxButton.OK);
                return;
            }

            if (rost > 300)
            {
                MessageBox.Show("Рост не может быть больше 300 см", "Ошибка", MessageBoxButton.OK);
                return;
            }

            if (ves > 500)
            {
                MessageBox.Show("Вес не может быть больше 500 кг", "Ошибка", MessageBoxButton.OK);
                return;
            }

            double rostMetri = rost / 100;
            double imt = ves / (rostMetri * rostMetri);
            imt = Math.Round(imt, 1);

            string kategoria = "";

            if (imt < 18.5)
                kategoria = "недостаточный вес";
            else if (imt < 25)
                kategoria = "нормальный вес";
            else if (imt < 30)
                kategoria = "избыточный вес";
            else
                kategoria = "ожирение";

            resultTextBlock.Text = imt.ToString();
            infoTextBox.Text = "ИМТ = " + imt + " - " + kategoria;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}