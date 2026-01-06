namespace ArithmeticExceptionHandling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int a = 10;
                int b = 0;
                int result = a / b;   // Causes exception
            }
            catch (ArithmeticException)
            {
                Console.WriteLine("Arithmetic Exception occurred (Division by zero)");
            }
        }
    }
}