namespace adventofcode2023.Day7
{
    internal class HandClassifier
    {
        private readonly bool handleJokers;

        public HandClassifier(bool handleJokers)
        {
            this.handleJokers = handleJokers;
        }

        public HandType Classify(CardLabel[] hand)
        {
            IEnumerable<CardLabel> handToClassify = hand;
            if (handleJokers)
            {
                handToClassify = hand.Where(c => !c.IsJoker);
            }

            var uniqueCards = new HashSet<CardLabel>(handToClassify);
            var groups = handToClassify.GroupBy(card => card).OrderByDescending(g => g.Count());

            var largestGroupSize = groups.Any() ? groups.First().Count() : 0;
            if (handleJokers)
            {
                largestGroupSize += hand.Count(c => c.IsJoker);
            }

            return ClassifyHand(uniqueCards.Count, largestGroupSize);
        }

        private HandType ClassifyHand(int numberOfUniqueCards, int largestGroupSize)
        {

            if (numberOfUniqueCards <= 1)
            {
                return HandType.FiveOfKind;
            }
            else if (numberOfUniqueCards == 2)
            {
                if (largestGroupSize == 4)
                {
                    return HandType.FourOfKind;
                }
                else if (largestGroupSize == 3)
                {
                    return HandType.FullHouse;
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }
            else if (numberOfUniqueCards == 3)
            {
                if (largestGroupSize == 3)
                {
                    return HandType.ThreeOfKind;
                }
                else if (largestGroupSize == 2)
                {
                    return HandType.TwoPair;
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }
            else if (numberOfUniqueCards == 4)
            {
                return HandType.OnePair;
            }
            else
            {
                return HandType.HighCard;
            }
        }
    }
}
