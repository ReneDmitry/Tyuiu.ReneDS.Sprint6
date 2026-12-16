using tyuiu.cources.programming.interfaces;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.ReneDS.Sprint6.Task7.V22.Lib
{
    public class DataService : ISprint6Task7V22
    {
        public int[,] GetMatrix(string path)
        {
            return GetMatrix(LoadFromFile(path));

        }
        public int[,] GetMatrix(int[,] matrix)
        {
            int[,] result = (int[,])matrix.Clone();
            int xCol = 5;

            for (int r = 0; r < result.GetLength(0); r++)
            {
                if (result[r, xCol] > 0 && result[r, xCol] % 2 == 0)
                    result[r, xCol] = 111;
            }

            return result;
        }

        public int[,] LoadFromFile(string path)
        {
            string[] lines = Array.FindAll(File.ReadAllLines(path),
                line => !string.IsNullOrWhiteSpace(line));

            if (lines.Length == 0)
                throw new FormatException("Файл пуст.");

            int columns = lines[0].Split(';').Length;
            if (columns < 6)
                throw new FormatException("В матрице должно быть минимум шесть столбцов.");

            int[,] matrix = new int[lines.Length, columns];

            for (int r = 0; r < lines.Length; r++)
            {
                string[] values = lines[r].Split(';');
                if (values.Length != columns)
                    throw new FormatException($"Неверное число столбцов в строке {r + 1}.");

                for (int c = 0; c < columns; c++)
                    matrix[r, c] = int.Parse(values[c]);
            }

            return matrix;
        }

        public void SaveToFile(string path, int[,] matrix)
        {
            using StreamWriter writer = new StreamWriter(path);
            string[] values = new string[matrix.GetLength(1)];

            for (int r = 0; r < matrix.GetLength(0); r++)
            {
                for (int c = 0; c < values.Length; c++)
                    values[c] = matrix[r, c].ToString();

                writer.WriteLine(string.Join(";", values));
            }
        }
    }
}
