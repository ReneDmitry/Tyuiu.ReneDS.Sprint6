namespace Tyuiu.ReneDS.Sprint6.Task2.V5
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
            groupBoxInput_RDS = new GroupBox();
            textBoxStopStep_RDS = new TextBox();
            labelStopStep_RDS = new Label();
            textBoxStartStep_RDS = new TextBox();
            labelStartStep_RDS = new Label();
            ButtonHelp_RDS = new Button();
            ButtonDone_RDS = new Button();
            groupBoxOutput_RDS = new GroupBox();
            panelGraph_RDS = new Panel();
            dataGridViewResult_RDS = new DataGridView();
            columnX_RDS = new DataGridViewTextBoxColumn();
            columnFunction_RDS = new DataGridViewTextBoxColumn();
            labelResult_RDS = new Label();
            groupBoxCondition_RDS.SuspendLayout();
            groupBoxInput_RDS.SuspendLayout();
            groupBoxOutput_RDS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_RDS).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCondition_RDS
            // 
            groupBoxCondition_RDS.Controls.Add(labelCondition_RDS);
            groupBoxCondition_RDS.Location = new Point(12, 12);
            groupBoxCondition_RDS.Name = "groupBoxCondition_RDS";
            groupBoxCondition_RDS.Size = new Size(757, 394);
            groupBoxCondition_RDS.TabIndex = 0;
            groupBoxCondition_RDS.TabStop = false;
            groupBoxCondition_RDS.Text = "Условие";
            // 
            // labelCondition_RDS
            // 
            labelCondition_RDS.AutoSize = true;
            labelCondition_RDS.Location = new Point(6, 44);
            labelCondition_RDS.Name = "labelCondition_RDS";
            labelCondition_RDS.Size = new Size(562, 25);
            labelCondition_RDS.TabIndex = 0;
            labelCondition_RDS.Text = "Вычислить F(x) = (2x − 3) / (cos(x) − 2x) + 5x − 6 на [-5; 5] с шагом 1.";
            // 
            // groupBoxInput_RDS
            // 
            groupBoxInput_RDS.Controls.Add(textBoxStopStep_RDS);
            groupBoxInput_RDS.Controls.Add(labelStopStep_RDS);
            groupBoxInput_RDS.Controls.Add(textBoxStartStep_RDS);
            groupBoxInput_RDS.Controls.Add(labelStartStep_RDS);
            groupBoxInput_RDS.Location = new Point(18, 429);
            groupBoxInput_RDS.Name = "groupBoxInput_RDS";
            groupBoxInput_RDS.Size = new Size(375, 111);
            groupBoxInput_RDS.TabIndex = 1;
            groupBoxInput_RDS.TabStop = false;
            groupBoxInput_RDS.Text = "Ввод данных";
            // 
            // textBoxStopStep_RDS
            // 
            textBoxStopStep_RDS.Location = new Point(162, 55);
            textBoxStopStep_RDS.Name = "textBoxStopStep_RDS";
            textBoxStopStep_RDS.Size = new Size(150, 31);
            textBoxStopStep_RDS.TabIndex = 1;
            textBoxStopStep_RDS.Text = "5";
            // 
            // labelStopStep_RDS
            // 
            labelStopStep_RDS.AutoSize = true;
            labelStopStep_RDS.Location = new Point(162, 27);
            labelStopStep_RDS.Name = "labelStopStep_RDS";
            labelStopStep_RDS.Size = new Size(111, 25);
            labelStopStep_RDS.TabIndex = 1;
            labelStopStep_RDS.Text = "Конец шага:";
            // 
            // textBoxStartStep_RDS
            // 
            textBoxStartStep_RDS.Location = new Point(6, 55);
            textBoxStartStep_RDS.Name = "textBoxStartStep_RDS";
            textBoxStartStep_RDS.Size = new Size(150, 31);
            textBoxStartStep_RDS.TabIndex = 1;
            textBoxStartStep_RDS.Text = "-5";
            // 
            // labelStartStep_RDS
            // 
            labelStartStep_RDS.AutoSize = true;
            labelStartStep_RDS.Location = new Point(6, 27);
            labelStartStep_RDS.Name = "labelStartStep_RDS";
            labelStartStep_RDS.Size = new Size(105, 25);
            labelStartStep_RDS.TabIndex = 1;
            labelStartStep_RDS.Text = "Старт шага:";
            // 
            // ButtonHelp_RDS
            // 
            ButtonHelp_RDS.BackColor = SystemColors.Highlight;
            ButtonHelp_RDS.ForeColor = SystemColors.ControlText;
            ButtonHelp_RDS.Location = new Point(420, 443);
            ButtonHelp_RDS.Name = "ButtonHelp_RDS";
            ButtonHelp_RDS.Size = new Size(143, 97);
            ButtonHelp_RDS.TabIndex = 2;
            ButtonHelp_RDS.Text = "Справка";
            ButtonHelp_RDS.UseVisualStyleBackColor = false;
            ButtonHelp_RDS.Click += ButtonHelp_RDS_Click;
            // 
            // ButtonDone_RDS
            // 
            ButtonDone_RDS.BackColor = Color.Green;
            ButtonDone_RDS.Location = new Point(582, 443);
            ButtonDone_RDS.Name = "ButtonDone_RDS";
            ButtonDone_RDS.Size = new Size(187, 97);
            ButtonDone_RDS.TabIndex = 3;
            ButtonDone_RDS.Text = "Выполнить";
            ButtonDone_RDS.UseVisualStyleBackColor = false;
            ButtonDone_RDS.Click += ButtonDone_RDS_Click;
            // 
            // groupBoxOutput_RDS
            // 
            groupBoxOutput_RDS.Controls.Add(panelGraph_RDS);
            groupBoxOutput_RDS.Controls.Add(dataGridViewResult_RDS);
            groupBoxOutput_RDS.Controls.Add(labelResult_RDS);
            groupBoxOutput_RDS.Location = new Point(775, 12);
            groupBoxOutput_RDS.Name = "groupBoxOutput_RDS";
            groupBoxOutput_RDS.Size = new Size(670, 528);
            groupBoxOutput_RDS.TabIndex = 4;
            groupBoxOutput_RDS.TabStop = false;
            groupBoxOutput_RDS.Text = "Вывод данных";
            // 
            // panelGraph_RDS
            // 
            panelGraph_RDS.Location = new Point(234, 55);
            panelGraph_RDS.Name = "panelGraph_RDS";
            panelGraph_RDS.Size = new Size(430, 467);
            panelGraph_RDS.TabIndex = 2;
            // 
            // dataGridViewResult_RDS
            // 
            dataGridViewResult_RDS.AllowUserToAddRows = false;
            dataGridViewResult_RDS.AllowUserToDeleteRows = false;
            dataGridViewResult_RDS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResult_RDS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_RDS.Columns.AddRange(new DataGridViewColumn[] { columnX_RDS, columnFunction_RDS });
            dataGridViewResult_RDS.Location = new Point(6, 55);
            dataGridViewResult_RDS.Name = "dataGridViewResult_RDS";
            dataGridViewResult_RDS.ReadOnly = true;
            dataGridViewResult_RDS.RowHeadersVisible = false;
            dataGridViewResult_RDS.RowHeadersWidth = 62;
            dataGridViewResult_RDS.Size = new Size(222, 467);
            dataGridViewResult_RDS.TabIndex = 1;
            
            // 
            // columnX_RDS
            // 
            columnX_RDS.HeaderText = "X";
            columnX_RDS.MinimumWidth = 8;
            columnX_RDS.Name = "columnX_RDS";
            columnX_RDS.ReadOnly = true;
            // 
            // columnFunction_RDS
            // 
            columnFunction_RDS.HeaderText = "F(x)";
            columnFunction_RDS.MinimumWidth = 8;
            columnFunction_RDS.Name = "columnFunction_RDS";
            columnFunction_RDS.ReadOnly = true;
            // 
            // labelResult_RDS
            // 
            labelResult_RDS.AutoSize = true;
            labelResult_RDS.Location = new Point(6, 27);
            labelResult_RDS.Name = "labelResult_RDS";
            labelResult_RDS.Size = new Size(93, 25);
            labelResult_RDS.TabIndex = 0;
            labelResult_RDS.Text = "Результат:";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1457, 552);
            Controls.Add(groupBoxOutput_RDS);
            Controls.Add(ButtonDone_RDS);
            Controls.Add(ButtonHelp_RDS);
            Controls.Add(groupBoxInput_RDS);
            Controls.Add(groupBoxCondition_RDS);
            Name = "FormMain";
            Text = "Form1";
            groupBoxCondition_RDS.ResumeLayout(false);
            groupBoxCondition_RDS.PerformLayout();
            groupBoxInput_RDS.ResumeLayout(false);
            groupBoxInput_RDS.PerformLayout();
            groupBoxOutput_RDS.ResumeLayout(false);
            groupBoxOutput_RDS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_RDS).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_RDS;
        private Label labelCondition_RDS;
        private GroupBox groupBoxInput_RDS;
        private TextBox textBoxStartStep_RDS;
        private Label labelStartStep_RDS;
        private TextBox textBoxStopStep_RDS;
        private Label labelStopStep_RDS;
        private Button ButtonHelp_RDS;
        private Button ButtonDone_RDS;
        private GroupBox groupBoxOutput_RDS;
        private Label labelResult_RDS;
        private DataGridView dataGridViewResult_RDS;
        private Panel panelGraph_RDS;
        private DataGridViewTextBoxColumn columnX_RDS;
        private DataGridViewTextBoxColumn columnFunction_RDS;
    }
}
