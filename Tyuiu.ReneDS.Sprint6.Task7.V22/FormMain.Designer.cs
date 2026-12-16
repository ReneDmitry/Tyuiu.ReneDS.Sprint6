namespace Tyuiu.ReneDS.Sprint6.Task7.V22
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            ButtonOpenFile_RDS = new Button();
            ButtonDone_RDS = new Button();
            ButtonSave_RDS = new Button();
            groupBoxCondition_RDS = new GroupBox();
            labelCondition_RDS = new Label();
            groupBoxInput_RDS = new GroupBox();
            ButtonHelp_RDS = new Button();
            dataGridViewIn_RDS = new DataGridView();
            groupBoxOutput_RDS = new GroupBox();
            dataGridViewOut_RDS = new DataGridView();
            openFileDialogTask_RDS = new OpenFileDialog();
            saveFileDialogMatrix_RDS = new SaveFileDialog();
            toolTipButton_RDS = new ToolTip(components);
            groupBoxCondition_RDS.SuspendLayout();
            groupBoxInput_RDS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_RDS).BeginInit();
            groupBoxOutput_RDS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_RDS).BeginInit();
            SuspendLayout();
            // 
            // ButtonOpenFile_RDS
            // 
            ButtonOpenFile_RDS.BackColor = SystemColors.MenuHighlight;
            ButtonOpenFile_RDS.Location = new Point(12, 12);
            ButtonOpenFile_RDS.Name = "ButtonOpenFile_RDS";
            ButtonOpenFile_RDS.Size = new Size(147, 100);
            ButtonOpenFile_RDS.TabIndex = 0;
            ButtonOpenFile_RDS.Text = "Открыть файл";
            toolTipButton_RDS.SetToolTip(ButtonOpenFile_RDS, "Открыть CSV-файл и загрузить исходную матрицу.");
            ButtonOpenFile_RDS.UseVisualStyleBackColor = false;
            ButtonOpenFile_RDS.Click += ButtonOpenFile_RDS_Click;
            // 
            // ButtonDone_RDS
            // 
            ButtonDone_RDS.BackColor = Color.ForestGreen;
            ButtonDone_RDS.Location = new Point(165, 12);
            ButtonDone_RDS.Name = "ButtonDone_RDS";
            ButtonDone_RDS.Size = new Size(148, 100);
            ButtonDone_RDS.TabIndex = 1;
            ButtonDone_RDS.Text = "Выполнить";
            toolTipButton_RDS.SetToolTip(ButtonDone_RDS, "Заменить положительные чётные числа в шестом столбце на 111.");
            ButtonDone_RDS.UseVisualStyleBackColor = false;
            ButtonDone_RDS.Click += ButtonDone_RDS_Click;
            // 
            // ButtonSave_RDS
            // 
            ButtonSave_RDS.BackColor = SystemColors.HotTrack;
            ButtonSave_RDS.Location = new Point(319, 12);
            ButtonSave_RDS.Name = "ButtonSave_RDS";
            ButtonSave_RDS.Size = new Size(160, 100);
            ButtonSave_RDS.TabIndex = 2;
            ButtonSave_RDS.Text = "Сохранить файл";
            toolTipButton_RDS.SetToolTip(ButtonSave_RDS, "Сохранить обработанную матрицу в файл OutPutFileTask7.csv.");
            ButtonSave_RDS.UseVisualStyleBackColor = false;
            ButtonSave_RDS.Click += ButtonSave_RDS_Click;
            // 
            // groupBoxCondition_RDS
            // 
            groupBoxCondition_RDS.Controls.Add(labelCondition_RDS);
            groupBoxCondition_RDS.Location = new Point(13, 118);
            groupBoxCondition_RDS.Name = "groupBoxCondition_RDS";
            groupBoxCondition_RDS.Size = new Size(1457, 154);
            groupBoxCondition_RDS.TabIndex = 3;
            groupBoxCondition_RDS.TabStop = false;
            groupBoxCondition_RDS.Text = "Условие";
            // 
            // labelCondition_RDS
            // 
            labelCondition_RDS.AutoSize = true;
            labelCondition_RDS.Location = new Point(6, 27);
            labelCondition_RDS.Name = "labelCondition_RDS";
            labelCondition_RDS.Size = new Size(1224, 75);
            labelCondition_RDS.TabIndex = 0;
            labelCondition_RDS.Text = resources.GetString("labelCondition_RDS.Text");
            // 
            // groupBoxInput_RDS
            // 
            groupBoxInput_RDS.Controls.Add(dataGridViewIn_RDS);
            groupBoxInput_RDS.Location = new Point(19, 278);
            groupBoxInput_RDS.Name = "groupBoxInput_RDS";
            groupBoxInput_RDS.Size = new Size(792, 496);
            groupBoxInput_RDS.TabIndex = 4;
            groupBoxInput_RDS.TabStop = false;
            groupBoxInput_RDS.Text = "Ввод:";
            // 
            // ButtonHelp_RDS
            // 
            ButtonHelp_RDS.BackColor = SystemColors.Highlight;
            ButtonHelp_RDS.Location = new Point(1370, 12);
            ButtonHelp_RDS.Name = "ButtonHelp_RDS";
            ButtonHelp_RDS.Size = new Size(100, 100);
            ButtonHelp_RDS.TabIndex = 5;
            ButtonHelp_RDS.Text = "?";
            toolTipButton_RDS.SetToolTip(ButtonHelp_RDS, "Открыть сведения о программе.");
            ButtonHelp_RDS.UseVisualStyleBackColor = false;
            ButtonHelp_RDS.Click += ButtonHelp_RDS_Click;
            // 
            // dataGridViewIn_RDS
            // 
            dataGridViewIn_RDS.AllowUserToAddRows = false;
            dataGridViewIn_RDS.AllowUserToDeleteRows = false;
            dataGridViewIn_RDS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn_RDS.Dock = DockStyle.Fill;
            dataGridViewIn_RDS.Location = new Point(3, 27);
            dataGridViewIn_RDS.Name = "dataGridViewIn_RDS";
            dataGridViewIn_RDS.ReadOnly = true;
            dataGridViewIn_RDS.RowHeadersWidth = 62;
            dataGridViewIn_RDS.Size = new Size(786, 466);
            dataGridViewIn_RDS.TabIndex = 0;
            // 
            // groupBoxOutput_RDS
            // 
            groupBoxOutput_RDS.Controls.Add(dataGridViewOut_RDS);
            groupBoxOutput_RDS.Location = new Point(817, 278);
            groupBoxOutput_RDS.Name = "groupBoxOutput_RDS";
            groupBoxOutput_RDS.Size = new Size(653, 496);
            groupBoxOutput_RDS.TabIndex = 6;
            groupBoxOutput_RDS.TabStop = false;
            groupBoxOutput_RDS.Text = "Вывод:";
            // 
            // dataGridViewOut_RDS
            // 
            dataGridViewOut_RDS.AllowUserToAddRows = false;
            dataGridViewOut_RDS.AllowUserToDeleteRows = false;
            dataGridViewOut_RDS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut_RDS.Dock = DockStyle.Fill;
            dataGridViewOut_RDS.Location = new Point(3, 27);
            dataGridViewOut_RDS.Name = "dataGridViewOut_RDS";
            dataGridViewOut_RDS.ReadOnly = true;
            dataGridViewOut_RDS.RowHeadersWidth = 62;
            dataGridViewOut_RDS.Size = new Size(647, 466);
            dataGridViewOut_RDS.TabIndex = 0;
            // 
            // openFileDialogTask_RDS
            // 
            openFileDialogTask_RDS.FileName = "openFileDialog1";
            // 
            // toolTipButton_RDS
            // 
            toolTipButton_RDS.IsBalloon = true;
            toolTipButton_RDS.ToolTipIcon = ToolTipIcon.Info;
            toolTipButton_RDS.ToolTipTitle = "Подсказка";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1482, 786);
            Controls.Add(groupBoxOutput_RDS);
            Controls.Add(ButtonHelp_RDS);
            Controls.Add(groupBoxInput_RDS);
            Controls.Add(groupBoxCondition_RDS);
            Controls.Add(ButtonSave_RDS);
            Controls.Add(ButtonDone_RDS);
            Controls.Add(ButtonOpenFile_RDS);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 7 | Вариант 22 | Ренье Д. С.";
            groupBoxCondition_RDS.ResumeLayout(false);
            groupBoxCondition_RDS.PerformLayout();
            groupBoxInput_RDS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_RDS).EndInit();
            groupBoxOutput_RDS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_RDS).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button ButtonOpenFile_RDS;
        private Button ButtonDone_RDS;
        private Button ButtonSave_RDS;
        private GroupBox groupBoxCondition_RDS;
        private Label labelCondition_RDS;
        private GroupBox groupBoxInput_RDS;
        private Button ButtonHelp_RDS;
        private DataGridView dataGridViewIn_RDS;
        private GroupBox groupBoxOutput_RDS;
        private DataGridView dataGridViewOut_RDS;
        private OpenFileDialog openFileDialogTask_RDS;
        private SaveFileDialog saveFileDialogMatrix_RDS;
        private ToolTip toolTipButton_RDS;
    }
}
