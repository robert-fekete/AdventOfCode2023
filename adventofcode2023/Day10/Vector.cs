namespace adventofcode2023.Day10
{
    internal class Vector : IEquatable<Vector?>
    {
        private int x;
        private int y;

        public Vector((int X, int Y) position)
        {
            x = position.X;
            y = position.Y;
        }

        public Vector(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public int X => x;
        public int Y => y;
        public bool IsVertical => x == 0;

        public void RotateLeft()
        {
            (x, y) = (y, -x);
        }

        public void RotateRight()
        {
            (x, y) = (-y, x);
        }

        internal Vector Add(Vector other)
        {
            return new Vector(x + other.x, y + other.y);
        }

        internal Vector Subtract(Vector other)
        {
            return new Vector(x - other.x, y - other.y);
        }

        public Vector Invert()
        {
            return new Vector(-x, -y);
        }

        public override string ToString()
        {
            return $"({x};{y})";
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as Vector);
        }

        public bool Equals(Vector? other)
        {
            return other is not null &&
                   x == other.x &&
                   y == other.y;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(x, y);
        }

        public static bool operator ==(Vector? left, Vector? right)
        {
            return EqualityComparer<Vector>.Default.Equals(left, right);
        }

        public static bool operator !=(Vector? left, Vector? right)
        {
            return !(left == right);
        }
    }
}
