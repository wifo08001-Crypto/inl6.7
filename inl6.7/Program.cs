using System;
namespace inl6._7
{
    class Program
    {
        static bool Prim(int tal)
        {
            for (int i = 2; i < tal; i++)
            {
                if (tal % i == 0)
                {
                    return false;
                }
            }
            return true;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Skriv in ett tal och se om det är ett primtal");
            int prim = int.Parse(Console.ReadLine());
            Console.WriteLine($"{Prim(prim)}");
        }
    }
}