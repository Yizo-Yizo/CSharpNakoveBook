using System;
using System.Collections.Generic;

namespace C_
{
    public static class IEnumerableExtension
    {
        public static double Sum(this IEnumerable<double> source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source), "Source cannot be null.");
            }

            double sum = 0;
            for (int i = 0; i < source.Count(); i++)
            {
                sum += source.ElementAt(i);
            }

            return sum;
        }

        public static double Min(this IEnumerable<double> source)
        {
            if (source == null)
            {
                throw new ArgumentException("Source cannot be null.", nameof(source));
            }

            double min = source.ElementAt(0);

            for (int i = 0; i < source.Count(); i++)
            {
                double current = source.ElementAt(i);
                if (current < min)
                {
                    min = current;
                }
            }

            return min;
        }

        public static double Max(this IEnumerable<double> source)
        {
            if (source == null)
            {
                throw new ArgumentException("Source cannot be null.", nameof(source));
            }

            double max = source.ElementAt(0);

            for (int i = 0; i < source.Count(); i++)
            {
                double current = source.ElementAt(i);
                if (current > max)
                {
                    max = current;
                }
            }

            return max;
        }

        public static double Average(this IEnumerable<double> source)
        {
            if (source == null)
            {
                throw new ArgumentException("Source cannot be null.", nameof(source));
            }

            double sum = 0;
            int count = 0;

            for (int i = 0; i < source.Count(); i++)
            {
                sum += source.ElementAt(i);
                count++;
            }

            if (count == 0)
            {
                throw new InvalidOperationException("Sequence contains no elements.");
            }

            return sum / count;
        }
    }
}
