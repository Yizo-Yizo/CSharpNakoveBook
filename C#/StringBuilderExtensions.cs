using System;
using System.Text;

namespace C_
{
    public static class StringBuilderExtensions
    {
        // Ch 22 No. 1
        public static StringBuilder Substring(this StringBuilder stringBuilder, int index, int length)
        {
            if (stringBuilder == null)
            {
                throw new ArgumentNullException(nameof(stringBuilder));
            }

            if (index < 0 || length < 0 || index > stringBuilder.Length)
            {
                throw new ArgumentOutOfRangeException("Index or length is out of range.");
            }

            if (length == 0)
            {
                return new StringBuilder();
            }

            // Ensure the substring does not go beyond the string's length
            int actualLength = Math.Min(length, stringBuilder.Length - index);

            StringBuilder newStringBuilder = new StringBuilder(actualLength);
            for (int i = 0; i < actualLength; i++)
            {
                newStringBuilder.Append(stringBuilder[index + i]);
            }

            return newStringBuilder;
        }
    }
}
