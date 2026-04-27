using System;

namespace feleves_feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            HallgatoTarolo tarolo = new HallgatoTarolo();

            tarolo.HozzaadTobb(
                new Hallgato("Anna", 20),
                new Hallgato("Béla", 21),
                new Hallgato("Cecília", 22),
                new Hallgato("Dániel", 23),
                new Hallgato("Eszter", 20),
                new Hallgato("Ferenc", 24),
                new Hallgato("Gábor", 22),
                new Hallgato("Hanna", 21),
                new Hallgato("István", 23),
                new Hallgato("Judit", 20),
                new Hallgato("Katalin", 22),
                new Hallgato("László", 24),
                new Hallgato("Mária", 21),
                new Hallgato("Norbert", 23),
                new Hallgato("Orsolya", 22),
                new Hallgato("Péter", 24),
                new Hallgato("Réka", 20),
                new Hallgato("Sándor", 23),
                new Hallgato("Tamás", 21),
                new Hallgato("Zoltán", 22)
            );

            Console.WriteLine("Hallgatók:");
            tarolo.Kiir();

            Console.WriteLine("\nDarab: " + tarolo.Darab());

            tarolo.Hozzaad(new Hallgato("Anna", 20)); // duplikáció teszt

            Console.WriteLine("\nDuplikáció után:");
            tarolo.Kiir();

            tarolo.Torol(new Hallgato("Béla", 21));

            Console.WriteLine("\nTörlés után:");
            tarolo.Kiir();

            Console.ReadLine();
        }
    }
}