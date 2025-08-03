using System.Globalization;

public class myClass
{

    public static int CalculateSquare(int num)
    {
        return num * num;
    }
    public static void Main(String[] args)
    {



        while (true)
        {
            Console.WriteLine("Enter a number 1 to 10 or write quit to exit the app");

            string input = Console.ReadLine() ?? "";
            input = input.ToLower().Trim();

            if (input == "quit")
            {
                Console.WriteLine($"Thanks for using App. Goodbye !!!");
                break;
            }


            if (!int.TryParse(input, out int number))
            {

                Console.WriteLine($"Enter a valid input. please give a number.");
                continue;
            }

            if (!(number > 0 && number <= 10))
            {
                Console.WriteLine("Not in a range of 1 to 10");
                continue;
            }

            int square = CalculateSquare(number);
            Console.WriteLine($"Square of {number} = {square}");


        }
    }
}