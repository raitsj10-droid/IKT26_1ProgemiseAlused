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
            Console.WriteLine();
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
            Console.WriteLine("Sisesta ristküliku kahe külje mõõdud");
            Console.WriteLine("Pikkus");
            int height = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Laius");
            int width = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();

            for (int row = 1; row <= height; row++)
            {
                for (int column = 1; column <= width; column++)
                {
                    string mark;
                    if (row == column || row + column <= +1)
                    {
                        mark = "*";
                    }
                    else
                    {
                        mark = "*";
                    }
                    Console.Write(mark);
                }
                Console.WriteLine();
            }
            Console.WriteLine();
            Console.WriteLine($"Ristküliku pindala on: {height * width}");
            Console.WriteLine($"Ristküliku ümbermõõt on: {2* (height + width)}");
        }
        static void Ruut()
        {
            Console.WriteLine("Sisesta ruudu külje pikkus");
            int length = Convert.ToInt32(Console.ReadLine());

            for (int row = 1; row <= length; row++)
            {
                for (int column = 1; column <= length; column++)
                {
                    string mark;
                    if (row == column || row + length <= +1)
                    {
                        mark = "*";
                    }
                    else
                    {
                        mark = "*";
                    }
                    Console.Write(mark);
                }
                Console.WriteLine();
            }
            Console.WriteLine($"Ruudu pindala on: {length * length}");
            Console.WriteLine($"Ruudu ümbermõõt on: {4 * length}");
        }
        static void Trapets()
        {
            Console.WriteLine("Kirjuta mõõtmed");
            
            Console.WriteLine("Esimene alus");
            int a = Convert.ToInt32(Console.ReadLine());
            
            Console.WriteLine("Teine alus");
            int b = Convert.ToInt32(Console.ReadLine());
            
            Console.WriteLine("Esimene haar");
            int c = Convert.ToInt32(Console.ReadLine());
            
            Console.WriteLine("Teine haar");
            int d = Convert.ToInt32(Console.ReadLine());
            
            Console.WriteLine("Kõrgus");
            int h = Convert.ToInt32(Console.ReadLine());
            
            Console.WriteLine();
            Console.WriteLine($"Trapetsi pindala on: {((a + b) * h) / 2}");
            Console.WriteLine($"Trapetsi ümbermõõt on: {a + b + c + d}");
        }
    }
}
