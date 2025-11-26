namespace Workshop5
{
class Program
{
    static void Main(string[] args)
    {

            // TTASK1


            // Create BankAccount object
            BankAccount account = new BankAccount("ACC12355", 8000);

            // Display account number
            Console.WriteLine("Account Number: " + account.AccountNumber);

            // Deposit money
            account.Deposit(2000);

            // Withdraw money
            account.Withdraw(1500);

            // Print remaining balance
            Console.WriteLine("Remaining Balance: " + account.Balance);
            Console.WriteLine();
           // Task 2

            // Create objects of both derived classes
            Car myCar = new Car("Toyota", 180, 5);
            Motorcycle myMotorcycle = new Motorcycle("Harley-Davidson", 200, false);

            // Demonstrate Car methods
            Console.WriteLine("Testing Car");
            myCar.Start();
            myCar.DisplayInfo();
            myCar.Stop();

            Console.WriteLine("\nTesting Motorcycle ");
            myMotorcycle.Start();
            myMotorcycle.DisplayInfo();
            myMotorcycle.Stop();

            // Demonstrate polymorphism - code reusability
            Console.WriteLine("\n Demonstrating Polymorphism ");
            Vehicle[] vehicles = { myCar, myMotorcycle };

            foreach (Vehicle vehicle in vehicles)
            {
                Console.WriteLine();
                vehicle.Start();
                vehicle.DisplayInfo();
                vehicle.Stop();
            }

            //  //TASK3 -1

            Printer printer = new Printer();

            printer.Print("Hi Polymorphism");
            printer.Print(144);
            printer.Print("Repeat Message", 4);

            //TASK3 -2
                
            NepaliTeacher nepaliTeacher = new NepaliTeacher();
            nepaliTeacher.Name = "Aakriti Kafle";
            Console.WriteLine("Name: " + nepaliTeacher.Name);
            nepaliTeacher.Teaching();
            nepaliTeacher.SalaryInfo();
            Console.WriteLine();

            EnglishTeacher englishTeacher = new EnglishTeacher();
            englishTeacher.Name = "Garima Gautam";
            Console.WriteLine("Name: " + englishTeacher.Name);
            englishTeacher.Teaching();  
            englishTeacher.SalaryInfo();

            Console.WriteLine();

            // Task 4

            // Create objects of both derived classes
            Cars Car = new Cars();
            Bike myBike = new Bike();

            // Test Car object
            Console.WriteLine("Testing Car");
            Car.Display();  // Calls concrete method from base class
            Car.StartEngine();  // Calls overridden method
            Car.StopEngine();  // Calls overridden method

            Console.WriteLine();

            // Test Bike object
            Console.WriteLine("Testing Bike ");
            // Calls concrete method from base class
            myBike.Display();
            // Calls overridden method
            myBike.StartEngine();
            myBike.StopEngine(); 

            Console.WriteLine("");

            // TASK 5

            Console.WriteLine("ELECTRONICS STORE MANAGEMENT SYSTEM ");

            // Create an ElectronicsStore object
            ElectronicsStore store = new ElectronicsStore();

            // Create Laptop and Smartphone objects with brand and price
            Laptop laptop1 = new Laptop("Dell", 1200.99);
            Laptop laptop2 = new Laptop("Acer", 999.50);
            Smartphone smartphone1 = new Smartphone("Apple", 1099.00);
            Smartphone smartphone2 = new Smartphone("Redme", 899.99);

            // Add them to the store
            Console.WriteLine("Adding Devices to Store");
            store.AddDevice(laptop1);
            store.AddDevice(smartphone1);
            store.AddDevice(laptop2);
            store.AddDevice(smartphone2);

            // Call ShowAllDeviceDetails() to display info and child-specific behavior
            store.ShowAllDeviceDetails();

            // Demonstrate RemoveDevice
            Console.WriteLine("\nRemoving a Device");
            store.RemoveDevice(laptop2);

            // Show updated inventory
            store.ShowAllDeviceDetails();


        }
    }
}