using System;
using System.Collections.Generic;
using System.Text;

namespace KonsolaConsoleApp
{
    internal abstract class Pytanie
    {
        protected string tresc;
        protected string nazwaPliku;
        protected bool czyPoprawnie;

        protected Pytanie(string tresc, string nazwaPliku)
        {
            this.tresc = tresc;
            this.nazwaPliku = nazwaPliku;
            czyPoprawnie = false;
        }

        public abstract bool SprawdzOdpowiedz(char odpowiedz);
    }
}
