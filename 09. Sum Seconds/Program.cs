int num1 = int.Parse(Console.ReadLine());
int num2 = int.Parse(Console.ReadLine());
int num3 = int.Parse(Console.ReadLine());

int totalSeconds = num1 + num2 + num3;

int minutes = totalSeconds / 60;
int seconds = totalSeconds % 60;

Console.WriteLine($"{minutes}:{seconds:d2}");