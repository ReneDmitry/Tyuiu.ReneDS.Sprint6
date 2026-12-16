namespace Tyuiu.ReneDS.Sprint6.Task5.V29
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
            groupBoxCondition_RDS = new GroupBox();
            labelCondition_RDS = new Label();
            ButtonDone_RDS = new Button();
            ButtonOpenFile_RDS = new Button();
            ButtonHelp_RDS = new Button();
            groupBoxOutput_RDS = new GroupBox();
            dataGridViewResult_RDS = new DataGridView();
            columnNumber_RDS = new DataGridViewTextBoxColumn();
            columnValue_RDS = new DataGridViewTextBoxColumn();
            panelGraph_RDS = new Panel();
            groupBoxCondition_RDS.SuspendLayout();
            groupBoxOutput_RDS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_RDS).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCondition_RDS
            // 
            groupBoxCondition_RDS.Controls.Add(labelCondition_RDS);
            groupBoxCondition_RDS.Location = new Point(12, 12);
            groupBoxCondition_RDS.Name = "groupBoxCondition_RDS";
            groupBoxCondition_RDS.Size = new Size(956, 103);
            groupBoxCondition_RDS.TabIndex = 0;
            groupBoxCondition_RDS.TabStop = false;
            groupBoxCondition_RDS.Text = "Условие";
            // 
            // labelCondition_RDS
            // 
            labelCondition_RDS.AutoSize = true;
            labelCondition_RDS.Location = new Point(0, 27);
            labelCondition_RDS.Name = "labelCondition_RDS";
            labelCondition_RDS.Size = new Size(948, 50);
            labelCondition_RDS.TabIndex = 0;
            labelCondition_RDS.Text = "Прочитать числа из файла и вывести значения ≥ 10 в таблицу. Округлить значения до трёх знаков после запятой.\r\nПостроить столбчатую диаграмму по этим значениям.";
            // 
            // ButtonDone_RDS
            // 
            ButtonDone_RDS.BackColor = Color.ForestGreen;
            ButtonDone_RDS.Location = new Point(984, 25);
            ButtonDone_RDS.Name = "ButtonDone_RDS";
            ButtonDone_RDS.Size = new Size(154, 90);
            ButtonDone_RDS.TabIndex = 1;
            ButtonDone_RDS.Text = "Выполнить";
            ButtonDone_RDS.UseVisualStyleBackColor = false;
            ButtonDone_RDS.Click += ButtonDone_RDS_Click;
            // 
            // ButtonOpenFile_RDS
            // 
            ButtonOpenFile_RDS.BackColor = SystemColors.MenuHighlight;
            ButtonOpenFile_RDS.Location = new Point(1144, 25);
            ButtonOpenFile_RDS.Name = "ButtonOpenFile_RDS";
            ButtonOpenFile_RDS.Size = new Size(155, 90);
            ButtonOpenFile_RDS.TabIndex = 2;
            ButtonOpenFile_RDS.Text = "Открыть файл";
            ButtonOpenFile_RDS.UseVisualStyleBackColor = false;
            ButtonOpenFile_RDS.Click += ButtonOpenFile_RDS_Click;
            // 
            // ButtonHelp_RDS
            // 
            ButtonHelp_RDS.BackColor = SystemColors.HotTrack;
            ButtonHelp_RDS.Location = new Point(1573, 25);
            ButtonHelp_RDS.Name = "ButtonHelp_RDS";
            ButtonHelp_RDS.Size = new Size(149, 90);
            ButtonHelp_RDS.TabIndex = 3;
            ButtonHelp_RDS.Text = "Справка";
            ButtonHelp_RDS.UseVisualStyleBackColor = false;
            ButtonHelp_RDS.Click += ButtonHelp_RDS_Click;
            // 
            // groupBoxOutput_RDS
            // 
            groupBoxOutput_RDS.Controls.Add(dataGridViewResult_RDS);
            groupBoxOutput_RDS.Location = new Point(12, 131);
            groupBoxOutput_RDS.Name = "groupBoxOutput_RDS";
            groupBoxOutput_RDS.Size = new Size(237, 643);
            groupBoxOutput_RDS.TabIndex = 4;
            groupBoxOutput_RDS.TabStop = false;
            groupBoxOutput_RDS.Text = "Вывод данных:";
            // 
            // dataGridViewResult_RDS
            // 
            dataGridViewResult_RDS.AllowUserToAddRows = false;
            dataGridViewResult_RDS.AllowUserToDeleteRows = false;
            dataGridViewResult_RDS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResult_RDS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_RDS.Columns.AddRange(new DataGridViewColumn[] { columnNumber_RDS, columnValue_RDS });
            dataGridViewResult_RDS.Location = new Point(0, 30);
            dataGridViewResult_RDS.Name = "dataGridViewResult_RDS";
            dataGridViewResult_RDS.ReadOnly = true;
            dataGridViewResult_RDS.RowHeadersVisible = false;
            dataGridViewResult_RDS.RowHeadersWidth = 62;
            dataGridViewResult_RDS.Size = new Size(231, 607);
            dataGridViewResult_RDS.TabIndex = 5;
            // 
            // columnNumber_RDS
            // 
            columnNumber_RDS.HeaderText = "№";
            columnNumber_RDS.MinimumWidth = 8;
            columnNumber_RDS.Name = "columnNumber_RDS";
            columnNumber_RDS.ReadOnly = true;
            // 
            // columnValue_RDS
            // 
            columnValue_RDS.HeaderText = "Значение";
            columnValue_RDS.MinimumWidth = 8;
            columnValue_RDS.Name = "columnValue_RDS";
            columnValue_RDS.ReadOnly = true;
            // 
            // panelGraph_RDS
            // 
            panelGraph_RDS.Location = new Point(269, 131);
            panelGraph_RDS.Name = "panelGraph_RDS";
            panelGraph_RDS.Size = new Size(1166, 637);
            panelGraph_RDS.TabIndex = 5;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1734, 786);
            Controls.Add(panelGraph_RDS);
            Controls.Add(groupBoxOutput_RDS);
            Controls.Add(ButtonHelp_RDS);
            Controls.Add(ButtonOpenFile_RDS);
            Controls.Add(ButtonDone_RDS);
            Controls.Add(groupBoxCondition_RDS);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 5 | Вариант 29 | Ренье Д. С.";
            groupBoxCondition_RDS.ResumeLayout(false);
            groupBoxCondition_RDS.PerformLayout();
            groupBoxOutput_RDS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_RDS).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_RDS;
        private Label labelCondition_RDS;
        private Button ButtonDone_RDS;
        private Button ButtonOpenFile_RDS;
        private Button ButtonHelp_RDS;
        private GroupBox groupBoxOutput_RDS;
        private DataGridView dataGridViewResult_RDS;
        private DataGridViewTextBoxColumn columnNumber_RDS;
        private DataGridViewTextBoxColumn columnValue_RDS;
        private Panel panelGraph_RDS;
    }
}
