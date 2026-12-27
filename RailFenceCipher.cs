using System;
using System.Text;

namespace CipherLab.Algorithms
{
    public static class RailFenceCipher
    {
        public static string Encrypt(string text, int rails)
        {
            Validate(text, rails);

            StringBuilder[] rows = new StringBuilder[rails];

            for (int i = 0; i < rails; i++)
                rows[i] = new StringBuilder();

            int row = 0;
            int direction = 1;

            foreach (char c in text)
            {
                rows[row].Append(c);

                if (row == 0)
                    direction = 1;
                else if (row == rails - 1)
                    direction = -1;

                row += direction;
            }

            StringBuilder result = new StringBuilder();

            foreach (StringBuilder rail in rows)
                result.Append(rail);

            return result.ToString();
        }

        public static string Decrypt(string text, int rails)
        {
            Validate(text, rails);

            int[] pattern = new int[text.Length];

            int row = 0;
            int direction = 1;

            for (int i = 0; i < text.Length; i++)
            {
                pattern[i] = row;

                if (row == 0)
                    direction = 1;
                else if (row == rails - 1)
                    direction = -1;

                row += direction;
            }

            int[] counts = new int[rails];

            foreach (int r in pattern)
                counts[r]++;

            string[] railChars = new string[rails];
            int position = 0;

            for (int r = 0; r < rails; r++)
            {
                railChars[r] = text.Substring(position, counts[r]);
                position += counts[r];
            }

            int[] indexes = new int[rails];
            StringBuilder result = new StringBuilder();

            foreach (int r in pattern)
            {
                result.Append(railChars[r][indexes[r]]);
                indexes[r]++;
            }

            return result.ToString();
        }

        private static void Validate(string text, int rails)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Please enter a text.");

            if (rails < 2 || rails > text.Length)
            {
                throw new ArgumentException(
                    "Number of rails must be between 2 and the text length."
                );
            }
        }
    }
}