using System;

namespace Takrorlash_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1-vazifa
            int input = int.Parse(Console.ReadLine());
            Console.WriteLine($"{input/60}:{input%60}");

            //2-vazifa
            int yosh = int.Parse(Console.ReadLine());
            if (yosh >= 0 && yosh <= 12) Console.WriteLine("bola");
            else if (yosh >= 13 && yosh <= 19) Console.WriteLine("o'smir");
            else if (yosh >= 20 && yosh <= 59) Console.WriteLine("kattalar");
            else if (yosh >= 60) Console.WriteLine("katta");
            else Console.WriteLine("parametr xato");

            //3-vazifa
            Console.Write("1-fan bahosini kiriting:");
            int fan1 = int.Parse(Console.ReadLine());

            Console.Write("2-fan bahosini kiriting: ");
            int fan2 = int.Parse(Console.ReadLine());

            Console.Write("3-fan bahosini kiriting: ");
            int fan3 = int.Parse(Console.ReadLine());

            double orta = (fan1 + fan2 + fan3) / 3.0;

            string natija =
                orta >= 80 ? "A'lo":
                orta >= 60 ? "Yaxshi" :
                orta >= 40 ? "Qoniqarli" :
                             "Qoniqarsiz";

            Console.WriteLine($"O'rtacha ball: {orta}");
            Console.WriteLine($"Natija: {natija}");


            //4-vazifa
            Random random = new Random();
            int x = random.Next(1,100);
            Console.WriteLine("x sonini taxmin qiling:");
            int taxmin = int.Parse(Console.ReadLine());
            Console.WriteLine(x>taxmin?"biroz kichikroq son o'ylang":x<taxmin?"biroz kattaroq son o'ylang":"to'g'ri taxmin qildingiz");

        }
    }
}
