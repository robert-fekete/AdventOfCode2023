namespace adventofcode2023.Day8
{
    internal class Instructions
    {
        private readonly bool[] instructionsIsLeft;
        private int currentIndex = 0;

        public Instructions(IEnumerable<bool> instructionsIsLeft)
        {
            this.instructionsIsLeft = instructionsIsLeft.ToArray();
        }

        public string SelectNext(Node node)
        {
            if (currentIndex >= instructionsIsLeft.Length)
            {
                currentIndex = 0;
            }
            var isLeft = instructionsIsLeft[currentIndex];
            var nextNodeId = isLeft ? node.Left : node.Right;
            currentIndex++;

            return nextNodeId;
        }
    }
}
