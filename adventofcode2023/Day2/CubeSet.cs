namespace adventofcode2023.Day2
{
    internal class CubeSet
    {
        private readonly int red;
        private readonly int green;
        private readonly int blue;

        public CubeSet(int red, int green, int blue)
        {
            this.red = red;
            this.green = green;
            this.blue = blue;
        }

        internal CubeSet GetMinimumReveal(CubeSet other)
        {
            return new CubeSet(Math.Max(red, other.red), Math.Max(green, other.green), Math.Max(blue, other.blue));
        }

        internal int GetPower()
        {
            return red * green * blue;
        }

        internal bool SmallerThanEqualTo(CubeSet other)
        {
            return red <= other.red && green <= other.green && blue <= other.blue;
        }
    }
}
