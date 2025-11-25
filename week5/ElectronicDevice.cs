using System;

namespace Week5
{
    public abstract class ElectronicDevice
    {
        // Private fields (Encapsulation)
        private string brand;
        private double price;

        // Public properties
        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        public double Price
        {
            get { return price; }
            set
            {
                if (value > 0)
                    price = value;
                else
                    price = 0;
            }
        }

        // Constructor to initialize brand and price
        public ElectronicDevice(string brand, double price)
        {
            Brand = brand;
            Price = price;
        }

        // Abstract method (must be implemented by children)
        public abstract void ShowInfo();
    }
}
