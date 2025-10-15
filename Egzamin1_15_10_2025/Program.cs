using System.Numerics;

namespace Egzamin1_15_10_2025
{
    /**************************************
    // klasa : Sorting
    // opis : Tworzy tablice n elementow i sortuje je od najmniejszego do najwiekszego
    // pola : tab - tablica n elementow
    //        N - liczba elementow w tablicy    
    // metody : Print, Sort, Swap, Maximum
    // autor : Jakub Wawruch
    ******************************************/
    public class Sorting
    {
        public int[]? tab { get; set; }
        public int N;
        public Sorting(int n=50)
        {
            N = n;
            tab = new int[N];
            Random rand = new Random();
            for (int i = 0; i < N; i++)
            {
                tab[i] = rand.Next(1, 100);
            }
        }
        /***************************************
         * nazwa : Print
         * opis : Wyswietla elementy tablicy
         * pola : brak
         * autor : Jakub Wawruch
        ****************************************/
        public void Print()
        {
           
            for (int i = 0; i < N; i++)
            {
                Console.Write(tab[i] + " ");
            }
            Console.WriteLine();
        }
        /***************************************
         * nazwa : Swap
         * opis : Zamienia miejscami dwa elementy tablicy
         * pola : i - indeks pierwszego elementu
         *        j - indeks drugiego elementu
         * autor : Jakub Wawruch
         ****************************************/
        private void Swap(int i, int j)
        {
            int temp = tab[i];
            tab[i] = tab[j];
            tab[j] = temp;
        }
        /***************************************
         * nazwa : Maximum
         * opis : Znajduje maksymalny element tablicy
         * pola : brak
         * zwraca : maksymalny element tablicy
         * autor : Jakub Wawruch
         ****************************************/
        private int Maximum(){
      
            int max = 0;
            for (int i = 0; i < N; i++)
            {
                if(tab[i] > max) max = tab[i];
            }
            return max;
        }
        /***************************************
         * nazwa : Sort
         * opis : Sortuje tablice od najmniejszego do najwiekszego elementu
         * dane wejściowe : brak
         * autor : Jakub Wawruch
         ****************************************/
        public void Sort()
        {
            int max = Maximum();
            int minIndex = 1;
           
            for (int i = 0; i < N; i++) {
            int min = 10000;
             //   Console.WriteLine($"i: {i}, min: {min}, minIndex: {minIndex}");
                for (int j = i; j < N; j++)
                    {
                        if (tab[j] < min)
                        {
                        min = tab[j];
                        minIndex = j;
                        }
                    }
                        Swap(minIndex, i );



            }
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Sorting cos = new Sorting(50); 
            cos.Print();
            cos.Sort();
            cos.Print();
        }
    }
}
