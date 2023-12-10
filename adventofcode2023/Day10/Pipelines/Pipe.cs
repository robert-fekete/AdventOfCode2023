namespace adventofcode2023.Day10.Pipelines
{
    internal abstract class Pipe
    {
        protected readonly (Vector Inflow, Vector Outflow) oneDirection;
        protected readonly (Vector Inflow, Vector Outflow) otherDirection;
        public Pipe(Vector inflow, Vector outflow)
        {
            oneDirection = (inflow, outflow);
            otherDirection = (outflow.Invert(), inflow.Invert());
        }

        public Vector DefaultOutflow => oneDirection.Outflow;

        public bool CanEnter(Vector direction)
        {
            return oneDirection.Inflow == direction || otherDirection.Inflow == direction;
        }

        public Vector GetNewDirection(Vector direction)
        {
            if (oneDirection.Inflow == direction)
            {
                return oneDirection.Outflow;
            }
            else if (otherDirection.Inflow == direction)
            {
                return otherDirection.Outflow;
            }
            else
            {
                throw new InvalidOperationException();
            }
        }

        public abstract void Rotate(Vector direction, Vector other);
    }
}
