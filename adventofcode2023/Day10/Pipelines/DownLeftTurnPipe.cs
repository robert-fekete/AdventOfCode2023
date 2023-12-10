namespace adventofcode2023.Day10.Pipelines
{
    internal class DownLeftTurnPipe : Pipe
    {
        public DownLeftTurnPipe()
            : base(new Vector(0, 1), new Vector(-1, 0))
        { }

        public override void Rotate(Vector direction, Vector other)
        {
            if (oneDirection.Inflow == direction)
            {
                other.RotateRight();
            }
            else 
            {
                other.RotateLeft();
            }
        }
    }
}
