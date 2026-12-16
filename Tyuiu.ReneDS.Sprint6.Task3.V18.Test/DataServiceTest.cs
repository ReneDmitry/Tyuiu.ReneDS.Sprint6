using Tyuiu.ReneDS.Sprint6.Task3.V18.Lib;

namespace Tyuiu.ReneDS.Sprint6.Task3.V18.Test
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            int[,] matrix =
            {
                { -19, -19,  1, 18,   7 },
                {   5,   3, -4, -6, -12 },
                { -15,   6,  2,  2, -14 },
                {  -9, -10, 15, -5,  -6 },
                { -13, -15, -9,  7,   1 }
            };

            int[,] wait =
            {
                { -19, -19,  1, 18,   7 },
                {   5,   3, -4, -6, -12 },
                { -15,   6,  2,  2, -14 },
                {  -9,   0, 15, -5,   0 },
                { -13, -15, -9,  7,   1 }
            };

            int[,] res = ds.Calculate(matrix);

            for (int i = 0; i < wait.GetLength(0); i++)
            {
                for (int j = 0; j < wait.GetLength(1); j++)
                {
                    Assert.AreEqual(wait[i, j], res[i, j], $"Ячейка [{i}, {j}]");
                }
            }
        }
    }
}
