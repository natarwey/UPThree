using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Collections.Generic;
using System.Linq;

namespace UPThree;

public partial class Page3 : UserControl
{
    private List<Present> _allPresents;
    private int _currentPage = 1;
    private int _itemsPerPage = 6;

    public Page3()
    {
        InitializeComponent();
        LoadAllPresents();
        UpdatePagination();
    }

    private void LoadAllPresents()
    {
        _allPresents = new List<Present>
        {
            new Present("Item1", "avares://UPThree/Assets/img1.jpg"),
            new Present("Item2", "avares://UPThree/Assets/img4.jpg"),
            new Present("Item3", "avares://UPThree/Assets/img2.jpg"),
            new Present("Item4", "avares://UPThree/Assets/img1.jpg"),
            new Present("Item5", "avares://UPThree/Assets/img3.jpg"),
            new Present("Item6", "avares://UPThree/Assets/img2.jpg"),
            new Present("Item7", "avares://UPThree/Assets/img1.jpg"),
            new Present("Item8", "avares://UPThree/Assets/img3.jpg"),
            new Present("Item9", "avares://UPThree/Assets/img4.jpg"),
            new Present("Item10", "avares://UPThree/Assets/img2.jpg"),
            new Present("Item11", "avares://UPThree/Assets/img1.jpg"),
            new Present("Item12", "avares://UPThree/Assets/img3.jpg"),
            new Present("Item13", "avares://UPThree/Assets/img4.jpg"),
            new Present("Item14", "avares://UPThree/Assets/img2.jpg"),
        };
    }

    private void UpdatePagination()
    {
        int startIndex = (_currentPage - 1) * _itemsPerPage;
        int endIndex = Math.Min(startIndex + _itemsPerPage, _allPresents.Count);

        var pageItems = _allPresents.Skip(startIndex).Take(_itemsPerPage).ToList();

        PresentContentControl.ItemsSource = pageItems;

        PageInfoText.Text = $"Страница {_currentPage} из {GetTotalPages()}";

        PrevButton.IsEnabled = _currentPage > 1;
        NextButton.IsEnabled = _currentPage < GetTotalPages();
    }

    private int GetTotalPages()
    {
        return (int)Math.Ceiling((double)_allPresents.Count / _itemsPerPage);
    }

    private void PrevButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_currentPage > 1)
        {
            _currentPage--;
            UpdatePagination();
        }
    }

    private void NextButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_currentPage < GetTotalPages())
        {
            _currentPage++;
            UpdatePagination();
        }
    }
}

public class Present
{
    public string Title { get; set; }
    public string ImagePath { get; set; }
    public IImage? ImageSource
    {
        get
        {
            try
            {
                var uri = new Uri(ImagePath);
                return new Bitmap(AssetLoader.Open(uri));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading image {ImagePath}: {ex.Message}");
                return null;
            }
        }
    }

    public Present(string title, string imagePath)
    {
        Title = title;
        ImagePath = imagePath;
    }
}