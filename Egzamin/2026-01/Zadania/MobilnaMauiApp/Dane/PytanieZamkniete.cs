using System;
using System.Collections.Generic;
using System.Text;

namespace MobilnaMauiApp.Dane
{
    public class PytanieZamkniete : Pytanie
    {
        public string TrescA { get => trescA; set => trescA = value; }
        private string trescA;

        public string TrescB { get => trescB; set => trescB = value; }
        private string trescB;

        public string TrescC { get => trescC; set => trescC = value; }
        private string trescC;

        private char poprawnaOdpowiedz;

        public PytanieZamkniete(
            string tresc,
            string nazwaPliku,
            string trescA,
            string trescB,
            string trescC,
            char poprawnaOdpowiedz) : base(tresc, nazwaPliku)
        {
            this.TrescA = trescA;
            this.TrescB = trescB;
            this.TrescC = trescC;
            this.poprawnaOdpowiedz = poprawnaOdpowiedz;
        }

        

        public override bool SprawdzOdpowiedz(char odpowiedz)
        {
            return czyPoprawnie = poprawnaOdpowiedz == odpowiedz;
        }
    }
}
