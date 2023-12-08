namespace adventofcode2023.Day7
{
    internal class Hand : IComparable<Hand>
    {
        private readonly CardLabel[] cards;
        private readonly HandClassifier classifier;

        public Hand(IEnumerable<CardLabel> cards, HandClassifier classifier)
        {
            this.cards = cards.ToArray();
            this.classifier = classifier;
        }

        public int CompareTo(Hand? other)
        {
            if (other == null) return 1;

            var handType = classifier.Classify(cards);
            var otherHandType = classifier.Classify(other.cards);
            var handTypeCompare = handType.CompareTo(otherHandType);

            if (handTypeCompare != 0)
            {
                return handTypeCompare;
            }

            for(int i = 0; i < cards.Length; i++)
            {
                var cardCompare = cards[i].CompareTo(other.cards[i]);
                if (cardCompare != 0)
                {
                    return cardCompare;
                }
            }

            return 0;
        }

        public override string ToString()
        {
            return $"{string.Join("", cards.Select(c => c.ToString()))} - {classifier.Classify(cards)}";
        }
    }
}
