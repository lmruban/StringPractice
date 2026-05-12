namespace StringLibrary
{
    public class StringClass
    {
        // 1 способ: Replace
        public string ReplaceMethod(string text)
        {
            return text.Replace("роза", "проза");
        }

        // 2 способ: циклы
        public string LoopMethod(string text)
        {
            string result = "";

            for (int i = 0; i < text.Length; i++)
            {
                if (i <= text.Length - 4 &&
                    text[i] == 'р' &&
                    text[i + 1] == 'о' &&
                    text[i + 2] == 'з' &&
                    text[i + 3] == 'а')
                {
                    result += "проза";
                    i += 3;
                }
                else
                {
                    result += text[i];
                }
            }

            return result;
        }
    }
}