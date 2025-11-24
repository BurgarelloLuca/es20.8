namespace es20._8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] numeri = File.ReadAllLines("C:\\Users\\luca_\\OneDrive\\Desktop\\10_100_1000.txt");
            int count10 = 0, count100 = 0, count1000 = 0;
            foreach (string numero in numeri)
            {
                int n = int.Parse(numero);
                switch (n)
                {
                    case 10:
                        count10++;
                        break;
                    case 100:
                        count100++;
                        break;
                    case 1000:
                        count1000++;
                        break;
                }
            }
            Console.WriteLine($"Numeri 10: {count10}");
            Console.WriteLine($"Numeri 100: {count100}");
            Console.WriteLine($"Numeri 1000: {count1000}");
        }
    }
}
