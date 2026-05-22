// Welcome message
Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

// Ask for package weight
Console.Write("Please enter the package weight: ");
int weight = Convert.ToInt32(Console.ReadLine());

// Check weight limit
if (weight > 50)
{
    Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
    return;
}

// Ask width
Console.Write("Please enter the package width: ");
int width = Convert.ToInt32(Console.ReadLine());

// Ask height
Console.Write("Please enter the package height: ");
int height = Convert.ToInt32(Console.ReadLine());

// Ask length
Console.Write("Please enter the package length: ");
int length = Convert.ToInt32(Console.ReadLine());

// Check dimensions
if ((width + height + length) > 50)
{
    Console.WriteLine("Package too big to be shipped via Package Express.");
    return;
}

// Calculate shipping quote
decimal quote = (width * height * length * weight) / 100m;

// Show result
Console.WriteLine($"Your estimated total for shipping this package is: ${quote:F2}");
Console.WriteLine("Thank you!");
