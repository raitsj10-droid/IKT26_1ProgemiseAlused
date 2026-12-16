namespace FileCreate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kirjutab faili läbi konsooli");

            string filepath = "C://Users//opilane//Desktop//WriteTofile.txt";
            string input = Console.ReadLine();

            File.WriteAllText(filepath, input);
        }
    }
}
