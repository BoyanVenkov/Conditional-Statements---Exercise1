int temp = int.Parse(Console.ReadLine());
string dayTime = Console.ReadLine();

if (dayTime == "Morning")
{
    if (temp >= 10 && temp <= 18)
    {
        Console.WriteLine($"It's {temp} degrees, get your Sweatshirt and Sneakers.");
    }
    if (temp > 18 && temp <= 24)
    {
        Console.WriteLine($"It's {temp} degrees, get your Shirt and Moccasins.");
    }
    if (temp > 24)
    {
        Console.WriteLine($"It's {temp} degrees, get your T-Shirt and Sandals.");
    }
}
if (dayTime == "Afternoon")
{
    if (temp >= 10 && temp <= 18)
    {
        Console.WriteLine($"It's {temp} degrees, get your Shirt and Moccasins.");
    }
    if (temp > 18 && temp <= 24)
    {
        Console.WriteLine($"It's {temp} degrees, get your T-Shirt and Sandals.");
    }
    if (temp > 24)
    {
        Console.WriteLine($"It's {temp} degrees, get your Swim Suit and Barefoot.");
    }
    
}
if (dayTime == "Evening")
{
    if (temp >= 10 && temp <= 18)
    {
        Console.WriteLine($"It's {temp} degrees, get your Shirt and Moccasins.");
    }
    if (temp > 18 && temp <= 24)
    {
        Console.WriteLine($"It's {temp} degrees, get your Shirt and Moccasins.");
    }
    if (temp > 24)
    {
        Console.WriteLine($"It's {temp} degrees, get your Shirt and Moccasins.");
    }
}