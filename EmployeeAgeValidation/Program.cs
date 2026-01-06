namespace EmployeeAgeValidation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Enter employee age: ");
                int age = int.Parse(Console.ReadLine());

                if (age < 18 || age > 60)
                {
                    throw new Exception("Employee age must be between 18 and 60");
                }

                Console.WriteLine("Employee age accepted");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}