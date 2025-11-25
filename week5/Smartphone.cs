using System;

namespace Week5
{
    public class Smartphone : ElectronicDevice
    {
        public Smartphone(string brand, double price) : base(brand, price)
        {
        }

        public void EnableCamera()
        {
            Console.WriteLine("Smartphone camera is now enabled.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Smartphone Brand: {Brand}, Price: Rs. {Price}");
        }
    }
}
