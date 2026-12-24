using System;
using ClickToEarn.Economy;
using TMPro;

namespace ClickToEarn.Views
{
    /// <summary>
    /// Allocation-free text for labels that change often (money, levels, prices bought by managers
    /// every frame). Build the string into a reusable buffer with the fluent <c>Append*</c> calls,
    /// then <see cref="Commit"/> pushes it to TMP via SetCharArray — only if it differs from what is shown.
    /// <code>_levelText.Begin().Append("Level: ").AppendInt(level).Commit();</code>
    /// </summary>
    public sealed class CachedText
    {
        private readonly TMP_Text _text;
        private char[] _shown;
        private char[] _next;
        private int _shownLength = -1;
        private int _length;

        public CachedText(TMP_Text text, int capacity = 48)
        {
            _text = text;
            _shown = new char[capacity];
            _next = new char[capacity];
        }

        public CachedText Begin()
        {
            _length = 0;
            return this;
        }

        public CachedText Append(string value)
        {
            Reserve(value.Length);
            foreach (char c in value)
            {
                _next[_length++] = c;
            }
            return this;
        }

        public CachedText Append(char value)
        {
            Reserve(1);
            _next[_length++] = value;
            return this;
        }

        /// <summary>Money in idle-game format, see <see cref="MoneyFormatter"/>.</summary>
        public CachedText AppendMoney(double value)
        {
            Reserve(MoneyFormatter.MaxLength);
            _length = MoneyFormatter.Write(value, _next, _length);
            return this;
        }

        public CachedText AppendInt(long value)
        {
            Reserve(20);
            if (value < 0)
            {
                _next[_length++] = '-';
                value = -value;
            }

            int digits = 1;
            for (long n = value / 10; n > 0; n /= 10)
            {
                digits++;
            }
            for (int i = _length + digits - 1; i >= _length; i--)
            {
                _next[i] = (char)('0' + value % 10);
                value /= 10;
            }
            _length += digits;
            return this;
        }

        /// <summary>Whole numbers without decimals (30), others with one (2.5).</summary>
        public CachedText AppendCompact(double value)
        {
            long tenths = (long)Math.Round(value * 10, MidpointRounding.AwayFromZero);
            AppendInt(tenths / 10);
            if (tenths % 10 != 0)
            {
                Append('.').Append((char)('0' + Math.Abs(tenths % 10)));
            }
            return this;
        }

        /// <summary>Shows the built text unless it is already shown. Returns true if the label changed.</summary>
        public bool Commit()
        {
            if (_length == _shownLength && _next.AsSpan(0, _length).SequenceEqual(_shown.AsSpan(0, _length)))
                return false;

            if (_shown.Length < _next.Length)
            {
                _shown = new char[_next.Length];
            }
            Array.Copy(_next, _shown, _length);
            _shownLength = _length;
            _text.SetCharArray(_shown, 0, _length);
            return true;
        }

        // Grows only when a longer text than ever before is built, never in a steady state.
        private void Reserve(int extra)
        {
            if (_length + extra <= _next.Length)
                return;

            Array.Resize(ref _next, Math.Max(_next.Length * 2, _length + extra));
        }
    }
}
