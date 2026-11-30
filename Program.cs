// var ok = "Hello, World!";
// Console.WriteLine(ok);

// // bool SomeValue (string str) {
// //     return str.Length > 0;
// // }

// string str = Console.ReadLine() ?? string.Empty;
// int ConvertToInteger(string str)
// {
//     try
//     {
//         return Convert.ToInt32(str);
//     }
//     catch (FormatException)
//     {
//         Console.WriteLine("Invalid input. Please enter a valid integer.");
//         return 0;
//     }
// }

// Console.WriteLine("The integer value is: " + ConvertToInteger(str));



// // Console.WriteLine(SomeValue(""));
// // Console.WriteLine("");
// Console.WriteLine("Press any key to continue...");
// Console.ReadKey();

using System;
namespace Program
{
    class Program
    {
        static void Main(string[] args)
        {
        //    Area.Area.Run(args);
            Person person = new Person();
            person.Name = "John Doe";
            person.displayInfo();
        }
    }
}