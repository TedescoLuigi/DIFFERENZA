namespace DIFFERENZA
{
    internal class Program
    {   

        static int SommaQuadrati(int a, int b)
        {
           int somma = 0;
           for(int i=a; i<=b; i++)
           {
                somma = somma + (i * i);

           }
           return somma;
        }

        static int QuadratoSomma(int a,int b)
        {
            int Qs = 0;
           
            for (int i = a; i <= b; i++)
            {
              Qs = Qs + i;

            }
          
            return Qs*Qs;
        }

        static int Differenza(int a, int b)
        {
            int diff = 0;
            diff = SommaQuadrati(a,b)-QuadratoSomma(a,b);
            return diff;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Inserisci primo numero");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Inserisci secondo numero");
            int b = Convert.ToInt32(Console.ReadLine());
            int somma = SommaQuadrati(a, b);
            Console.WriteLine("la somma dei quadrati  è: " + somma);
            int Qs = QuadratoSomma(a, b);
            Console.WriteLine("Il quadrato della somma è: " + Qs);
            int diff = Differenza(a, b);
            Console.WriteLine("La differenza tra la somma dei quadrati e il quadrato della somma è: " + diff);



        }
    }
}
