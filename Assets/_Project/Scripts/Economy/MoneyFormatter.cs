using System;

namespace ClickToEarn.Economy
{
    /// <summary>
    /// Idle-game number formatting: <c>999.9</c>, <c>1.23K</c>, <c>45.6M</c>, <c>789B</c>, <c>1.00T</c>,
    /// then two-letter suffixes <c>aa, ab, … az, ba, …</c> (1e15, 1e18, …). Three significant digits
    /// from 1K up, always rounded down, so the player never sees more money than they have.
    /// <see cref="Write"/> fills a caller-owned buffer and never allocates, so it is safe every frame.
    /// </summary>
    public static class MoneyFormatter
    {
        /// <summary>Longest output: sign, up to 4 integer digits, point, 2 decimals, 2-letter suffix.</summary>
        public const int MaxLength = 12;

        // Guards floor() against binary noise such as 0.3 * 10 = 2.9999999999999996.
        private const double FloorEpsilon = 1e-9;

        /// <summary>Writes <paramref name="value"/> into <paramref name="buffer"/> at <paramref name="start"/>; returns the index after the last char.</summary>
        public static int Write(double value, char[] buffer, int start)
        {
            int index = start;
            if (double.IsNaN(value))
                return WriteLiteral("NaN", buffer, index);

            if (value < 0)
            {
                buffer[index++] = '-';
                value = -value;
            }

            if (double.IsInfinity(value))
                return WriteLiteral("Inf", buffer, index);

            if (value < 1000)
                return WriteFixed(value, 1, buffer, index);

            int group = (int)Math.Floor(Math.Log10(value) / 3);
            double mantissa = value / Math.Pow(1000, group);
            // Log10 can be off by one ulp around exact powers of 1000.
            if (mantissa >= 1000)
            {
                group++;
                mantissa /= 1000;
            }
            else if (mantissa < 1)
            {
                group--;
                mantissa *= 1000;
            }

            int decimals = mantissa < 10 ? 2 : mantissa < 100 ? 1 : 0;
            index = WriteFixed(mantissa, decimals, buffer, index);
            return WriteSuffix(group, buffer, index);
        }

        /// <summary>Allocating convenience for UI that changes rarely (prices, popups).</summary>
        public static string ToString(double value)
        {
            char[] buffer = new char[MaxLength];
            int length = Write(value, buffer, 0);
            return new string(buffer, 0, length);
        }

        private static int WriteFixed(double value, int decimals, char[] buffer, int index)
        {
            long scale = (long)Pow10(decimals);
            long scaled = (long)Math.Floor(value * scale + FloorEpsilon);
            index = WriteDigits(scaled / scale, 1, buffer, index);
            if (decimals > 0)
            {
                buffer[index++] = '.';
                index = WriteDigits(scaled % scale, decimals, buffer, index);
            }
            return index;
        }

        private static int WriteDigits(long number, int minDigits, char[] buffer, int index)
        {
            int digits = 1;
            for (long n = number / 10; n > 0; n /= 10)
            {
                digits++;
            }
            digits = Math.Max(digits, minDigits);

            for (int i = index + digits - 1; i >= index; i--)
            {
                buffer[i] = (char)('0' + number % 10);
                number /= 10;
            }
            return index + digits;
        }

        private static int WriteSuffix(int group, char[] buffer, int index)
        {
            switch (group)
            {
                case 1: buffer[index++] = 'K'; return index;
                case 2: buffer[index++] = 'M'; return index;
                case 3: buffer[index++] = 'B'; return index;
                case 4: buffer[index++] = 'T'; return index;
            }

            int letters = group - 5;
            buffer[index++] = (char)('a' + letters / 26);
            buffer[index++] = (char)('a' + letters % 26);
            return index;
        }

        private static int WriteLiteral(string text, char[] buffer, int index)
        {
            foreach (char c in text)
            {
                buffer[index++] = c;
            }
            return index;
        }

        private static double Pow10(int power) => power == 0 ? 1 : power == 1 ? 10 : 100;
    }
}
