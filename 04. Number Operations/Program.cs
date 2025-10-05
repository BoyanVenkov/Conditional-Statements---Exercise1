double num1 = double.Parse(Console.ReadLine());
double num2 = double.Parse(Console.ReadLine());
string action = Console.ReadLine();

if (action == "+")
{
    Console.WriteLine($"{num1} + {num2} = {num1 + num2:f2}");
}
if (action == "-")
{
    Console.WriteLine($"{num1} - {num2} = {num1 - num2:f2}");
}
if (action == "*")
{
    Console.WriteLine($"{num1} * {num2} = {num1 * num2:f2}");
}
if (action == "/")
{
    Console.WriteLine($"{num1} / {num2} = {num1 / num2:f2}");
}