using System;
using System.Collections.Generic;
using System.Text;

namespace KonsolaConsoleApp
{
    internal class PytanieZamkniete : Pytanie
    {
        private string trescA;
        private string trescB;
        private string trescC;

        private char poprawnaOdpowiedz;

        public PytanieZamkniete(
            string tresc,
            string nazwaPliku,
            string trescA,
            string trescB,
            string trescC,
            char poprawnaOdpowiedz):base(tresc, nazwaPliku)
        {
            this.trescA = trescA;
            this.trescB = trescB;
            this.trescC = trescC;
            this.poprawnaOdpowiedz = poprawnaOdpowiedz;
        }

        public override bool SprawdzOdpowiedz(char odpowiedz)
        {
            return czyPoprawnie = poprawnaOdpowiedz == odpowiedz;
        }
    }
}
