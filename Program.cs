class Car
{
    private string name;
    private int year;
    private decimal speed;
    private decimal price;
    public Car(string name, int year, decimal speed, decimal price)
    {
        Name = name;
        Year = year;
        Speed = speed;
        Price = price;
    }
    public string Name
    {
        get
        {
            return name;
        }
        set
        {
            if (value != "")
            {
                name = value;
            }
            else
            {
                Console.WriteLine("iltimos nomini kiriting");
            }
        }
    }
    public int Year
    {
        get
        {
            return year;
        }
        set
        {
            if (value > 0)
            {
                year = value;
            }
            else
            {
                Console.WriteLine("iltimos yilni kiriting");
            }
        }
    }
    public decimal Speed
    {
        get
        {
            return speed;
        }
        set
        {
            if (value > 0)
            {
                speed = value;
            }
            else
            {
                Console.WriteLine("ilitmos tezlikni kiriting");
            }
        }
    }
    public decimal Price
    {
        get
        {
            return price;
        }
        set
        {
            if (value > 0)
            {
                price = value;
            }
            else
            {
                Console.WriteLine("iltimos narxni kiriting");
            }
        }
    }
    public string GetCarInfo()
    {
        return $"Mashina nomi: {name}\n" +
               $"Mashina yili: {year}\n" +
               $"Mashina tezligi: {speed}\n" +
               $"Mashina narxi: {price}\n";
    }
    public decimal CalculateDepreciation(int years)
    {
        decimal newPrice = price;
        for (int i = 0; i < years; i++)
        {
            newPrice *= 0.9m;
            Console.WriteLine($"{i+1}-yil {newPrice:F2}");
        }
        return newPrice;
    }
}
class Program
{
    static void Main()
    {
        Car car = new Car("Li 9",2024,200m,25.500m);
        Console.WriteLine(car.GetCarInfo());
        car.Name = "Leapmotor";
        car.Year = 2025;
        car.Speed = 299m;
        car.Price = 27.500m;
        Console.WriteLine(car.GetCarInfo());
        decimal depreciation = car.CalculateDepreciation(3);
    }
}