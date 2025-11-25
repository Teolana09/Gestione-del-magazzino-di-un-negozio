using System.Security.Cryptography;

namespace Gestione_del_magazzino_di_un_negozio
{
    internal class Program
    {
        static void Magazzino(string[] prodotti, int[] quantita)
        {  
            for (int i = 0; i < prodotti.Length; i++)
            {
               Console.WriteLine("dimmi il prodotto" + i+1 + "che vuoi inserire");
                prodotti[i]= Console.ReadLine();
                Console.WriteLine("dimmi la quantita del prodotto" + i + 1);
                quantita[i] = Convert.ToInt32(Console.ReadLine());
            }            
        }
        static float Prezzo(string[] prodotti, float[] prezzi, string prodottoC)
        {
            float prezzo ;
            string prodotto ;
            float costo;
            for (int i = 0; i < prodotti.Length; i++)
            {
                Console.WriteLine("dimmi il prezzo del prodotto" + i + 1);
                prezzo = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("dimmi il prodotto" + i + 1 + "che vuoi inserire");
                prodotto = Console.ReadLine();
            }
            for (int i = 0; i < prodotti.Length; i++)
            {
                
            }
        }
        static void Main(string[] args)
        {
            string[] prodotti = new string[5];
            int[] quantita = new int[5];
            double [] prezzi = new double[5];
            Console.WriteLine("");
        }
    }
}
