using tyuiu.cources.programming.interfaces;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.ReneDS.Sprint6.Task1.V22.Lib
{
    public class DataService : ISprint6Task1V22
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            if (startValue > stopValue)
                throw new ArgumentException("Начало диапазона больше конца.");

            int length = checked((int)((long)stopValue - startValue + 1));
            double[] values = new double[length];

            for (int i = 0; i < values.Length; i++)
            {
                double x = startValue + i;
                double denominator = Math.Cos(x) + 1;

                if (denominator == 0)
                    values[i] = 0;
                else
                    values[i] = Math.Round(3 * x + 2 - (2 * x - x) / denominator, 2);
            }

            return values;
        }
    }
}
