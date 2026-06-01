namespace homework8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"../../../CarsData.txt";

            string[] lines = File.ReadAllLines(path);

            Car[] cars = new Car[lines.Length];

            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(',');

               

                cars[i] = new Car(
                    parts[0],
                    parts[1], int.Parse(parts[2]), 
                    double.Parse(parts[3]), 
                    parts[4]
                );
            }

            Console.WriteLine(" ALL CARS ");

            for (int i = 0; i < cars.Length; i++)
            {
                cars[i].PrintInfo();
            }

            Console.WriteLine("\nNEW CARS ");

            for (int i = 0; i < cars.Length; i++)
            {
                if (cars[i].IsNew())
                {
                    Console.WriteLine(cars[i].Brand + " is new");
                }
            }

            Console.WriteLine("\nEXPENSIVE CARS");

            for (int i = 0; i < cars.Length; i++)
            {
                if (cars[i].IsExpensive())
                {
                    Console.WriteLine(cars[i].Brand + " is expensive");
                }
            }

            Console.WriteLine("\nCHANGE COLOR");

            if (cars.Length > 0)
            {
                cars[0].ChangeColor("Black");
                cars[0].PrintInfo();
            }

            Console.WriteLine("\nDISCOUNT");

            if (cars.Length > 3)
            {
                cars[3].Discount(10);
                cars[3].PrintInfo();
            }
        }
    }
}
