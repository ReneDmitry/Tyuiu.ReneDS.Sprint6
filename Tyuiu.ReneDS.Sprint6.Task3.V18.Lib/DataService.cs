using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.ReneDS.Sprint6.Task3.V18.Lib
{
    public class DataService : ISprint6Task3V18
    {
        public int[,] Calculate(int[,] matrix)
        {
            int[,] result = (int[,])matrix.Clone();

            for (int j = 0; j < result.GetLength(1); j++)
            {
                if (result[3, j] % 2 == 0)
                {
                    result[3, j] = 0;
                }
            }

            return result;
        }
    }
}
