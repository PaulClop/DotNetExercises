using System.Text.RegularExpressions;

namespace StringsAndRegexs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ex. 3
            //Console.WriteLine(MixToStrings("good one", "111"));
            //Ex.4
            Console.WriteLine(AlmostOnlyLetters("She is nice."));
            Console.WriteLine(AlmostOnlyLetters("true 222."));
        }

        static string MixToStrings(string str1, string str2)
        {
            string result = "";
            int minLength = Math.Min(str1.Length, str2.Length);

            for (int i = 0; i < minLength; i++)
            {
                result += str1[i];
                result += str2[i];
            }

            if (str1.Length > minLength)
                result += str1.Substring(minLength);
            else if (str2.Length > minLength)
                result += str2.Substring(minLength);

            return result;
        }
        static bool AlmostOnlyLetters(string input)
        {
            return Regex.IsMatch(input, @"^[a-zA-z ]+\.$");
        }
    }
}
