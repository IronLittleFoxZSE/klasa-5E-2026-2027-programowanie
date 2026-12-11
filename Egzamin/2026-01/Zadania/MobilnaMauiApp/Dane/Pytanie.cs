using System;
using System.Collections.Generic;
using System.Text;

namespace MobilnaMauiApp.Dane
{
    public abstract class Pytanie
    {
        private string tresc;
        public string Tresc { get => tresc; set => tresc = value; }
        
        private string nazwaPliku;
        public string NazwaPliku { get => nazwaPliku; set => nazwaPliku = value; }
        protected bool czyPoprawnie;

        

        protected Pytanie(string tresc, string nazwaPliku)
        {
            this.Tresc = tresc;
            this.NazwaPliku = nazwaPliku;
            czyPoprawnie = false;
        }

        public abstract bool SprawdzOdpowiedz(char odpowiedz);
    }
}
