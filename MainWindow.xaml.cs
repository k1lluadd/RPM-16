using System.Windows;

namespace RPM_16
{
    public partial class MainWindow : Window
    {
        public MainWindow() => InitializeComponent();

        private void BtnTask1_Click(object sender, RoutedEventArgs e) => new Task1Window().ShowDialog();
        private void BtnTask2_Click(object sender, RoutedEventArgs e) => new Task2Window().ShowDialog();
        private void BtnTask3_Click(object sender, RoutedEventArgs e) => new Task3Window().ShowDialog();
        private void BtnExit_Click(object sender, RoutedEventArgs e) => Close();
    }
}