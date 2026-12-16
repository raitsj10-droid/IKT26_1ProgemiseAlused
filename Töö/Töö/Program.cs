namespace Töö
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kirjuta number meetodi valimiseks");
            Console.WriteLine("1. Püramiid");
            Console.WriteLine("2. Ristkülik");
            Console.WriteLine("3. Ruut");
            Console.WriteLine("4. Trapets");
            int method = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("--------------------------------------------");

            if (method == 1)
            {
                Püramiid();
            }
            else if (method == 2)
            {
                Ristkülik();
            }
            else if (method == 3)
            {
                Ruut();
            }
            else if (method == 4)
            {
                Trapets();
            }
            else
            {
                Console.WriteLine("Vale number");
            }
        }
        static void Püramiid()
        {
            Console.WriteLine("Sisesta kõrgus: ");
            int height = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\n");

            for (int i = 1; i <= height; i++)
            {
                for (int space = 1; space < height - i + 1; space++)
                {
                    Console.Write(" ");
                }
                for (int rows = 1; rows <= i; rows++)
                {
                    Console.Write("*");
                    Console.Write(" ");
                }
                Console.WriteLine();
            }
            Console.WriteLine("Sisesta kolmnurga arvutatavad mõõdud");
            Console.WriteLine("Aluse mõõt: ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Üks haar: ");
            int b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Teine haar: ");
            int c = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();
            Console.WriteLine($"Püramiidi 2D ümbermõõt on: {a + b + c}");
            Console.WriteLine($"Püramiidi 3D pindala on: {Math.Pow(a, 2) + 2 * a * height}");
        }
        static void Ristkülik()
        { 
            
        }
        static void Ruut()
        { 
            
        }
        static void Trapets()
        {

        }
    }
}
