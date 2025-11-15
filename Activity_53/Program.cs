//use while-loop because we don't know how many words the user will write

// use string functions 

// A string has much more methods. Explore them by using code completion:
// Type `.` after the string to see all the available methods.

var sentence = "";

while (true)
{
    var word = Console.ReadLine();  //now the user can write a word for the sentence 
    
    if (word.EndsWith("."))
    {
        sentence = sentence + " " + word; // this is the code to end the loop
        break;
    }
    sentence = sentence + " " + word;  // if the word doesn't end with "." then the old sentence is used again and now put in a space and the add the new word. 
    
}
Console.WriteLine(sentence);
