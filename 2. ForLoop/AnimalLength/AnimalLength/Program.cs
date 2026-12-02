namespace AnimalLength
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            string[] animalName = { "Koer", "Kass", "Jänes", "Sipelgasiil", "Lendorav" };
            int longerName = animalName[0].Length;
            string longernameString = animalName[0];

            for (int i = 0; i < animalName.Length; i++)
            {
                if (longerName < animalName[i].Length)
                {
                    longerName = animalName[i].Length;
                    longernameString = animalName[i];
                }

                int animalLength = AnimalLength(animalName[i]);
                Console.WriteLine(animalName[i] + " = ");
                Console.WriteLine(animalLength);
                Console.WriteLine();
            }

            Console.WriteLine("Kõige pikem nimi oli {0} ja mille nime pikkus oli: {1}", 
                longernameString, longerName);
        }
        static int AnimalLength(string animalName)
        {
            return animalName.Length;
        }
    }
}
