using System;
using System.Collections.Generic;

namespace Week5
{
    public class ElectronicsStore
    {
        private List<ElectronicDevice> devices = new List<ElectronicDevice>();

        // Add device to store
        public void AddDevice(ElectronicDevice device)
        {
            devices.Add(device);
            Console.WriteLine($"{device.Brand} added to store.");
        }

        // Remove device from store
        public void RemoveDevice(ElectronicDevice device)
        {
            if (devices.Contains(device))
            {
                devices.Remove(device);
                Console.WriteLine($"{device.Brand} removed from store.");
            }
        }

        // Show all devices and downcast for child-specific behavior
        public void ShowAllDeviceDetails()
        {
            Console.WriteLine("\n--- Device Details in Store ---");

            foreach (var device in devices)
            {
                device.ShowInfo();

                // Downcasting to access child methods
                if (device is Laptop laptop)
                {
                    laptop.TurnOnBattery();
                }
                else if (device is Smartphone phone)
                {
                    phone.EnableCamera();
                }

                Console.WriteLine();
            }
        }
    }
}
