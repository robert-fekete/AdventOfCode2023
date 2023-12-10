namespace adventofcode2023.Day10.Pipelines
{
    internal class VerticalPipe : Pipe
    {
        public VerticalPipe()
            :base(new Vector(0, 1), new Vector(0, 1))
        { }

        public override void Rotate(Vector direction, Vector other)
        {
            // No op
        }
    }
}
