string season = Console.ReadLine();
string accType = Console.ReadLine();
int days = int.Parse(Console.ReadLine());

double expences = 0;

if (accType == "Hotel")
{
    if (season == "Spring")
    {
        expences =days * 30 * 0.8;
    }
    if (season == "Summer")
    {
        expences = days * 50;
    }
    if (season == "Autumn")
    {
        expences = days * 20 * 0.7;
    }
    if (season == "Winter")
    {
        expences = days * 40 * 0.9;
    }
}
if (accType == "Camping")
{
    if (season == "Spring")
    {
        expences = days * 10 * 0.8;
    }
    if (season == "Summer")
    {
        expences = days * 30;
    }
    if (season == "Autumn")
    {
        expences = days * 15 * 0.7;
    }
    if (season == "Winter")
    {
        expences = days * 10 * 0.9;
    }
}
Console.WriteLine($"{expences:f2}");