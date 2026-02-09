namespace DSA_Logic_Building
{
    public static class MultiplicationTable
    {
        public static void MultiplyTable(int number)
        {
            for (int i = 1; i <= 10; i++)
            {
                int result = number * i;
                Console.WriteLine($"{number} x {i} = {result}");
            }
        }
    }
}
