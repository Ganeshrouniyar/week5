namespace Week5
{
    public class Printer
    {
        // Overloaded method 1
        public void Print(string message)
        {
            Console.WriteLine("Message: " + message);
        }

        // Overloaded method 2
        public void Print(int number)
        {
            Console.WriteLine("Number: " + number);
        }

        // Overloaded method 3
        public void Print(string message, int count)
        {
            Console.WriteLine($"Message: {message}, Count: {count}");
        }
    }
}
