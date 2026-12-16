using System;
using System.Collections.Generic;
using System.Text;

namespace KonsolaConsoleApp
{
    internal class Notatka
    {
        public string tytulNotatki;
        public string trescNotatki;
        public bool priorytet;
        public DateTime dataNotatki;

        public Notatka(string tytulNotatki) : this(tytulNotatki, "", false)
        {
            //    this.tytulNotatki = tytulNotatki;
            //    trescNotatki = "";
            //    priorytet = false;
            //    dataNotatki = DateTime.Now;
        }



        public Notatka(string tytulNotatki, string trescNotatki, bool priorytet)
        {
            this.tytulNotatki = tytulNotatki;
            this.trescNotatki = trescNotatki;
            this.priorytet = priorytet;
            dataNotatki = DateTime.Now;
        }

        /*
        nazwa:  WypiszNotatke   opis:    wyświetla informacje o notatce  
        parametry:  „brak”  
        zwracany typ: „brak” 
        autor: 12345678901
        */
        public void WypiszNotatke()
        {
            Console.WriteLine("__________________________");

            if (priorytet)
                Console.WriteLine($"Notatka WAŻNA! {tytulNotatki}");
            else
                Console.WriteLine($"Notatka {tytulNotatki}");

            //Console.Write($"Notatka ");
            //if (priorytet)
            //    Console.Write($"WAŻNA! ");
            //Console.WriteLine(tytulNotatki);

            Console.WriteLine(trescNotatki);
            Console.WriteLine(dataNotatki);
            Console.WriteLine("__________________________");
        }
    }
}
