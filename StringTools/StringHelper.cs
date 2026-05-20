using System;
using System.Text.RegularExpressions;

namespace StringTools
{
    /// <summary>
    /// Набор утилит для работы со строками.
    /// </summary>
    public static class StringHelper
    {
        /// <summary>
        /// Переворачивает строку посимвольно.
        /// </summary>
        /// <param name="input">Исходная строка.</param>
        /// <returns>Перевёрнутая строка.</returns>
        /// <exception cref="ArgumentNullException">
        /// Если <paramref name="input"/> равен null.
        /// </exception>
        public static string Reverse(string input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input));

            char[] chars = input.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }

        /// <summary>
        /// Подсчитывает количество слов в строке.
        /// </summary>
        /// <param name="text">Текст для анализа.</param>
        /// <returns>Количество слов; 0 — для пустой строки.</returns>
        public static int WordCount(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            return Regex.Matches(text.Trim(), @"\S+").Count;
        }

        /// <summary>
        /// Переводит строку в формат TitleCase.
        /// </summary>
        /// <param name="text">Исходный текст.</param>
        /// <returns>Строка в формате TitleCase.</returns>
        public static string ToTitleCase(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            return System.Globalization.CultureInfo
                .CurrentCulture.TextInfo.ToTitleCase(text.ToLower());
        }

        /// <summary>
        /// Проверяет, является ли строка палиндромом.
        /// Регистр и пробелы игнорируются.
        /// </summary>
        /// <param name="text">Строка для проверки.</param>
        /// <returns>true — если палиндром.</returns>
        public static bool IsPalindrome(string text)
        {
            if (text == null)
                return false;

            string clean = Regex.Replace(text, @"\s+", "").ToLower();
            return clean == Reverse(clean);
        }
    }
}