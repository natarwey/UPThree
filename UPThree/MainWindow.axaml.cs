using Avalonia.Controls;

namespace UPThree
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OnPage1Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            MainContent.Content = new Page1();
        }

        private void OnPage2Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            MainContent.Content = new Page2();
        }

        private void OnPage3Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            MainContent.Content = new Page3();
        }
    }
}