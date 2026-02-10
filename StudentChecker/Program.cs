/**
 * Ask the user for their first name
 * Ask the user for their age
 * if name is Bob or Sue address them as Professor
 * if not address them by name
 * 
 * if under 21 tell them to wait 21-age years to take the course
 * if over 21 just welcome them
 */

Console.Write("Please give me your first name: ");
string? firstName = Console.ReadLine();

string? ageText = string.Empty;
bool isValidAge = false;
int age = 0;

do
{
    Console.Write("Please give me you age: ");
    ageText = Console.ReadLine();
    isValidAge = int.TryParse(ageText, out age);
} while (!isValidAge);

if (firstName.ToLower() == "bob" || firstName.ToLower() == "sue")
{
    firstName = "Professor " + firstName;
}

if (age < 21)
{
    Console.WriteLine($"Please wait {21 - age} years before taking this course, {firstName}.");
}
else
{
    Console.WriteLine($"Welcome to the course, {firstName}.");
}

Console.ReadLine();