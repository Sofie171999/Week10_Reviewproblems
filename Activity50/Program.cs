var UserInput = Console.ReadLine();

int sum = 0;

foreach (var character in UserInput)
{
    sum = sum + Convert.ToInt32(character.ToString()); //this is an assignment --> the new sum is this
}

Console.WriteLine(sum);
