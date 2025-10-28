using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using System.Collections.Generic;

namespace UPThree;

public partial class Page1 : UserControl
{
    public Page1()
    {
        InitializeComponent();
        LoadCards();
    }

    private void LoadCards()
    {
        List<Card> cards = new List<Card>
        {
            new Card("Заголовок 1", "Описание первой карточки"),
            new Card("Заголовок 2", "Описание второй карточки"),
            new Card("Заголовок 3", "Третья карточка с описанием"),
            new Card("Заголовок 4", "Ещё одна карточка"),
            new Card("Заголовок 5", "И ещё одна"),
            new Card("Заголовок 6", "Последняя карточка")
        };

        CardsItemControl.ItemsSource = cards;
    }
    public class Card
    {
        public string Title { get; set; }
        public string Description { get; set; }

        public Card(string title, string description)
        {
            Title = title;
            Description = description;
        }
    }
}