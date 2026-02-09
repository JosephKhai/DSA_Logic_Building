namespace DSA_Logic_Building
{
    public static class ClosestNumber
    {
        public static int FindClosestNumber(int n, int m)
        {

            // First Approach

            //int q = n / m;
            //int n1 = m * q;
            //bool check = (m * n > 0);
            //int firstCheck = (m * (q + 1));
            //int secondCheck = (m * (q - 1));

            //int n2 = (m * n > 0) ? (m * (q + 1)) : (m * (q - 1));

            //int abs1 = Math.Abs(n - n1);
            //int abs2 = Math.Abs(n - n2);

            //if (Math.Abs(n - n1) < Math.Abs(n - n2))
            //    return n1;

            //return n2;


            // Second Approach
            int closest = 0;
            int mindifference = int.MaxValue;

            int n_m = n - Math.Abs(m);
            int nPlusM = n + Math.Abs(m);

            for (int i = n_m; i <= nPlusM; i++)
            {
                if (i % m == 0)
                {
                    int difference = Math.Abs(n - i);

                    if (difference < mindifference || (difference == mindifference && Math.Abs(i) > Math.Abs(closest)))
                    {
                        closest = i;
                        mindifference = difference;
                    }
                }
            }

            return closest;

        }
    }
}
