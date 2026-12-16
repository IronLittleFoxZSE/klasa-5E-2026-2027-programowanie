

using KonsolaConsoleApp;

Notatka notatkaPierwsza = new Notatka("spotkanie z kolegami", "Gra z Ewą w poniedziałek", true);

Console.WriteLine("Podaj tytuł notatki");
string tytul = Console.ReadLine();

Notatka notatkaDruga = new(tytul);

notatkaPierwsza.WypiszNotatke();
notatkaDruga.WypiszNotatke();