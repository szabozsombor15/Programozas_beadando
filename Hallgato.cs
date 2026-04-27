using System;

namespace feleves_feladat
{
    class Hallgato
    {
        public string Nev { get; set; }
        public int Eletkor { get; set; }

        public Hallgato(string nev, int eletkor)
        {
            Nev = nev;
            Eletkor = eletkor;
        }

        public override string ToString()
        {
            return $"{Nev} ({Eletkor} év)";
        }

        public override bool Equals(object obj)
        {
            if (obj is Hallgato masik)
                return this.Nev == masik.Nev;
            return false;
        }

        public override int GetHashCode()
        {
            return Nev.GetHashCode();
        }
    }
}