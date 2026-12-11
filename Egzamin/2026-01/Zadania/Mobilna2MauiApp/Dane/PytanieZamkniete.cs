using System;
using System.Collections.Generic;
using System.Text;

namespace Mobilna2MauiApp.Dane
{
    public class PytanieZamkniete : Pytanie
    {
        public List<Odpowiedz> Odpowiedzi { get; set; } 

        public PytanieZamkniete(
            string tresc,
            List<Odpowiedz> Odpowiedzi) : base(tresc)
        {
            this.Odpowiedzi = Odpowiedzi;
        }

    }
}
