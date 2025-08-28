using System.Text.RegularExpressions;

namespace Asp_Corporative.Utilities
{
    public static class SlugHelper
    {
        public static string GenerateSlug(string phrase)
        {
            if (string.IsNullOrWhiteSpace(phrase))
                return "";

            string str = phrase.ToLowerInvariant();

            str = str.Replace("ə", "e")
                     .Replace("ç", "c")
                     .Replace("ş", "s")
                     .Replace("ı", "i")
                     .Replace("ö", "o")
                     .Replace("ü", "u")
                     .Replace("ğ", "g");

            
            str = Regex.Replace(str, @"[^a-z0-9\s-]", "");

            str = Regex.Replace(str, @"\s+", " ").Trim();
            str = Regex.Replace(str, @"\s", "-");

            return str;
        }
    }
}
