using Tyuiu.ReneDS.Sprint6.Task5.V29.Lib;
using System.Windows.Forms.DataVisualization.Charting;
namespace Tyuiu.ReneDS.Sprint6.Task5.V29
{
    public partial class FormMain : Form
    {

        private string inputFilePath = "";
        private readonly Series seriesValues_RDS = new Series("Значения");
        public FormMain()
        {
            InitializeComponent();

            dataGridViewResult_RDS.Columns["columnValue_RDS"]
                .DefaultCellStyle.Format = "0.###";

            Chart chartValues_RDS = new Chart();
            chartValues_RDS.Name = "chartValues_RDS";
            chartValues_RDS.Dock = DockStyle.Fill;

            ChartArea chartArea = new ChartArea("Values");
            chartArea.AxisX.Title = "Номер";
            chartArea.AxisX.Interval = 1;
            chartArea.AxisY.Title = "Значение";
            chartArea.AxisY.Minimum = 0;
            chartValues_RDS.ChartAreas.Add(chartArea);

            seriesValues_RDS.ChartArea = chartArea.Name;
            seriesValues_RDS.ChartType = SeriesChartType.Column;
            seriesValues_RDS.Color = Color.Green;

            chartValues_RDS.Series.Add(seriesValues_RDS);
            panelGraph_RDS.Controls.Add(chartValues_RDS);
        }

        private void ButtonOpenFile_RDS_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog_RDS = new OpenFileDialog())
            {
                openFileDialog_RDS.Title = "Выбери файл с числами";
                openFileDialog_RDS.Filter = "Текстовые файлы (*.txt)|*.txt";

                if (openFileDialog_RDS.ShowDialog(this) == DialogResult.OK)
                {
                    inputFilePath = openFileDialog_RDS.FileName;

                    dataGridViewResult_RDS.Rows.Clear();
                    seriesValues_RDS.Points.Clear();
                }
            }
        }

        private void ButtonDone_RDS_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(inputFilePath))
            {
                MessageBox.Show("Сначала нажми «Открыть файл» и выбери файл с числами.",
                    "Файл", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataService ds = new DataService();
            try
            {
                double[] values = ds.LoadFromDataFile(inputFilePath);

                dataGridViewResult_RDS.Rows.Clear();
                seriesValues_RDS.Points.Clear();

                for (int i = 0; i < values.Length; i++)
                {
                    int number = i + 1;

                    dataGridViewResult_RDS.Rows.Add(number, values[i]);
                    seriesValues_RDS.Points.AddXY(number, values[i]);
                }

                if (values.Length == 0)
                {
                    MessageBox.Show("В файле нет чисел, больших или равных 10.",
                        "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex) when (ex is IOException ||
                                       ex is UnauthorizedAccessException ||
                                       ex is FormatException)
            {
                MessageBox.Show("Не удалось прочитать файл.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonHelp_RDS_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Спринт 6. Таск 5. Вариант 29.\n" +
                "Выполнил студент группы АСОиУБ-26-1 Ренье Дмитрий Сергеевич.",
                "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
