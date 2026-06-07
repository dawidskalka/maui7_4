using System.Collections.ObjectModel;

namespace maui7_4;

public partial class MainPage : ContentPage
{
    public ObservableCollection<Kontakt> Kontakty { get; set; }

    public MainPage()
    {
        InitializeComponent();

        Kontakty = new ObservableCollection<Kontakt>
        {
            new Kontakt { ImieNazwisko = "Jan Kowalski", Telefon = "500-100-200", Email = "jan.kowalski@email.com", Miasto = "Warszawa" },
            new Kontakt { ImieNazwisko = "Anna Nowak", Telefon = "600-300-400", Email = "anna.nowak@email.com", Miasto = "Kraków" },
            new Kontakt { ImieNazwisko = "Piotr Wiśniewski", Telefon = "700-500-600", Email = "piotr.w@email.com", Miasto = "Gdańsk" },
            new Kontakt { ImieNazwisko = "Maria Wójcik", Telefon = "800-700-900", Email = "maria.wojcik@email.com", Miasto = "Wrocław" }
        };

        this.BindingContext = this;
    }
}

public class Kontakt
{
    public string ImieNazwisko { get; set; }
    public string Telefon { get; set; }
    public string Email { get; set; }
    public string Miasto { get; set; }
}