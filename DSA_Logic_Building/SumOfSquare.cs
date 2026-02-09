namespace DSA_Logic_Building
{
    public static class SumOfSquare
    {
        public static int SumOfSquareOfNaturalNumbers(int n)
        {
            int sum = 0;
            for (int i = 1; i <= n; i++)
            {
                sum += i * i;
            }

            return sum;
        }
    }
}
