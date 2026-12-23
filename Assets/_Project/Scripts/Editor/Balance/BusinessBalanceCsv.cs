using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ClickToEarn.Balance
{
    /// <summary>One business row of the balance table.</summary>
    public sealed class BusinessBalanceRow
    {
        public string Asset;
        public string DisplayName;
        public bool UnlockedAtStart;
        public double RevenuePerSecond;
        public int MaxLevel;
        public double PriceToOpen;
        public double PriceGrowth;
        public double SmallImprovementPrice;
        public double HugeImprovementPrice;
        public float SmallImprovementPercent;
        public float HugeImprovementPercent;
        public double ManagerPrice;
    }

    /// <summary>
    /// Reads and writes the business balance table (comma separated, header row,
    /// invariant-culture numbers, quotes around fields that contain commas or quotes).
    /// Pure, so it is unit-tested without assets.
    /// </summary>
    public static class BusinessBalanceCsv
    {
        public static readonly string[] Columns =
        {
            "asset", "displayName", "unlockedAtStart", "revenuePerSecond", "maxLevel", "priceToOpen", "priceGrowth",
            "smallImprovementPrice", "hugeImprovementPrice", "smallImprovementPercent", "hugeImprovementPercent",
            "managerPrice"
        };

        public static List<BusinessBalanceRow> Parse(string csv)
        {
            List<List<string>> table = ReadTable(csv);
            if (table.Count == 0)
                throw new FormatException("Balance CSV is empty.");

            Dictionary<string, int> index = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < table[0].Count; i++)
            {
                index[table[0][i].Trim()] = i;
            }
            foreach (string column in Columns)
            {
                if (!index.ContainsKey(column))
                    throw new FormatException($"Balance CSV has no '{column}' column.");
            }

            List<BusinessBalanceRow> rows = new List<BusinessBalanceRow>();
            for (int line = 1; line < table.Count; line++)
            {
                List<string> cells = table[line];
                if (cells.TrueForAll(string.IsNullOrWhiteSpace))
                    continue;

                string Cell(string column) => index[column] < cells.Count ? cells[index[column]].Trim() : "";
                double Number(string column)
                {
                    if (!double.TryParse(Cell(column), NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                        throw new FormatException($"Line {line + 1}: '{column}' is not a number: '{Cell(column)}'.");
                    return value;
                }

                bool Flag(string column)
                {
                    string value = Cell(column).ToLowerInvariant();
                    if (value == "true" || value == "1" || value == "yes")
                        return true;
                    if (value == "false" || value == "0" || value == "no" || value == "")
                        return false;
                    throw new FormatException($"Line {line + 1}: '{column}' is not true/false: '{Cell(column)}'.");
                }

                BusinessBalanceRow row = new BusinessBalanceRow
                {
                    Asset = Cell("asset"),
                    DisplayName = Cell("displayName"),
                    UnlockedAtStart = Flag("unlockedAtStart"),
                    RevenuePerSecond = Number("revenuePerSecond"),
                    MaxLevel = (int)Number("maxLevel"),
                    PriceToOpen = Number("priceToOpen"),
                    PriceGrowth = Number("priceGrowth"),
                    SmallImprovementPrice = Number("smallImprovementPrice"),
                    HugeImprovementPrice = Number("hugeImprovementPrice"),
                    SmallImprovementPercent = (float)Number("smallImprovementPercent"),
                    HugeImprovementPercent = (float)Number("hugeImprovementPercent"),
                    ManagerPrice = Number("managerPrice")
                };
                if (string.IsNullOrEmpty(row.Asset))
                    throw new FormatException($"Line {line + 1}: 'asset' is empty.");
                rows.Add(row);
            }
            return rows;
        }

        public static string Write(IEnumerable<BusinessBalanceRow> rows)
        {
            StringBuilder builder = new StringBuilder();
            builder.Append(string.Join(",", Columns)).Append('\n');
            foreach (BusinessBalanceRow row in rows)
            {
                builder.Append(Quote(row.Asset)).Append(',')
                    .Append(Quote(row.DisplayName)).Append(',')
                    .Append(row.UnlockedAtStart ? "true" : "false").Append(',')
                    .Append(Format(row.RevenuePerSecond)).Append(',')
                    .Append(row.MaxLevel.ToString(CultureInfo.InvariantCulture)).Append(',')
                    .Append(Format(row.PriceToOpen)).Append(',')
                    .Append(Format(row.PriceGrowth)).Append(',')
                    .Append(Format(row.SmallImprovementPrice)).Append(',')
                    .Append(Format(row.HugeImprovementPrice)).Append(',')
                    .Append(Format(row.SmallImprovementPercent)).Append(',')
                    .Append(Format(row.HugeImprovementPercent)).Append(',')
                    .Append(Format(row.ManagerPrice)).Append('\n');
            }
            return builder.ToString();
        }

        private static string Format(double value) => value.ToString("R", CultureInfo.InvariantCulture);

        private static string Quote(string value)
        {
            value = value ?? "";
            return value.IndexOfAny(new[] { ',', '"', '\n' }) >= 0 ? "\"" + value.Replace("\"", "\"\"") + "\"" : value;
        }

        private static List<List<string>> ReadTable(string csv)
        {
            List<List<string>> table = new List<List<string>>();
            List<string> row = new List<string>();
            StringBuilder cell = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < csv.Length; i++)
            {
                char c = csv[i];
                if (inQuotes)
                {
                    if (c == '"' && i + 1 < csv.Length && csv[i + 1] == '"')
                    {
                        cell.Append('"');
                        i++;
                    }
                    else if (c == '"')
                    {
                        inQuotes = false;
                    }
                    else
                    {
                        cell.Append(c);
                    }
                    continue;
                }

                switch (c)
                {
                    case '"': inQuotes = true; break;
                    case ',': row.Add(cell.ToString()); cell.Clear(); break;
                    case '\r': break;
                    case '\n':
                        row.Add(cell.ToString());
                        cell.Clear();
                        table.Add(row);
                        row = new List<string>();
                        break;
                    default: cell.Append(c); break;
                }
            }

            if (cell.Length > 0 || row.Count > 0)
            {
                row.Add(cell.ToString());
                table.Add(row);
            }
            return table;
        }
    }
}
