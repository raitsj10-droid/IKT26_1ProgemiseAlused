namespace FileWorldReader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Luuletus");
            FileWordReader();
        }
        static void FileWordReader()
        {
            string line;

            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/luuletus.txt"))
                {
                    int number = 0;
                    while (sr.EndOfStream == false)
                    {
                        ++number; //lisab ühe numbri juurde
                        line = sr.ReadLine();
                        //Length loeb tähemärkide arvu line muutujas line
                        Console.WriteLine(number + " " + line + " " + line.Length);
                    }
                    sr.Close(); //faili lugemise lõpetamine
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Faili ei saa lugeda");
                Console.WriteLine(e.Message);
                throw;
            }
        }
    }
}
