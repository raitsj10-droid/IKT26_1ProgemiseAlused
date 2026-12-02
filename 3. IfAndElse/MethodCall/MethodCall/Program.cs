namespace MethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kirjuta 1 või 2");

            int r = Convert.ToInt32(Console.ReadLine());

            if (r == 1)
            {
                SayHello();
            }
            else if (r == 2)
            {
                SayGoodbye();
            }
            else
            {
                Console.WriteLine("Kirjutasid midagi muud");
            }
        }
        static void SayHello()
        {
            Console.WriteLine("Hello");
        }
        static void SayGoodbye()
        {
            Console.WriteLine("Goodbye");
        }
    }
}
