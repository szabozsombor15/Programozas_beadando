using System;
using System.Collections.Generic;
using feleves_feladat;

namespace feleves_feladat
{
    class HallgatoTarolo
    {
        public HashSet<Hallgato> hallgatok;

        public HallgatoTarolo()
        {
            hallgatok = new HashSet<Hallgato>();
        }

        // PARAMS
        public void HozzaadTobb(params Hallgato[] ujHallgatok)
        {
            foreach (var h in ujHallgatok)
            {
                hallgatok.Add(h);
            }
        }

        public void Hozzaad(Hallgato h)
        {
            hallgatok.Add(h);
        }

        public void Torol(Hallgato h)
        {
            hallgatok.Remove(h);
        }

        public bool Tartalmaz(Hallgato h)
        {
            return hallgatok.Contains(h);
        }

        public int Darab()
        {
            return hallgatok.Count;
        }

        public void TorolMindent()
        {
            hallgatok.Clear();
        }

        public void Egyesit(HashSet<Hallgato> masik)
        {
            hallgatok.UnionWith(masik);
        }

        public void Kiir()
        {
            foreach (var h in hallgatok)
            {
                Console.WriteLine(h);
            }
        }
    }
}