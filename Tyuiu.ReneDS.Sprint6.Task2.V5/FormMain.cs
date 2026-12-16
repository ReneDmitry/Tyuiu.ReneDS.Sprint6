using System.Windows.Forms.DataVisualization.Charting;

using Tyuiu.ReneDS.Sprint6.Task2.V5.Lib;

namespace Tyuiu.ReneDS.Sprint6.Task2.V5
{
    public partial class FormMain : Form
    {
        private readonly Series seriesFunction_RDS = new Series("F(x)");

        public FormMain()
        {
            InitializeComponent();

            
            dataGridViewResult_RDS.Columns["columnFunction_RDS"]
                .DefaultCellStyle.Format = "F2";

           
            dataGridViewResult_RDS.Columns["columnFunction_RDS"]
                .DefaultCellStyle.Format = "F2";

            Chart chartFunction_RDS = new Chart();
            chartFunction_RDS.Name = "chartFunction_RDS";
            chartFunction_RDS.Dock = DockStyle.Fill;

            ChartArea chartArea = new ChartArea("Function");
            chartArea.AxisX.Title = "x";
            chartArea.AxisX.Interval = 1;
            chartArea.AxisY.Title = "F(x)";
            chartArea.AxisY.IsStartedFromZero = false;

            chartFunction_RDS.ChartAreas.Add(chartArea);

            seriesFunction_RDS.ChartArea = chartArea.Name;
            seriesFunction_RDS.ChartType = SeriesChartType.Line;
            seriesFunction_RDS.MarkerStyle = MarkerStyle.Circle;
            seriesFunction_RDS.BorderWidth = 2;

            chartFunction_RDS.Series.Add(seriesFunction_RDS);
            panelGraph_RDS.Controls.Add(chartFunction_RDS);

        }

        private void ButtonDone_RDS_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_RDS.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_RDS.Text);

                if (startStep < -5 || stopStep > 5 || startStep > stopStep)
                {
                    throw new ArgumentException();
                }

                double[] values = ds.GetMassFunction(startStep, stopStep);

                dataGridViewResult_RDS.Rows.Clear();
                seriesFunction_RDS.Points.Clear();

                for (int i = 0; i < values.Length; i++)
                {
                    int x = startStep + i;
                    double y = values[i];

                    dataGridViewResult_RDS.Rows.Add(x, y);
                    seriesFunction_RDS.Points.AddXY(x, y);
                }
            }
            catch
            {
                MessageBox.Show(
                    "Введи целые границы от -5 до 5. Начало должно быть не больше конца.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonHelp_RDS_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Спринт 6. Вариант 5.\n" +
                "Выполнил студент группы АСОиУБ-26-1 Ренье Дмитрий Сергеевич.",
                "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
