using tyuiu.cources.programming.interfaces;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.ReneDS.Sprint6.Task2.V5.Lib
{
    public class DataService : ISprint6Task2V5
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int length = checked(stopValue - startValue + 1);
            double[] values = new double[length];

            for (int i = 0; i < values.Length; i++)
            {
                int x = startValue + i;
                double denominator = Math.Cos(x) - 2.0 * x;

                if (denominator == 0)
                {
                    values[i] = 0;
                }
                else
                {
                    double y = (2.0 * x - 3) / denominator + 5.0 * x - 6;
                    values[i] = Math.Round(y, 2);
                }
            }

            return values;
        }
    }
}
