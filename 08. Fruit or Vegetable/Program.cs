//"banana", "apple", "kiwi", "cherry" or "lemon"
//"cucumber", "pepper" or "carrot"


string input = Console.ReadLine();

if (input == "banana" || input == "apple" || input == "kiwi" || input == "cherry" || input == "lemon")
{
    Console.WriteLine("fruit");
    return;
}
if (input == "cucumber" || input == "pepper" || input == "carrot")
{
    Console.WriteLine("vegetable");
    return;
}
else
{
    Console.WriteLine("unknown");
    return;
}