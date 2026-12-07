using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace PixelDash
{
    /// <summary>
    /// A stage parsed from its text file.
    /// </summary>
    /// <remarks>
    /// The file has <c>key: value</c> header lines, a line with <c>---</c>, then the map with one character
    /// per tile. The last map line is the bottom row (y = 0). See <see cref="Legend"/> for the characters.
    /// </remarks>
    public sealed class StageData
    {
        public const char Empty = '.';
        public const char Ground = '#';
        public const char Platform = '=';
        public const char Block = 'B';
        public const char Coin = 'o';
        public const char Spikes = '^';
        public const char Walker = 'w';
        public const char Flyer = 'f';
        public const char Heart = 'h';
        public const char PlayerStart = 'P';
        public const char Goal = 'G';

        public const string Legend = ".#=Bo^wfhPG";

        private readonly char[] _cells;

        private StageData(string title, int theme, int width, int height, char[] cells, Vector2Int playerStart, Vector2Int goal)
        {
            Title = title;
            Theme = theme;
            Width = width;
            Height = height;
            _cells = cells;
            PlayerStartCell = playerStart;
            GoalCell = goal;
        }

        public string Title { get; }

        public int Theme { get; }

        public int Width { get; }

        public int Height { get; }

        public Vector2Int PlayerStartCell { get; }

        public Vector2Int GoalCell { get; }

        /// <summary>The character at a cell; outside the map everything is empty.</summary>
        public char this[int x, int y] => x < 0 || y < 0 || x >= Width || y >= Height ? Empty : _cells[y * Width + x];

        /// <summary>Ground and blocks: solid from every side.</summary>
        public bool IsSolid(int x, int y)
        {
            var c = this[x, y];
            return c == Ground || c == Block;
        }

        /// <summary>Anything the player can stand on, including one-way platforms.</summary>
        public bool IsStandable(int x, int y)
        {
            return IsSolid(x, y) || this[x, y] == Platform;
        }

        public int Count(char c)
        {
            var count = 0;
            foreach (var cell in _cells)
            {
                if (cell == c)
                    count++;
            }

            return count;
        }

        public static StageData Parse(string text)
        {
            if (text == null)
                throw new ArgumentNullException(nameof(text));

            var lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            var header = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var index = 0;

            for (; index < lines.Length; index++)
            {
                var line = lines[index].Trim();
                if (line == "---")
                {
                    index++;
                    break;
                }

                if (line.Length == 0)
                    continue;

                var colon = line.IndexOf(':');
                if (colon <= 0)
                    throw new FormatException($"Line {index + 1}: expected 'key: value' or '---' but got '{line}'.");

                header[line.Substring(0, colon).Trim()] = line.Substring(colon + 1).Trim();
            }

            // Blank lines inside the map are rows of sky; blank lines at the end of the file are not rows.
            var rows = new List<string>();
            for (; index < lines.Length; index++)
                rows.Add(lines[index].TrimEnd());
            while (rows.Count > 0 && rows[rows.Count - 1].Length == 0)
                rows.RemoveAt(rows.Count - 1);

            if (rows.Count == 0)
                throw new FormatException("The stage has no map. Put the map after a '---' line.");

            var width = 0;
            foreach (var row in rows)
                width = Math.Max(width, row.Length);

            var height = rows.Count;
            var cells = new char[width * height];
            Vector2Int? player = null;
            Vector2Int? goal = null;

            for (var r = 0; r < height; r++)
            {
                var y = height - 1 - r;
                var row = rows[r];
                for (var x = 0; x < width; x++)
                {
                    var c = x < row.Length ? row[x] : Empty;
                    if (c == ' ')
                        c = Empty;

                    if (Legend.IndexOf(c) < 0)
                        throw new FormatException($"Unknown tile '{c}' at x={x}, y={y}. Known tiles: {Legend}");

                    if (c == PlayerStart)
                    {
                        if (player.HasValue)
                            throw new FormatException($"More than one player start ('{PlayerStart}').");
                        player = new Vector2Int(x, y);
                    }
                    else if (c == Goal)
                    {
                        if (goal.HasValue)
                            throw new FormatException($"More than one goal ('{Goal}').");
                        goal = new Vector2Int(x, y);
                    }

                    cells[y * width + x] = c;
                }
            }

            if (!player.HasValue)
                throw new FormatException($"The stage has no player start ('{PlayerStart}').");
            if (!goal.HasValue)
                throw new FormatException($"The stage has no goal ('{Goal}').");

            header.TryGetValue("title", out var title);
            var theme = 0;
            if (header.TryGetValue("theme", out var themeText) &&
                !int.TryParse(themeText, NumberStyles.Integer, CultureInfo.InvariantCulture, out theme))
                throw new FormatException($"'theme' must be a number but is '{themeText}'.");

            return new StageData(title ?? "Stage", theme, width, height, cells, player.Value, goal.Value);
        }
    }
}
