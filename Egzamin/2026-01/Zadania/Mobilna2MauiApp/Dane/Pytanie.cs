using System;
using System.Collections.Generic;
using System.Text;

namespace Mobilna2MauiApp.Dane
{
    public abstract class Pytanie
    {
        private string tresc;
        public string Tresc { get => tresc; set => tresc = value; }
        
        protected bool czyPoprawnie;

        

        protected Pytanie(string tresc)
        {
            this.Tresc = tresc;
            czyPoprawnie = false;
        }
    }
}
