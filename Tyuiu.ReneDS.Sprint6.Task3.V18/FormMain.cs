using Tyuiu.ReneDS.Sprint6.Task3.V18.Lib;

namespace Tyuiu.ReneDS.Sprint6.Task3.V18
{
    public partial class FormMain : Form
    {
        private readonly int[,] matrix =
       {
            { -19, -19,  1, 18,   7 },
            {   5,   3, -4, -6, -12 },
            { -15,   6,  2,  2, -14 },
            {  -9, -10, 15, -5,  -6 },
            { -13, -15, -9,  7,   1 }
        };
        public FormMain()
        {
            InitializeComponent();
            dataGridViewMatrix_RDS.ColumnCount = matrix.GetLength(1);
            dataGridViewMatrix_RDS.RowCount = matrix.GetLength(0);

            for (int j = 0; j < dataGridViewMatrix_RDS.ColumnCount; j++)
            {
                dataGridViewMatrix_RDS.Columns[j].Name = $"columnMatrix{j + 1}_RDS";
                dataGridViewMatrix_RDS.Columns[j].Width = 45;
            }

            ShowMatrix(matrix);
        }

        private void ShowMatrix(int[,] values)
        {
            for (int i = 0; i < values.GetLength(0); i++)
            {
                for (int j = 0; j < values.GetLength(1); j++)
                {
                    dataGridViewMatrix_RDS.Rows[i].Cells[j].Value = values[i, j];
                }
            }
        }

        private void ButtonDone_RDS_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            int[,] result = ds.Calculate(matrix);

            ShowMatrix(result);

            int replaced = 0;
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                if (matrix[3, j] != result[3, j])
                {
                    replaced++;
                }
            }

            textBoxResult_RDS.Text = replaced.ToString();
        }

        private void ButtonHelp_RDS_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Спринт 6. Таск 3. Вариант 18.\n" +
                "Выполнил студент группы АСОиУБ-26-1 Ренье Дмитрий Сергеевич.",
                "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        
    }
}
