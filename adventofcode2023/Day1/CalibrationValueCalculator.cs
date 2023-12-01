namespace adventofcode2023.Day1
{
    internal class CalibrationValueCalculator
    {
        private readonly INumberDetectorStrategy detectorStrategy;

        public CalibrationValueCalculator(INumberDetectorStrategy detectorStrategy)
        {
            this.detectorStrategy = detectorStrategy;
        }

        public int GetCalibrationValue(string line)
        {
            var first = GetFirstNumber(line);
            var last = GetLastNumber(line);

            return first * 10 + last;
        }

        private int GetFirstNumber(string chars)
        {
            for (int index = 0; index < chars.Length; index++)
            {
                var pattern = detectorStrategy.Match(chars, index);
                if (pattern.IsMatch)
                {
                    return pattern.Value;
                }
            }

            throw new InvalidOperationException("Couldn't find a number in the string");
        }

        private int GetLastNumber(string chars)
        {
            for (int suffixLength = 0; suffixLength < chars.Length; suffixLength++)
            {
                var index = chars.Length - 1 - suffixLength;
                var pattern = detectorStrategy.Match(chars, index);
                if (pattern.IsMatch)
                {
                    return pattern.Value;
                }
            }

            throw new InvalidOperationException("Couldn't find a number in the string");
        }
    }
}
