using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsFrazione
{
    internal class Frazione
    {
        public int Numeratore { get; set; }
        public int Denominatore { get; set; }

        public Frazione(int numeratore, int denominatore)
        {
            Denominatore = denominatore;
            if (denominatore == 0)
            {
                throw new ArgumentException("Il denominatore non può essere zero.");
            }
            Numeratore = numeratore;
        }
        public static int MCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return Math.Abs(a);
        }
        public void Semplifica()
        {
            int mcd = MCD(Numeratore, Denominatore);
            Numeratore = Numeratore / mcd;
            Denominatore = Denominatore / mcd;
        }
        public Frazione Somma(Frazione f)
        {
            int numeratoreS = this.Numeratore * f.Denominatore + f.Numeratore * this.Denominatore;
            int denominatoreS = this.Denominatore * f.Denominatore;
            Frazione s = new Frazione(numeratoreS, denominatoreS);
            s.Semplifica();
            return s;
        }
        public Frazione Sottrazione(Frazione f)
        {
            int numeratoreD = this.Numeratore * f.Denominatore - f.Numeratore * this.Denominatore;
            int denominatoreD = this.Denominatore * f.Denominatore;
            Frazione d = new Frazione(numeratoreD, denominatoreD);
            d.Semplifica();
            return d;
        }
        public Frazione Moltiplicazione(Frazione f)
        {
            int numeratoreP = this.Numeratore * f.Numeratore;
            int denominatoreP = this.Denominatore * f.Denominatore;
            Frazione p = new Frazione(numeratoreP, denominatoreP);
            p.Semplifica();
            return p;
        }
        public Frazione Divisione(Frazione f)
        {
            int numeratoreQ = this.Numeratore * f.Denominatore;
            int denominatoreQ = this.Denominatore * f.Numeratore;
            Frazione q = new Frazione(numeratoreQ, denominatoreQ);
            q.Semplifica();
            return q;
        }
        public bool Equals(Frazione f)
        {
            this.Semplifica();
            f.Semplifica();
            if (this.Numeratore == f.Numeratore && this.Denominatore == f.Denominatore) return true;
            return false;

        }
        public static Frazione Parse(string s)
        {
            string[] parti = s.Split('/');
            string num = parti[0];
            string den = parti[1];
            int numeratore = int.Parse(num);
            int denominatore = int.Parse(den);
            return new Frazione(numeratore, denominatore);
        }


        public override string ToString()
        {
            return $"{Numeratore}/{Denominatore}";
        }

    }
}
