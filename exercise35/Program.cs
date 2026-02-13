public class Car
{
    public string Brand;
    public string Model;
    public int Year;

    public Car(string brand, string model, int year)
    {
        Brand = brand;
        Model = model;
        Year = year;
    }
    
    public void ShowInfo()
    {
        Console.WriteLine($"Car Informations: ");
        Console.WriteLine("");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Model: {Model}");
        Console.WriteLine($"Year: {Year}");
    }
}

class Program
{   
    static void Main(String[] args)
    {
        
        Car carInfo = new Car("Honda", "Civic", 2000);
        carInfo.ShowInfo();
    }
    
}
