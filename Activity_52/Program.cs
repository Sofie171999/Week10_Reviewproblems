//boolean logic (yes or no)
Console.WriteLine("Is the lecture interesting? (y/n)");
string line = Console.ReadLine();
bool isLectureInteresting = line == "y";

Console.WriteLine("Does one of your friends join? (y/n)");
line = Console.ReadLine();
bool myFriendsJoin = line == "y";

Console.WriteLine("Do you have problems with the assignment? (y/n)");
line = Console.ReadLine();
bool haveProblemsWithTheAssignment = line == "y";

if (isLectureInteresting && (myFriendsJoin || haveProblemsWithTheAssignment))
{
    Console.WriteLine("go");
}
else
{
    Console.WriteLine("stay");
}

// || <-- or , && <-- and

