using Tyuiu.ReneDS.Sprint6.Task4.V15.Lib;

namespace Tyuiu.ReneDS.Sprint6.Task4.V15.Test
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
                3.30, -12.37, -14.02, -5.57, 0.65, 0.00,
                -0.65, 5.57, 14.02, 12.37, -3.30
            };

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
