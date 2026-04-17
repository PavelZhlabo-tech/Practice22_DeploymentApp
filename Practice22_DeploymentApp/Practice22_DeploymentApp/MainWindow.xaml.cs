using System.Windows;

namespace Practice22_DeploymentApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Приложение правильно работает!");
        }
    }
}
