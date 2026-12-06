using Tyuiu.ReneDS.Sprint6.Task0.V20.Lib;

namespace Tyuiu.ReneDS.Sprint6.Task0.V20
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
                textBoxResults_RDS.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBoxVarX_RDS.Text)));
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxVarX_RDS_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != 8))
            {
                e.Handled = true;
            }
        }

        private void ButtonHelp_RDS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 0 выполнил студент группы АСОиУБ-26-1 Ренье Дмитрий Сергеевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void labelResults_RDS_Click(object sender, EventArgs e)
        {

        }
    }
}
