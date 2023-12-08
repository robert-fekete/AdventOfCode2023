using System.Text;

namespace adventofcode2023.Day7
{
    internal class CardLabel : IComparable<CardLabel>, IEquatable<CardLabel?>
    {
        private readonly char label;
        private readonly Dictionary<char, int> faceCardValues;

        public CardLabel(char label, Dictionary<char, int> faceCardValues)
        {
            this.label = label;
            this.faceCardValues = faceCardValues;
        }
        public bool IsJoker => label == 'J';
        private int Value => faceCardValues.ContainsKey(label) ? faceCardValues[label] : label - '0';

        public int CompareTo(CardLabel? other)
        {
            return Value.CompareTo(other!.Value);
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as CardLabel);
        }

        public bool Equals(CardLabel? other)
        {
            return other is not null &&
                   label == other.label;
        }

        public override int GetHashCode()
        {
            return Encoding.ASCII.GetBytes(new[] { label })[0];
        }

        public override string ToString()
        {
            return label.ToString();
        }
    }
}
