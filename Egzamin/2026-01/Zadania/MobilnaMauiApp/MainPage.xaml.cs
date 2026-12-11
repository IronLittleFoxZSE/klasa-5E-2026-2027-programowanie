using MobilnaMauiApp.Dane;

namespace MobilnaMauiApp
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
                new PytanieZamkniete("Które to schronisko?", "zad1.jpg", "Na Rysiance.", "Na Wielkiej Raczy.", "Na Wielkiej Rycerzowej.", 'B'),
                new PytanieZamkniete("Zwierzę na zdjęciu to", "zad2.jpg", "owczarek.", "wilk.", "kozica.", 'A'),
                new PytanieZamkniete("W oddali są widoczne", "zad3.jpg", "Himalaje.", "Alpy.", "Tatry.", 'C'),
                ];

            numerAktualnegoPytania = 0;
            Pytanie = pytania.First();
            iloscPunktow = 0;
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            if (WybranaOdpowiedz != null
                && Pytanie.SprawdzOdpowiedz(WybranaOdpowiedz[0]))
                iloscPunktow++;

            numerAktualnegoPytania = (pytania.Count + numerAktualnegoPytania + 1) % pytania.Count;
            Pytanie = pytania[numerAktualnegoPytania];
            WybranaOdpowiedz = null;
        }
    }
}
