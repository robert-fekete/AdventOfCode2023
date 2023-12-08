namespace adventofcode2023.Day8
{
    internal record struct Node(string Id,
                                string Left,
                                string Right)
    {
        public bool IsHumanStartingNode => Id == "AAA";
        public bool IsHumanTargetNode => Id == "ZZZ";
        public bool IsGhostStartingNode => Id.EndsWith("A");
        public bool IsGhostTargetNode => Id.EndsWith("Z");
    }
}
