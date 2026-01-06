namespace ArrayIndexEeption
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int[] arr = new int[10];

                Console.WriteLine(arr[10]); // Invalid index
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("IndexOutOfRangeException caught");
            }
        }
    }
}