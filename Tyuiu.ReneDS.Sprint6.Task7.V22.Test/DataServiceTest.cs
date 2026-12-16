using Tyuiu.ReneDS.Sprint6.Task7.V22.Lib;

namespace Tyuiu.ReneDS.Sprint6.Task7.V22.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            int[,] matrix =
            {
                { 2, 4, 6, 8, 12,  10, 14 },
                { 2, 4, 6, 8, 12, -14, 14 },
                { 2, 4, 6, 8, 12,   0, 14 },
                { 2, 4, 6, 8, 12,  13, 14 }
            };

            int[,] wait =
            {
                { 2, 4, 6, 8, 12, 111, 14 },
                { 2, 4, 6, 8, 12, -14, 14 },
                { 2, 4, 6, 8, 12,   0, 14 },
                { 2, 4, 6, 8, 12,  13, 14 }
            };

            int[,] res = ds.GetMatrix(matrix);

            Assert.AreEqual(wait.GetLength(0), res.GetLength(0));
            Assert.AreEqual(wait.GetLength(1), res.GetLength(1));

            for (int i = 0; i < wait.GetLength(0); i++)
            {
                for (int j = 0; j < wait.GetLength(1); j++)
                {
                    Assert.AreEqual(wait[i, j], res[i, j], $"Ячейка [{i}, {j}]");
                }
            }

            Assert.AreEqual(10, matrix[0, 5]);
        }
    }
}
