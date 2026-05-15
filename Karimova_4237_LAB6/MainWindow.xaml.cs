using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Karimova_4237_LAB6
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Task1 (object sender, RoutedEventArgs e)
        {
            var Task1Window = new Task1Window();
            Task1Window.Show();
            this.Hide();
        }
        private void Task2(object sender, RoutedEventArgs e)
        {
            var Task2Window = new Task2Window();
            Task2Window.Show();
            this.Hide();
        }
        private void Task3(object sender, RoutedEventArgs e)
        {
            var Task3Window = new Task3Window();
            Task3Window.Show();
            this.Hide();
        }
        private void Task4(object sender, RoutedEventArgs e)
        {
            var Task4Window = new Task4Window();
            Task4Window.Show();
            this.Hide();
        }
        private void Task5(object sender, RoutedEventArgs e)
        {
            var Task5Window = new Task5Window();
            Task5Window.Show();
            this.Hide();
        }
        private void Task6(object sender, RoutedEventArgs e)
        {
            var Task6Window = new Task6Window();
            Task6Window.Show();
            this.Hide();
        }
    }
}

