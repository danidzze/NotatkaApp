using System.Collections.ObjectModel;

namespace NotatkaApp;

public partial class MainPage : ContentPage
{
    private ObservableCollection<Notatka> notatki = new();

    public MainPage()
    {
        InitializeComponent();

        notatki.Add(new Notatka("Imię Nazwisko", "Przykładowa treść notatki"));
        ListaNotatek.ItemsSource = notatki;
    }
}