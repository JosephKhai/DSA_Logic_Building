
using DSA_Logic_Building;

class Program
{
    static void Main(string[] args)
    {
        //Console.WriteLine("Enter a number to check if it is even or odd:");
        //var input = Console.ReadLine();
        //bool result = IsEven.IsEvenNumber(Convert.ToInt32(input));

        //Console.WriteLine($"Is {input} an even number? {result}");

        //Console.ReadLine();


        //Console.WriteLine("Enter a number to print multiplication table:");
        //var input2 = Console.ReadLine();
        //Console.WriteLine($"Multiplication Table of {input2}:");
        //MultiplicationTable.MultiplyTable(Convert.ToInt32(input2));

        //Console.ReadLine();


        //Console.WriteLine("Enter a number to sum:");
        //var input3 = Console.ReadLine();
        //Console.WriteLine($"A Sum of {input3}:");
        //var sumResult = SumOfNaturalNumber.SumOfNaturalNumbers(Convert.ToInt32(input3));
        //Console.WriteLine(sumResult);


        //Console.WriteLine("Enter a number to sum of square:");
        //var input4 = Console.ReadLine();
        //Console.WriteLine($"A Sum of {input4}:");
        //var sumResult = SumOfSquare.SumOfSquareOfNaturalNumbers(Convert.ToInt32(input4));
        //Console.WriteLine(sumResult);


        //Console.WriteLine("Enter first number:");
        //var first = Console.ReadLine();
        //Console.WriteLine("Enter second number:");
        //var second = Console.ReadLine();

        //SwapTwoNumber.SwapTwoNumbers(Convert.ToInt32(first), Convert.ToInt32(second));


        Console.WriteLine("Enter first number:");
        var first = Console.ReadLine();
        Console.WriteLine("Enter second number:");
        var second = Console.ReadLine();

        var result = ClosestNumber.FindClosestNumber(Convert.ToInt32(first), Convert.ToInt32(second));
        Console.WriteLine($"Closest number to {first} that is divisible by {second} is: {result}");




    }

}