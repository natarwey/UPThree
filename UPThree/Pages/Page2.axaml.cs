using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace UPThree;

public partial class Page2 : UserControl
{
    public Page2()
    {
        InitializeComponent();
        LoadUsers();
    }

    private void LoadUsers()
    {
        var users = new[]
        {
            new { ID = 1, Name = "Иван", Email = "ivan@example.com" },
            new { ID = 2, Name = "Мария", Email = "maria@example.com" },
            new { ID = 3, Name = "Алексей", Email = "alex@example.com" }
        };

        UsersGrid.ItemsSource = users;
    }

    private void EditClick(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {

    }

    private void DeleteClick(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {

    }
}