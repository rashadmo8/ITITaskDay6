namespace day7
{
    public static class evenExtensions
    {
       
        public static bool IsEven(this int number)
        {
            return number % 2 == 0;  
        }
    }
    public static class StringExtensions
    {
    
        public static int WordCount(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return 0;

           
            var words = str.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            return words.Length;
        }
    }
    class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }
    }
    public static class DateTimeExtensions
    {
      
        public static int CalculateAge(this DateTime birthDate)
        {
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;

            if (birthDate.Date > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }
    }
    public static class ReversExtensions
    {
       
        public static string ReverseString(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;

            char[] charArray = str.ToCharArray();  // Convert to char array
            Array.Reverse(charArray);              
            return new string(charArray);          
        }
    }
    internal class Program
    {
        static Product CreateProduct(string name, double price)
        {
            return new Product { Name = name, Price = price };
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Product p = CreateProduct("Laptop", 15000);
            Console.WriteLine("Product Details:");
            Console.WriteLine($"Name: {p.Name}");
            Console.WriteLine($"Price: {p.Price}");
        }
    }
}
