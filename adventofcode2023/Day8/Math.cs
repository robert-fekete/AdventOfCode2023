namespace adventofcode2023.Day8
{
    internal class Math
    {
        public static long FindLeastCommonMultiple(long a, long b)
        {
            return (a * b / GreatestCommonDivider(a, b));
        }

        private static long GreatestCommonDivider(long a, long b)
        {
            while (b != 0)
            {
                var temp = b;
                b = a % b;
                a = temp;
            }

            return a;
        }
    }
}
