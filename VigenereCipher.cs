using System;
using System.Text;

namespace CipherLab.Algorithms
{
    public static class VigenereCipher
    {
        public static string Encrypt(string text, string key)
        {
            Validate(text, key);

            StringBuilder result = new StringBuilder();
            int keyIndex = 0;

            foreach (char c in text)
            {
                if ((c >= 'A' && c <= 'Z') ||
                    (c >= 'a' && c <= 'z'))
                {
                    char baseChar = char.IsUpper(c) ? 'A' : 'a';

                    int shift = char.ToUpper(key[keyIndex % key.Length]) - 'A';

                    char encrypted = (char)(
                        (c - baseChar + shift) % 26 + baseChar
                    );

                    result.Append(encrypted);
                    keyIndex++;
                }
                else
                {
                    result.Append(c);
                }
            }

            return result.ToString();
        }

        public static string Decrypt(string text, string key)
        {
            Validate(text, key);

            StringBuilder result = new StringBuilder();
            int keyIndex = 0;

            foreach (char c in text)
            {
                if ((c >= 'A' && c <= 'Z') ||
                    (c >= 'a' && c <= 'z'))
                {
                    char baseChar = char.IsUpper(c) ? 'A' : 'a';

                    int shift = char.ToUpper(key[keyIndex % key.Length]) - 'A';

                    char decrypted = (char)(
                        (c - baseChar - shift + 26) % 26 + baseChar
                    );

                    result.Append(decrypted);
                    keyIndex++;
                }
                else
                {
                    result.Append(c);
                }
            }

            return result.ToString();
        }

        private static void Validate(string text, string key)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Please enter a text.");

            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Please enter a key.");

            foreach (char c in key)
            {
                if (!((c >= 'A' && c <= 'Z') ||
                      (c >= 'a' && c <= 'z')))
                {
                    throw new ArgumentException(
                        "Vigenere key must contain English letters only (A-Z)."
                    );
                }
            }
        }
    }
}