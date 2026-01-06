namespace RandomNumber_PrimeNumberException
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int number = GetRandomNumber();
                Console.WriteLine("Generated number: " + number);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        static int GetRandomNumber()
        {
            Random rand = new Random();
            int num = rand.Next(1, 50);

            if (IsPrime(num))
            {
                throw new Exception("Prime number generated: " + num);
            }

            return num;
        }

        static bool IsPrime(int num)
        {
            if (num <= 1) return false;

            for (int i = 2; i <= num / 2; i++)
            {
                if (num % i == 0)
                    return false;
            }
            return true;
        }
    }
}
