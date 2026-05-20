using System;

namespace StringTools
{
    /// <summary>
    /// Набор числовых утилит.
    /// </summary>
    public static class MathHelper
    {
        /// <summary>
        /// Вычисляет факториал неотрицательного числа.
        /// </summary>
        /// <param name="n">Неотрицательное целое число.</param>
        /// <returns>Значение n!</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Если n меньше нуля.
        /// </exception>
        public static long Factorial(int n)
        {
            if (n < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(n), "n должно быть >= 0.");

            long result = 1;

            for (int i = 2; i <= n; i++)
                result *= i;

            return result;
        }

        /// <summary>
        /// Проверяет, является ли число простым.
        /// </summary>
        /// <param name="n">Целое число.</param>
        /// <returns>true — если простое.</returns>
        public static bool IsPrime(int n)
        {
            if (n < 2) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;

            for (int i = 3; i * i <= n; i += 2)
            {
                if (n % i == 0)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Вычисляет площадь круга по радиусу.
        /// </summary>
        /// <param name="radius">Радиус >= 0.</param>
        /// <returns>Площадь круга.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Если radius меньше нуля.
        /// </exception>
        public static double CircleArea(double radius)
        {
            if (radius < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(radius), "Радиус не может быть отрицательным.");

            return Math.PI * radius * radius;
        }
    }
}