// See https://aka.ms/new-console-template for more information

decimal.TryParse(Console.ReadLine(), out decimal UserInput1);

decimal.TryParse(Console.ReadLine(), out decimal UserInput2);

if(UserInput1%UserInput2==0)
    Console.WriteLine("Multiples");
else
    Console.WriteLine("Not Multiples");
