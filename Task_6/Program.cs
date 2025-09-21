using System;

class Engine
{
    public string Model;
    public int Power;
    public string Displacement;
    public string Efficiency;

    public Engine(string Model, int Power)
    {
        this.Model = Model;
        this.Power = Power;
        Displacement = "n/a";
        Efficiency = "n/a";
    }
}

class Car
{
    public string Model;
    public Engine Engine;
    public string Weight;
    public string Color;

    public Car(string Model, Engine Engine)
    {
        this.Model = Model;
        this.Engine = Engine;
        Weight = "n/a";
        Color = "n/a";
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter number of engines:");
        int n = int.Parse(Console.ReadLine());
        List<Engine> engines = new List<Engine>();

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Enter engine {i + 1}:");
            string line = Console.ReadLine();
            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            string model = parts[0];
            int power = int.Parse(parts[1]);

            Engine engine = new Engine(model, power);

            if (parts.Length == 3)
            {
                string optional = parts[2];
                bool isNumber = true;
                for (int k = 0; k < optional.Length; k++)
                {
                    if (!char.IsDigit(optional[k]))
                    {
                        isNumber = false;
                        break;
                    }
                }
                if (isNumber)
                    engine.Displacement = optional;
                else
                    engine.Efficiency = optional;
            }
            else if (parts.Length == 4)
            {
                engine.Displacement = parts[2];
                engine.Efficiency = parts[3];
            }

            engines.Add(engine);
        }

        Console.WriteLine("Enter number of cars:");
        int m = int.Parse(Console.ReadLine());
        List<Car> cars = new List<Car>();

        for (int i = 0; i < m; i++)
        {
            Console.WriteLine($"Enter car {i + 1}:");
            string line = Console.ReadLine();
            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            string carModel = parts[0];
            string engineModel = parts[1];

            Engine carEngine = null;
            for (int j = 0; j < engines.Count; j++)
            {
                if (engines[j].Model == engineModel)
                {
                    carEngine = engines[j];
                    break;
                }
            }

            Car car = new Car(carModel, carEngine);

            if (parts.Length == 3)
            {
                string optional = parts[2];
                bool isNumber = true;
                for (int k = 0; k < optional.Length; k++)
                {
                    if (!char.IsDigit(optional[k]))
                    {
                        isNumber = false;
                        break;
                    }
                }
                if (isNumber)
                    car.Weight = optional;
                else
                    car.Color = optional;
            }
            else if (parts.Length == 4)
            {
                car.Weight = parts[2];
                car.Color = parts[3];
            }

            cars.Add(car);
        }

        for (int i = 0; i < cars.Count; i++)
        {
            Car car = cars[i];
            Console.WriteLine($"{car.Model}:");
            Console.WriteLine($"  {car.Engine.Model}:");
            Console.WriteLine($"    Power: {car.Engine.Power}");
            Console.WriteLine($"    Displacement: {car.Engine.Displacement}");
            Console.WriteLine($"    Efficiency: {car.Engine.Efficiency}");
            Console.WriteLine($"  Weight: {car.Weight}");
            Console.WriteLine($"  Color: {car.Color}");
        }

    }
}
