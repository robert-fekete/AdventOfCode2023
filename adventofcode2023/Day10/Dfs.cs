using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adventofcode2023.Day10
{
    internal class Dfs
    {
        public static void FillTheGap(Vector start, Predicate<Vector> isWall, HashSet<Vector> visited)
        {
            var deltas = new[] { new Vector(1, 0), new Vector(-1, 0), new Vector(0, 1), new Vector(0, -1) };
            var backlog = new Stack<Vector>();
            backlog.Push(start);

            while (backlog.Any())
            {
                var current = backlog.Pop();

                if (visited.Contains(current))
                {
                    continue;
                }
                visited.Add(current);

                foreach (var delta in deltas)
                {
                    var next = current.Add(delta);
                    if (!isWall(next))
                    {
                        backlog.Push(next);
                    }
                }
            }
        }
    }
}
