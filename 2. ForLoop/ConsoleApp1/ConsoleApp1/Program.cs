namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Meetodi kutsumine");
            Console.WriteLine("----------------------------------");
            Console.WriteLine("Vali numbriga meetod");
            Console.WriteLine("1. ForLoop");
            Console.WriteLine("2. WhileLoop");
            int method = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("----------------------------------");

            if (method == 1)
            {
                ForLoop();
            }
            else if (method == 2)
            {
                WhileLoop();
            }
            else
            {
                Console.WriteLine("Valisid midagi muud");
            }
        }

        static void ForLoop()
        {
            for (int i = 1; i <= 3; i++)
			{
                Console.WriteLine("Tere tulemast for loop");
			}
        }

        static void WhileLoop()
        {
            int r = 0;
            while (r < 3)
            {
                Console.WriteLine("Tere tulemast while loop");
                r++;
            }
        }
    }
}
