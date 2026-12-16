using Tyuiu.ReneDS.Sprint6.Task6.V23.Lib;
namespace Tyuiu.ReneDS.Sprint6.Task6.V23
{
    public partial class FormMain : Form
    {

        private string inputFilePath = "";
        public FormMain()
        {
            InitializeComponent();

            ButtonDone_RDS.Enabled = false;
            Shown += ButtonHelp_RDS_Click;
        }

        private void ButtonOpenFile_RDS_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_RDS.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                inputFilePath = openFileDialogTask_RDS.FileName;
                textBoxIn_RDS.Text = File.ReadAllText(openFileDialogTask_RDS.FileName);
                textBoxOut_RDS.Clear();
                ButtonDone_RDS.Enabled = true;
            }
            catch (Exception ex) when (ex is IOException ||
                                       ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, "Не удалось открыть файл.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    

        private void ButtonDone_RDS_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            textBoxOut_RDS.Text = ds.CollectTextFromFile("s", inputFilePath);
        }

        private void ButtonHelp_RDS_Click(object sender, EventArgs e)
        {
            using (FormAbout formAbout_RDS = new FormAbout())
            {
                formAbout_RDS.ShowDialog(this);
            }
        }
    }
}
