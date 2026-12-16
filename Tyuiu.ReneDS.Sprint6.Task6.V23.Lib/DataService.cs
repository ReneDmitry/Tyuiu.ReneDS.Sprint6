using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint6;
using static System.Net.Mime.MediaTypeNames;

namespace Tyuiu.ReneDS.Sprint6.Task6.V23.Lib
{
    public class DataService : ISprint6Task6V23
    {
        public string CollectTextFromFile(string path)
        {
            return CollectTextFromFile("s", path);
        }
        public string CollectTextFromFile(string str, string path)
        {
            string resStr = "";

            using (StreamReader reader = new StreamReader(path))
            {
                string? line;

                while ((line = reader.ReadLine()) != null)
                {
                    foreach (Match match in Regex.Matches(line, @"\p{L}+"))
                    {
                        string word = match.Value;

                        if (word.Contains(str, StringComparison.OrdinalIgnoreCase))
                        {
                            resStr = resStr + " " + word;
                        }
                    }
                }
            }

            return resStr.TrimStart();
        }
    }
}
