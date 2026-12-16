namespace Tyuiu.ReneDS.Sprint6.Task4.V15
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
            ButtonDone_RDS = new Button();
            ButtonSave_RDS = new Button();
            ButtonHelp_RDS = new Button();
            labelResult_RDS = new Label();
            textBoxResult_RDS = new TextBox();
            panelGraph_RDS = new Panel();
            groupBoxCondition_RDS.SuspendLayout();
            groupBoxInput_RDS.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCondition_RDS
            // 
            groupBoxCondition_RDS.Controls.Add(labelCondition_RDS);
            groupBoxCondition_RDS.Location = new Point(12, 12);
            groupBoxCondition_RDS.Name = "groupBoxCondition_RDS";
            groupBoxCondition_RDS.Size = new Size(705, 120);
            groupBoxCondition_RDS.TabIndex = 0;
            groupBoxCondition_RDS.TabStop = false;
            groupBoxCondition_RDS.Text = "Условие";
            // 
            // labelCondition_RDS
            // 
            labelCondition_RDS.AutoSize = true;
            labelCondition_RDS.Location = new Point(6, 27);
            labelCondition_RDS.Name = "labelCondition_RDS";
            labelCondition_RDS.Size = new Size(665, 75);
            labelCondition_RDS.TabIndex = 1;
            labelCondition_RDS.Text = "Протабулировать F(x) = sin(x) + 2x/3 − cos(x) · 4x на диапазоне [-5; 5] с шагом 1.\r\n Вывести таблицу, построить график и сохранить результат\r\nв файл OutPutFileTask4V15.txt.";
            // 
            // groupBoxInput_RDS
            // 
            groupBoxInput_RDS.Controls.Add(textBoxStopStep_RDS);
            groupBoxInput_RDS.Controls.Add(labelStopStep_RDS);
            groupBoxInput_RDS.Controls.Add(textBoxStartStep_RDS);
            groupBoxInput_RDS.Controls.Add(labelStartStep_RDS);
            groupBoxInput_RDS.Location = new Point(723, 12);
            groupBoxInput_RDS.Name = "groupBoxInput_RDS";
            groupBoxInput_RDS.Size = new Size(394, 120);
            groupBoxInput_RDS.TabIndex = 1;
            groupBoxInput_RDS.TabStop = false;
            groupBoxInput_RDS.Text = "Ввод данных";
            // 
            // textBoxStopStep_RDS
            // 
            textBoxStopStep_RDS.Location = new Point(192, 55);
            textBoxStopStep_RDS.Name = "textBoxStopStep_RDS";
            textBoxStopStep_RDS.Size = new Size(184, 31);
            textBoxStopStep_RDS.TabIndex = 3;
            textBoxStopStep_RDS.Text = "5";
            // 
            // labelStopStep_RDS
            // 
            labelStopStep_RDS.AutoSize = true;
            labelStopStep_RDS.Location = new Point(192, 27);
            labelStopStep_RDS.Name = "labelStopStep_RDS";
            labelStopStep_RDS.Size = new Size(111, 25);
            labelStopStep_RDS.TabIndex = 2;
            labelStopStep_RDS.Text = "Конец шага:";
            // 
            // textBoxStartStep_RDS
            // 
            textBoxStartStep_RDS.Location = new Point(6, 55);
            textBoxStartStep_RDS.Name = "textBoxStartStep_RDS";
            textBoxStartStep_RDS.Size = new Size(180, 31);
            textBoxStartStep_RDS.TabIndex = 1;
            textBoxStartStep_RDS.Text = "-5";
            // 
            // labelStartStep_RDS
            // 
            labelStartStep_RDS.AutoSize = true;
            labelStartStep_RDS.Location = new Point(6, 27);
            labelStartStep_RDS.Name = "labelStartStep_RDS";
            labelStartStep_RDS.Size = new Size(105, 25);
            labelStartStep_RDS.TabIndex = 0;
            labelStartStep_RDS.Text = "Старт шага:";
            // 
            // ButtonDone_RDS
            // 
            ButtonDone_RDS.BackColor = Color.ForestGreen;
            ButtonDone_RDS.Location = new Point(1123, 21);
            ButtonDone_RDS.Name = "ButtonDone_RDS";
            ButtonDone_RDS.Size = new Size(169, 111);
            ButtonDone_RDS.TabIndex = 2;
            ButtonDone_RDS.Text = "Выполнить";
            ButtonDone_RDS.UseVisualStyleBackColor = false;
            ButtonDone_RDS.Click += ButtonDone_RDS_Click;
            // 
            // ButtonSave_RDS
            // 
            ButtonSave_RDS.BackColor = SystemColors.Highlight;
            ButtonSave_RDS.Location = new Point(1298, 21);
            ButtonSave_RDS.Name = "ButtonSave_RDS";
            ButtonSave_RDS.Size = new Size(137, 111);
            ButtonSave_RDS.TabIndex = 3;
            ButtonSave_RDS.Text = "Сохранить";
            ButtonSave_RDS.UseVisualStyleBackColor = false;
            ButtonSave_RDS.Click += ButtonSave_RDS_Click;
            // 
            // ButtonHelp_RDS
            // 
            ButtonHelp_RDS.BackColor = SystemColors.HotTrack;
            ButtonHelp_RDS.Location = new Point(1441, 21);
            ButtonHelp_RDS.Name = "ButtonHelp_RDS";
            ButtonHelp_RDS.Size = new Size(129, 111);
            ButtonHelp_RDS.TabIndex = 4;
            ButtonHelp_RDS.Text = "Справка";
            ButtonHelp_RDS.UseVisualStyleBackColor = false;
            // 
            // labelResult_RDS
            // 
            labelResult_RDS.AutoSize = true;
            labelResult_RDS.Location = new Point(12, 135);
            labelResult_RDS.Name = "labelResult_RDS";
            labelResult_RDS.Size = new Size(70, 25);
            labelResult_RDS.TabIndex = 5;
            labelResult_RDS.Text = "Вывод:";
            // 
            // textBoxResult_RDS
            // 
            textBoxResult_RDS.Location = new Point(12, 172);
            textBoxResult_RDS.Multiline = true;
            textBoxResult_RDS.Name = "textBoxResult_RDS";
            textBoxResult_RDS.ReadOnly = true;
            textBoxResult_RDS.ScrollBars = ScrollBars.Vertical;
            textBoxResult_RDS.Size = new Size(343, 613);
            textBoxResult_RDS.TabIndex = 6;
            textBoxResult_RDS.WordWrap = false;
            // 
            // panelGraph_RDS
            // 
            panelGraph_RDS.Location = new Point(375, 172);
            panelGraph_RDS.Name = "panelGraph_RDS";
            panelGraph_RDS.Size = new Size(853, 613);
            panelGraph_RDS.TabIndex = 7;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1588, 797);
            Controls.Add(panelGraph_RDS);
            Controls.Add(textBoxResult_RDS);
            Controls.Add(labelResult_RDS);
            Controls.Add(ButtonHelp_RDS);
            Controls.Add(ButtonSave_RDS);
            Controls.Add(ButtonDone_RDS);
            Controls.Add(groupBoxInput_RDS);
            Controls.Add(groupBoxCondition_RDS);
            Name = "FormMain";
            Text = "Form1";
            groupBoxCondition_RDS.ResumeLayout(false);
            groupBoxCondition_RDS.PerformLayout();
            groupBoxInput_RDS.ResumeLayout(false);
            groupBoxInput_RDS.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxCondition_RDS;
        private Label labelCondition_RDS;
        private GroupBox groupBoxInput_RDS;
        private Label labelStopStep_RDS;
        private TextBox textBoxStartStep_RDS;
        private Label labelStartStep_RDS;
        private TextBox textBoxStopStep_RDS;
        private Button ButtonDone_RDS;
        private Button ButtonSave_RDS;
        private Button ButtonHelp_RDS;
        private Label labelResult_RDS;
        private TextBox textBoxResult_RDS;
        private Panel panelGraph_RDS;
    }
}
