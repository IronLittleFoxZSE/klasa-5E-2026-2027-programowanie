

using KonsolaConsoleApp;

Pytanie pytanie;
//pytanie = new Pytanie("Tresc", "Nazwa pliku");

string tresc;
string nazwaPliku="";
string trescA="";
string trescB="";
string trescC="";
char poprawnaOdpowiedz;

Console.WriteLine("Podaj treść pytania");
tresc = Console.ReadLine();

poprawnaOdpowiedz = Console.ReadLine()[0];

PytanieZamkniete pytanieZamkniete = new(tresc, nazwaPliku, trescA, trescB, trescC, poprawnaOdpowiedz);

Console.WriteLine("Podaj odpowiedz na pytanie");
char odp = Console.ReadLine()[0];
if (pytanieZamkniete.SprawdzOdpowiedz(odp))
    Console.WriteLine("Odpowiedź prawidłowa");
else
    Console.WriteLine("Odpowiedź nieprawidłowa");

