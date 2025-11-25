using System;

namespace Week5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== WEEK 5 — TASK 1: Encapsulation =====\n");

            // Create object of BankAccount using constructor
            BankAccount myAcc = new BankAccount("ACC12345", 1000);

            // Display account number
            Console.WriteLine($"Account Number: {myAcc.AccountNumber}");
            Console.WriteLine($"Initial Balance: {myAcc.Balance}\n");

            // Deposit money
            myAcc.Deposit(500);

            // Withdraw money
            myAcc.Withdraw(300);

            // Show remaining balance
            Console.WriteLine($"\nFinal Balance: {myAcc.Balance}");

            Console.WriteLine("===== WEEK 5 — TASK 2: Inheritance =====\n");

            // -------------------- CAR OBJECT --------------------
            Car car = new Car();
            car.Brand = "Toyota";
            car.Speed = 180;
            car.Seats = 5;

            Console.WriteLine("----- Car Details -----");
            car.Start();
            car.DisplayInfo();
            car.Stop();

            Console.WriteLine();

            // -------------------- MOTORCYCLE OBJECT --------------------
            Motorcycle moto = new Motorcycle();
            moto.Brand = "Yamaha";
            moto.Speed = 120;
            moto.HasCarrier = true;

            Console.WriteLine("----- Motorcycle Details -----");
            moto.Start();
            moto.DisplayInfo();
            moto.Stop();

            Console.WriteLine("===== WEEK 5 — TASK 3: Polymorphism (Method Overloading) =====\n");

            Printer printer = new Printer();

            // Call overload 1
            printer.Print("Hello from Printer!");

            // Call overload 2
            printer.Print(12345);

            // Call overload 3
            printer.Print("Repeating message", 3);

            Console.WriteLine("\n===== WEEK 5 — TASK 3: Polymorphism (Method Overriding) =====\n");

            // Nepali teacher (overrides Teaching())
            NepaliTeacher nepTeacher = new NepaliTeacher();
            nepTeacher.Name = "Suman Nepali";

            Console.WriteLine($"Teacher Name: {nepTeacher.Name}");
            nepTeacher.Teaching();
            nepTeacher.SalaryInfo();

            Console.WriteLine();

            // English teacher (inherits Teaching() without override)
            EnglishTeacher engTeacher = new EnglishTeacher();
            engTeacher.Name = "Sarah English";

            Console.WriteLine($"Teacher Name: {engTeacher.Name}");
            engTeacher.Teaching();     // Uses base class version
            engTeacher.SalaryInfo();   // Inherited but not overridden

            Console.WriteLine("===== WEEK 5 — TASK 4: Abstraction =====\n");

            // USING ABS VEHICLE CLASSES (not Car or Bike from Task 2)

            AbsVehicle absCar = new AbsCar();
            Console.WriteLine("--- Abstract Car Actions ---");
            absCar.Display();
            absCar.StartEngine();
            absCar.StopEngine();

            Console.WriteLine();

            AbsVehicle absBike = new AbsBike();
            Console.WriteLine("--- Abstract Bike Actions ---");
            absBike.Display();
            absBike.StartEngine();
            absBike.StopEngine();

            Console.WriteLine("===== WEEK 5 — TASK 5: OOP (Full Practical) =====\n");

            // Create store
            ElectronicsStore store = new ElectronicsStore();

            // Create laptop and smartphone objects
            Laptop laptop = new Laptop("Dell Inspiron", 85000);
            Smartphone phone = new Smartphone("Samsung Galaxy", 45000);

            // Add devices to the store
            store.AddDevice(laptop);
            store.AddDevice(phone);

            // Display all devices and call child-specific methods
            store.ShowAllDeviceDetails();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();


        }
    }
}
