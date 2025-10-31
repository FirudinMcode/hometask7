namespace Extensions
{
    public static class Helper
    {
        public static bool IsOdd(this int number)
        {
            return number % 2 != 0;
        }

        public static bool IsEven(this int number)
        {
            return number % 2 == 0;
        }

        public static bool HasDigit(this string text)
        {
            if (text == null) return false;

            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] >= '0' && text[i] <= '9')
                    return true;
            }
            return false;
        }

        public static bool CheckPassword(this string password)
        {
            if (password == null || password.Length < 8)
                return false;

            bool hasUpper = false, hasLower = false, hasDigit = false;

            for (int i = 0; i < password.Length; i++)
            {
                char c = password[i];

                if (c >= 'A' && c <= 'Z')
                    hasUpper = true;
                else if (c >= 'a' && c <= 'z')
                    hasLower = true;
                else if (c >= '0' && c <= '9')
                    hasDigit = true;
            }

            return hasUpper && hasLower && hasDigit;
        }

        public static string Capitalize(this string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            string first = text[0].ToString().ToUpper();
            string rest = "";
            for (int i = 1; i < text.Length; i++)
                rest += char.ToLower(text[i]);

            return first + rest;
        }

        public static string CustomSubstring(this string text, int start, int length)
        {
            if (text == null) return null;
            if (start < 0 || start >= text.Length || length < 0) return "";

            string result = "";
            for (int i = start; i < start + length && i < text.Length; i++)
                result += text[i];

            return result;
        }

        public static bool CustomContains(this string text, string value)
        {
            if (text == null || value == null) return false;

            string t1 = text.ToLower();
            string t2 = value.ToLower();

            for (int i = 0; i <= t1.Length - t2.Length; i++)
            {
                bool found = true;
                for (int j = 0; j < t2.Length; j++)
                {
                    if (t1[i + j] != t2[j])
                    {
                        found = false;
                        break;
                    }
                }
                if (found)
                    return true;
            }
            return false;
        }
    }
}
