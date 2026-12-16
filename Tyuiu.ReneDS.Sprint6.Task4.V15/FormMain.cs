using System.Text;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.ReneDS.Sprint6.Task4.V15.Lib;

namespace Tyuiu.ReneDS.Sprint6.Task4.V15
{
    public partial class FormMain : Form
    {
        private readonly Series seriesFunction_RDS = new Series("F(x)");
        public FormMain()
        {
            InitializeComponent();

            Chart chartFunction_RDS = new Chart();
            chartFunction_RDS.Name = "chartFunction_RDS";
            chartFunction_RDS.Dock = DockStyle.Fill;

            ChartArea chartArea = new ChartArea("Function");
            chartArea.AxisX.Title = "X";
            chartArea.AxisX.Interval = 1;
            chartArea.AxisY.Title = "F(x)";
            chartFunction_RDS.ChartAreas.Add(chartArea);

            seriesFunction_RDS.ChartArea = chartArea.Name;
            seriesFunction_RDS.ChartType = SeriesChartType.Line;
            seriesFunction_RDS.MarkerStyle = MarkerStyle.Circle;
            seriesFunction_RDS.BorderWidth = 2;

            chartFunction_RDS.Series.Add(seriesFunction_RDS);
            chartFunction_RDS.Titles.Add("График функции F(x)");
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
                StringBuilder table = new StringBuilder();

                table.AppendLine("+------+----------+");
                table.AppendLine("|    X |     F(x) |");
                table.AppendLine("+------+----------+");

                seriesFunction_RDS.Points.Clear();

                for (int i = 0; i < values.Length; i++)
                {
                    int x = startStep + i;
                    double y = values[i];

                    table.AppendLine(String.Format("| {0,4} | {1,8:F2} |", x, y));
                    seriesFunction_RDS.Points.AddXY(x, y);
                }

                table.AppendLine("+------+----------+");
                textBoxResult_RDS.Text = table.ToString();
            }
            catch
            {
                MessageBox.Show(
                    "Введи целые границы от -5 до 5. Начало должно быть не больше конца.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonSave_RDS_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxResult_RDS.Text))
            {
                MessageBox.Show("Сначала нажми «Выполнить».", "Сохранение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string path = Path.Combine(AppContext.BaseDirectory, "OutPutFileTask4V15.txt");

            try
            {
                File.WriteAllText(path, textBoxResult_RDS.Text);

                MessageBox.Show("Файл сохранён:\n" + path, "Сохранение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Не удалось сохранить файл.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonHelp_RDS_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 4, вариант 15.\n" +
                "Выполнил студент группы АСОиУБ-26-1 Ренье Дмитрий Сергеевич.",
                "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
