using System.IO;
using Tyuiu.ReneDS.Sprint6.Task7.V22.Lib;

namespace Tyuiu.ReneDS.Sprint6.Task7.V22
{
    public partial class FormMain : Form
    {
        private readonly DataService ds = new DataService();
        private int[,]? inputMatrix;
        private int[,]? outputMatrix;

        public FormMain()
        {
            InitializeComponent();

            openFileDialogTask_RDS.Filter = "CSV-файлы (*.csv)|*.csv";
            openFileDialogTask_RDS.FileName = "";

            saveFileDialogMatrix_RDS.Filter = "CSV-файлы (*.csv)|*.csv";
            saveFileDialogMatrix_RDS.DefaultExt = "csv";
            saveFileDialogMatrix_RDS.AddExtension = true;

            ButtonDone_RDS.Enabled = false;
            ButtonSave_RDS.Enabled = false;
        }

        private void ButtonOpenFile_RDS_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_RDS.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                int[,] matrix = ds.LoadFromFile(openFileDialogTask_RDS.FileName);
                ShowMatrix(dataGridViewIn_RDS, matrix);

                inputMatrix = matrix;
                outputMatrix = null;
                dataGridViewOut_RDS.Rows.Clear();
                dataGridViewOut_RDS.Columns.Clear();

                ButtonDone_RDS.Enabled = true;
                ButtonSave_RDS.Enabled = false;
            }
            catch (Exception ex) when (ex is IOException ||
                                       ex is UnauthorizedAccessException ||
                                       ex is FormatException)
            {
                MessageBox.Show(this, ex.Message, "Ошибка чтения файла",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonDone_RDS_Click(object sender, EventArgs e)
        {
            if (inputMatrix == null)
            {
                return;
            }

            int[,] result = ds.GetMatrix(inputMatrix);
            ShowMatrix(dataGridViewOut_RDS, result);

            outputMatrix = result;
            ButtonSave_RDS.Enabled = true;
        }

        private void ButtonSave_RDS_Click(object sender, EventArgs e)
        {
            if (outputMatrix == null)
            {
                MessageBox.Show(this, "Сначала нажми «Выполнить».");
                return;
            }

            saveFileDialogMatrix_RDS.FileName = "OutPutFileTask7.csv";

            if (saveFileDialogMatrix_RDS.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                ds.SaveToFile(saveFileDialogMatrix_RDS.FileName, outputMatrix);
                MessageBox.Show(this, "Файл сохранён.");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Ошибка сохранения",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            try
            {
                ds.SaveToFile(saveFileDialogMatrix_RDS.FileName, outputMatrix);

                MessageBox.Show(this, "Файл сохранён.\n" + saveFileDialogMatrix_RDS.FileName,
                    "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException ||
                                       ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Ошибка сохранения",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonHelp_RDS_Click(object sender, EventArgs e)
        {
            MessageBox.Show(this,
                "Спринт 6. Таск 7. Вариант 22.\n" +
                "Выполнил студент группы АСОиУБ-26-1 Ренье Дмитрий Сергеевич.",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowMatrix(DataGridView grid, int[,] matrix)
        {
            grid.Rows.Clear();
            grid.ColumnCount = matrix.GetLength(1);
            grid.RowCount = matrix.GetLength(0);

            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                grid.Columns[j].Name = $"columnMatrix{j + 1}_RDS";
                grid.Columns[j].HeaderText = (j + 1).ToString();
                grid.Columns[j].Width = 45;
                grid.Columns[j].SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                grid.Rows[i].HeaderCell.Value = (i + 1).ToString();

                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    grid.Rows[i].Cells[j].Value = matrix[i, j];
                }
            }
        }
    }
}
