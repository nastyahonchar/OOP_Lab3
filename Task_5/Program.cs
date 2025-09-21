using System;

class Car
{
    public string Model;
    public double FuelAmount;
    public double FuelConsumptionPerKm;
    public double DistanceTraveled;

    public Car(string Model, double FuelAmount, double FuelConsumptionPerKm)
    {
        this.Model = Model;
        this.FuelAmount = FuelAmount;
        this.FuelConsumptionPerKm = FuelConsumptionPerKm;
        DistanceTraveled = 0;
    }

    public void Drive(double distance)
    {
        double neededFuel = distance * FuelConsumptionPerKm;
        if (neededFuel <= FuelAmount)
        {
            FuelAmount -= neededFuel;
            DistanceTraveled += distance;
        }
        else
        {
            Console.WriteLine("Insufficient fuel for the drive ");
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter number of cars:");
        int n = int.Parse(Console.ReadLine());
        List<Car> cars = new List<Car>();

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Enter car {i + 1}:");
            string line = Console.ReadLine();
            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            string model = parts[0];
            double fuelAmount = double.Parse(parts[1]);
            double fuelConsumption = double.Parse(parts[2]);

            Car car = new Car(model, fuelAmount, fuelConsumption);

            cars.Add(car);
        }

        while (true)
        {
            string commandLine = Console.ReadLine();
            if (commandLine == "End")
                break;

            string[] parts = commandLine.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string command = parts[0];
            string carModel = parts[1];
            double distance = double.Parse(parts[2]);

            if (command == "Drive")
            {
                Car currentCar = null;
                for (int i = 0; i < cars.Count; i++)
                {
                    if (cars[i].Model == carModel)
                    {
                        currentCar = cars[i];
                        break;
                    }
                }

                if (currentCar != null)
                    currentCar.Drive(distance);
            }
        }

        for (int i = 0; i < cars.Count; i++)
        {
            Car c = cars[i];
            Console.WriteLine($"{c.Model} {c.FuelAmount:F2} {c.DistanceTraveled}");
        }

    }
}
