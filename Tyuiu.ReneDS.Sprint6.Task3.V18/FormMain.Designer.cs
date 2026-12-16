namespace Tyuiu.ReneDS.Sprint6.Task3.V18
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
            dataGridViewMatrix_RDS = new DataGridView();
            labelCondition_RDS = new Label();
            groupBoxOutput_RDS = new GroupBox();
            textBoxResult_RDS = new TextBox();
            labelResult_RDS = new Label();
            ButtonDone_RDS = new Button();
            ButtonHelp_RDS = new Button();
            groupBoxCondition_RDS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_RDS).BeginInit();
            groupBoxOutput_RDS.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCondition_RDS
            // 
            groupBoxCondition_RDS.Controls.Add(dataGridViewMatrix_RDS);
            groupBoxCondition_RDS.Controls.Add(labelCondition_RDS);
            groupBoxCondition_RDS.Location = new Point(12, 12);
            groupBoxCondition_RDS.Name = "groupBoxCondition_RDS";
            groupBoxCondition_RDS.Size = new Size(849, 426);
            groupBoxCondition_RDS.TabIndex = 0;
            groupBoxCondition_RDS.TabStop = false;
            groupBoxCondition_RDS.Text = "Условие";
            // 
            // dataGridViewMatrix_RDS
            // 
            dataGridViewMatrix_RDS.AllowUserToAddRows = false;
            dataGridViewMatrix_RDS.AllowUserToDeleteRows = false;
            dataGridViewMatrix_RDS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatrix_RDS.ColumnHeadersVisible = false;
            dataGridViewMatrix_RDS.Location = new Point(470, 30);
            dataGridViewMatrix_RDS.Name = "dataGridViewMatrix_RDS";
            dataGridViewMatrix_RDS.ReadOnly = true;
            dataGridViewMatrix_RDS.RowHeadersVisible = false;
            dataGridViewMatrix_RDS.RowHeadersWidth = 62;
            dataGridViewMatrix_RDS.Size = new Size(360, 370);
            dataGridViewMatrix_RDS.TabIndex = 1;
            // 
            // labelCondition_RDS
            // 
            labelCondition_RDS.AutoSize = true;
            labelCondition_RDS.Location = new Point(18, 27);
            labelCondition_RDS.Name = "labelCondition_RDS";
            labelCondition_RDS.Size = new Size(232, 225);
            labelCondition_RDS.TabIndex = 0;
            labelCondition_RDS.Text = "Дана матрица 5 на 5:\n-19  -19    1   18    7\n  5    3   -4   -6  -12\n-15    6    2    2  -14\n -9  -10   15   -5   -6\n-13  -15   -9    7    1\n\nЗаменить чётные значения\nв четвёртой строке на 0.";
            // 
            // groupBoxOutput_RDS
            // 
            groupBoxOutput_RDS.Controls.Add(textBoxResult_RDS);
            groupBoxOutput_RDS.Controls.Add(labelResult_RDS);
            groupBoxOutput_RDS.Location = new Point(867, 12);
            groupBoxOutput_RDS.Name = "groupBoxOutput_RDS";
            groupBoxOutput_RDS.Size = new Size(246, 113);
            groupBoxOutput_RDS.TabIndex = 1;
            groupBoxOutput_RDS.TabStop = false;
            groupBoxOutput_RDS.Text = "Вывод данных";
            // 
            // textBoxResult_RDS
            // 
            textBoxResult_RDS.Location = new Point(6, 58);
            textBoxResult_RDS.Name = "textBoxResult_RDS";
            textBoxResult_RDS.Size = new Size(150, 31);
            textBoxResult_RDS.TabIndex = 1;
            // 
            // labelResult_RDS
            // 
            labelResult_RDS.AutoSize = true;
            labelResult_RDS.Location = new Point(6, 30);
            labelResult_RDS.Name = "labelResult_RDS";
            labelResult_RDS.Size = new Size(93, 25);
            labelResult_RDS.TabIndex = 0;
            labelResult_RDS.Text = "Результат:";
            // 
            // ButtonDone_RDS
            // 
            ButtonDone_RDS.Location = new Point(959, 399);
            ButtonDone_RDS.Name = "ButtonDone_RDS";
            ButtonDone_RDS.Size = new Size(143, 39);
            ButtonDone_RDS.TabIndex = 2;
            ButtonDone_RDS.Text = "Выполнить";
            ButtonDone_RDS.UseVisualStyleBackColor = true;
            ButtonDone_RDS.Click += ButtonDone_RDS_Click;
            // 
            // ButtonHelp_RDS
            // 
            ButtonHelp_RDS.Location = new Point(885, 401);
            ButtonHelp_RDS.Name = "ButtonHelp_RDS";
            ButtonHelp_RDS.Size = new Size(36, 34);
            ButtonHelp_RDS.TabIndex = 3;
            ButtonHelp_RDS.Text = "?";
            ButtonHelp_RDS.UseVisualStyleBackColor = true;
            ButtonHelp_RDS.Click += ButtonHelp_RDS_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1125, 450);
            Controls.Add(ButtonHelp_RDS);
            Controls.Add(ButtonDone_RDS);
            Controls.Add(groupBoxOutput_RDS);
            Controls.Add(groupBoxCondition_RDS);
            Name = "FormMain";
            Text = "Form1";
            groupBoxCondition_RDS.ResumeLayout(false);
            groupBoxCondition_RDS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_RDS).EndInit();
            groupBoxOutput_RDS.ResumeLayout(false);
            groupBoxOutput_RDS.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_RDS;
        private DataGridView dataGridViewMatrix_RDS;
        private Label labelCondition_RDS;
        private GroupBox groupBoxOutput_RDS;
        private TextBox textBoxResult_RDS;
        private Label labelResult_RDS;
        private Button ButtonDone_RDS;
        private Button ButtonHelp_RDS;
    }
}
