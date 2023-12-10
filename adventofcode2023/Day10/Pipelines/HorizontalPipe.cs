namespace adventofcode2023.Day10.Pipelines
{
    internal class HorizontalPipe : Pipe
    {
        public HorizontalPipe()
            : base(new Vector(1, 0), new Vector(1, 0))
        { }

        public override void Rotate(Vector direction, Vector other)
        {
            // No op
        }
    }
}
