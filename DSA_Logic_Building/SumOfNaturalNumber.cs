namespace DSA_Logic_Building
{
    public static class SumOfNaturalNumber
    {
        public static int SumOfNaturalNumbers(int n)
        {
            int sum = 0;
            for (int i = 1; i <= n; i++)
            {
                sum += i;
            }
            return sum;
        }
    }
}
