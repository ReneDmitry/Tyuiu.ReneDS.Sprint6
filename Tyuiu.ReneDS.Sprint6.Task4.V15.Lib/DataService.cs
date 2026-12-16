using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.ReneDS.Sprint6.Task4.V15.Lib
{
    public class DataService : ISprint6Task4V15
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            if (startValue > stopValue)
            {
                throw new ArgumentException("Начало диапазона больше конца.");
            }

            int length = checked(stopValue - startValue + 1);
            double[] values = new double[length];
            double denominator = 3.0;

            for (int i = 0; i < values.Length; i++)
            {
                int x = startValue + i;

                if (denominator == 0)
                {
                    values[i] = 0;
                }
                else
                {
                    double y = Math.Sin(x) + 2.0 * x / denominator
                        - Math.Cos(x) * 4.0 * x;

                    values[i] = Math.Round(y, 2);
                }
            }

            return values;
        }
    }
}
