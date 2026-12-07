using Tyuiu.ReneDS.Sprint6.Task1.V22.Lib;

namespace Tyuiu.ReneDS.Sprint6.Task1.V22
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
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
                    MessageBox.Show("Укажи диапозон от -5 до 5. Начало должно быть не больше конца.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double[] valueArray = ds.GetMassFunction(startStep, stopStep);
                string strLine;

                textBoxResults_RDS.Text = "";
                textBoxResults_RDS.AppendText("+------+----------+" + Environment.NewLine);
                textBoxResults_RDS.AppendText("|    X |     f(x) |" + Environment.NewLine);
                textBoxResults_RDS.AppendText("+------+----------+" + Environment.NewLine);

                for (int i = 0; i < valueArray.Length; i++)
                {
                    strLine = String.Format("| {0,4:d} | {1,8:f2} |", startStep, valueArray[i]);
                    textBoxResults_RDS.AppendText(strLine + Environment.NewLine);
                    startStep++;
                }

                textBoxResults_RDS.AppendText("+------+----------+" + Environment.NewLine);

            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxStartStep_RDS_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != 8) && (e.KeyChar != '-'))
            {
                e.Handled = true;
            }
        }

        private void textBoxStopStep_RDS_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != 8) && (e.KeyChar != '-'))
            {
                e.Handled = true;
            }
        }

        private void ButtonHelp_RDS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнил студент группы АСОиУБ-26-1 Ренье Дмитрий Сергеевич",
                "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void groupBoxInput_RDS_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void labelResult_RDS_Click(object sender, EventArgs e)
        {

        }
    }
}
