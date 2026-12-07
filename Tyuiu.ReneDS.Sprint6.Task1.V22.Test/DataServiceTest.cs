using Tyuiu.ReneDS.Sprint6.Task1.V22.Lib;

namespace Tyuiu.ReneDS.Sprint6.Task1.V22.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            double[] res = ds.GetMassFunction(-5, 5);

            double[] wait =
            {
            -9.10, 1.55, 292.78, -0.57, -0.35, 2.00, 4.35, 4.57, -288.78, 2.45, 13.10
            };

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
