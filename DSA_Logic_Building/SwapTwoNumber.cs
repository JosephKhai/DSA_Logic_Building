namespace DSA_Logic_Building
{
    public static class SwapTwoNumber
    {
        public static void SwapTwoNumbers(int a, int b)
        {
            Console.WriteLine($"Before swapping: a = {a}, b = {b}");

            // Swapping using a temporary variable
            int temp;
            temp = a;
            a = b;
            b = temp;

            Console.WriteLine($"After swapping: a = {a}, b = {b}");
        }
    }
}
