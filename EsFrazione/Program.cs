namespace EsFrazione
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("inserisci numeratore e denominatore della prima frazione: ");
            Frazione f1 = Frazione.Parse(Console.ReadLine());
            Console.WriteLine("inserisci numeratore e denominatore della seconda frazione: ");
            Frazione f2 = Frazione.Parse(Console.ReadLine());

            Console.WriteLine($@" - Somma: {f1.Somma(f2).ToString()}
 - Sottrazione: {f1.Sottrazione(f2).ToString()}
 - Moltiplicazione: {f1.Moltiplicazione(f2).ToString()}
 - Divisione: {f1.Divisione(f2).ToString()}");

            if (f1.Equals(f2))
            {
                Console.WriteLine("sono uguali");
            }
            else
            {
                Console.WriteLine("sono diverse");
            }

        }
    }
}
