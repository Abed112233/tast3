Console.WriteLine(" Enter the number of days");
string input_2 = Console.ReadLine();

switch (input_2)
{
    case "1":
        Console.WriteLine("this is a Sunday");
        break;

    case "2":
        Console.WriteLine("this is a Monday");
        break;
    case "3":
        Console.WriteLine("this is a Tuesday");
        break;

    case "4":
        Console.WriteLine("this is a Wednesday");
        break;

    case "5":
        Console.WriteLine("this is a Thursday");
        break;

    case "6":
        Console.WriteLine("this is a Friday");
        break;

    case "7":
        Console.WriteLine("this is a Saturday");
        break;

    default:
        Console.WriteLine("Invalid input");
        break;
}
