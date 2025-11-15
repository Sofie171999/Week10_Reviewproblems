var UserInput = Console.ReadLine();

int.TryParse(UserInput, out var number);

int sum = 0;

while (number > 0)
{
    int digit = number % 10;
    sum = sum + digit;
    number /= 10;
}
Console.WriteLine(sum);