using Mobilna2MauiApp.Dane;

namespace Mobilna2MauiApp
{
    public partial class MainPage : ContentPage
    {
        private PytanieZamkniete pytanie;
        public PytanieZamkniete Pytanie
        {
            get { return pytanie; }
            set { pytanie = value; OnPropertyChanged(); }
        }

        private string wybranaOdpowiedz;
        public string WybranaOdpowiedz
        {
            get { return wybranaOdpowiedz; }
            set { wybranaOdpowiedz = value; OnPropertyChanged(); }
        }

        private List<PytanieZamkniete> pytania;
        private int numerAktualnegoPytania;
        private int iloscPunktow;
        public MainPage()
        {
            pytania =
                [
                new PytanieZamkniete("Które to schronisko?",
                                        new List<Odpowiedz>
                                        {
                                            new Odpowiedz(){Tresc = "Na Rysiance.", CzyPrawidlowa = false},
                                            new Odpowiedz(){Tresc = "Na Wielkiej Raczy.", CzyPrawidlowa = true},
                                            new Odpowiedz(){Tresc = "Na Wielkiej Rycerzowej.", CzyPrawidlowa = false},
                                        }),
                new PytanieZamkniete("Zwierzę na zdjęciu to",
                                        new List<Odpowiedz>
                                        {
                                            new Odpowiedz(){Tresc = "owczarek.", CzyPrawidlowa = true},
                                            new Odpowiedz(){Tresc = "wilk.", CzyPrawidlowa = true},
                                            new Odpowiedz(){Tresc = "kozica.", CzyPrawidlowa = false},
                                        }),
                ];
            InitializeComponent();
        }

    }
}
