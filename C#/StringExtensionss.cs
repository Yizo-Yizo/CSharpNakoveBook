using System.Text;

namespace C_
{
    public static class StringBuilderExtensionss
    {
        public static string CapitilazeFirstLetter(this string str)
        {
            StringBuilder newString = new StringBuilder();

            if (string.IsNullOrEmpty(str))
            {
                return str;
            }

            var words = str.Split(' ');

            foreach (var word in words)
            {
                newString.Append(word[0].ToString().ToUpper() + word.Substring(1) + " ");
            }

            return newString.ToString().TrimEnd();
        }
    }
}