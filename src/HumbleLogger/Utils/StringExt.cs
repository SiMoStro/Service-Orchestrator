namespace Service.Utils
{
    internal static class StringExt
    {
        public static string Flatten(this string? str)
        {
            if (str == null)
            {
                return string.Empty;
            }

            return str.Replace("\r", "").Replace("\n", ";");
        }
    }
}
