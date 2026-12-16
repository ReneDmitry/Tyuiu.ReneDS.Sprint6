using System.IO;
using Tyuiu.ReneDS.Sprint6.Task6.V23.Lib;

namespace Tyuiu.ReneDS.Sprint6.Task6.V23.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetWordsWithS()
        {
            DataService ds = new DataService();

            string text = "ainUD iKDOjtfsPmw LTJkHL\n" +
                          "JnYbSEpE vuNQbjP SZSxXxQbANuka\n" +
                          "xRh EzAqSCaJNt";

            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(path, text);

                string res = ds.CollectTextFromFile("s", path);
                string wait = "iKDOjtfsPmw JnYbSEpE SZSxXxQbANuka EzAqSCaJNt";

                Assert.AreEqual(wait, res);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
