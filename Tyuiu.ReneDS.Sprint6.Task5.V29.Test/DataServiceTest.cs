using Tyuiu.ReneDS.Sprint6.Task5.V29.Lib;

namespace Tyuiu.ReneDS.Sprint6.Task5.V29.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllLines(path, new[]
                {
                    "-17", "9,9999", "10", "12,3456", "35"
                });

                double[] res = ds.LoadFromDataFile(path);
                double[] wait = { 10, 12.346, 35 };

                CollectionAssert.AreEqual(wait, res);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
