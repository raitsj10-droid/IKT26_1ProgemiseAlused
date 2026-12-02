namespace ForLoopArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.WriteLine("Kirjuta korduste arv");
            int r = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\n");

            string[] letter = { "H", "e", "l", "l", "o" };

            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < letter.Length; j++)
                {
                    Console.WriteLine(letter[j]);
                }
                Console.WriteLine();
            }
            Console.WriteLine("------------------------------------");
            Console.WriteLine();

            foreach (var item in letter)
            {
                Console.WriteLine(item);
            }
        }
    }
}
