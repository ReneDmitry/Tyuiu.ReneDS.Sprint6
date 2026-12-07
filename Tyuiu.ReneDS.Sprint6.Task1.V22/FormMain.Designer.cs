namespace Tyuiu.ReneDS.Sprint6.Task1.V22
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
            labelstartStep_RDS = new Label();
            ButtonHelp_RDS = new Button();
            ButtonDone_RDS = new Button();
            groupBoxOutput_RDS = new GroupBox();
            labelResult_RDS = new Label();
            textBoxResults_RDS = new TextBox();
            groupBoxCondition_RDS.SuspendLayout();
            groupBoxInput_RDS.SuspendLayout();
            groupBoxOutput_RDS.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCondition_RDS
            // 
            groupBoxCondition_RDS.Controls.Add(labelCondition_RDS);
            groupBoxCondition_RDS.Location = new Point(12, 12);
            groupBoxCondition_RDS.Name = "groupBoxCondition_RDS";
            groupBoxCondition_RDS.Size = new Size(751, 338);
            groupBoxCondition_RDS.TabIndex = 0;
            groupBoxCondition_RDS.TabStop = false;
            groupBoxCondition_RDS.Text = "Условие";
            // 
            // labelCondition_RDS
            // 
            labelCondition_RDS.AutoSize = true;
            labelCondition_RDS.Location = new Point(15, 55);
            labelCondition_RDS.Name = "labelCondition_RDS";
            labelCondition_RDS.Size = new Size(530, 75);
            labelCondition_RDS.TabIndex = 0;
            labelCondition_RDS.Text = "Протабулировать функцию F(x) на диапозоне [-5; 5]\r\nс шагом 1. При делении на ноль вернуть 0.\r\nРезультат округлить до двух знаков и вывести в виде таблицы.\r\n";
            // 
            // groupBoxInput_RDS
            // 
            groupBoxInput_RDS.Controls.Add(textBoxStopStep_RDS);
            groupBoxInput_RDS.Controls.Add(labelStopStep_RDS);
            groupBoxInput_RDS.Controls.Add(textBoxStartStep_RDS);
            groupBoxInput_RDS.Controls.Add(labelstartStep_RDS);
            groupBoxInput_RDS.Location = new Point(12, 356);
            groupBoxInput_RDS.Name = "groupBoxInput_RDS";
            groupBoxInput_RDS.Size = new Size(418, 112);
            groupBoxInput_RDS.TabIndex = 1;
            groupBoxInput_RDS.TabStop = false;
            groupBoxInput_RDS.Text = "Ввод данных ";
            groupBoxInput_RDS.Enter += groupBoxInput_RDS_Enter;
            // 
            // textBoxStopStep_RDS
            // 
            textBoxStopStep_RDS.Location = new Point(215, 55);
            textBoxStopStep_RDS.Name = "textBoxStopStep_RDS";
            textBoxStopStep_RDS.Size = new Size(173, 31);
            textBoxStopStep_RDS.TabIndex = 2;
            textBoxStopStep_RDS.Text = "5";
            textBoxStopStep_RDS.KeyPress += textBoxStopStep_RDS_KeyPress;
            // 
            // labelStopStep_RDS
            // 
            labelStopStep_RDS.AutoSize = true;
            labelStopStep_RDS.Location = new Point(215, 27);
            labelStopStep_RDS.Name = "labelStopStep_RDS";
            labelStopStep_RDS.Size = new Size(111, 25);
            labelStopStep_RDS.TabIndex = 2;
            labelStopStep_RDS.Text = "Конец шага:";
            // 
            // textBoxStartStep_RDS
            // 
            textBoxStartStep_RDS.Location = new Point(6, 55);
            textBoxStartStep_RDS.Name = "textBoxStartStep_RDS";
            textBoxStartStep_RDS.Size = new Size(166, 31);
            textBoxStartStep_RDS.TabIndex = 2;
            textBoxStartStep_RDS.Text = "-5";
            textBoxStartStep_RDS.KeyPress += textBoxStartStep_RDS_KeyPress;
            // 
            // labelstartStep_RDS
            // 
            labelstartStep_RDS.AutoSize = true;
            labelstartStep_RDS.Location = new Point(6, 27);
            labelstartStep_RDS.Name = "labelstartStep_RDS";
            labelstartStep_RDS.Size = new Size(105, 25);
            labelstartStep_RDS.TabIndex = 2;
            labelstartStep_RDS.Text = "Старт шага:";
            // 
            // ButtonHelp_RDS
            // 
            ButtonHelp_RDS.BackColor = Color.DodgerBlue;
            ButtonHelp_RDS.Location = new Point(447, 368);
            ButtonHelp_RDS.Name = "ButtonHelp_RDS";
            ButtonHelp_RDS.Size = new Size(125, 100);
            ButtonHelp_RDS.TabIndex = 2;
            ButtonHelp_RDS.Text = "Справка";
            ButtonHelp_RDS.UseVisualStyleBackColor = false;
            ButtonHelp_RDS.Click += ButtonHelp_RDS_Click;
            // 
            // ButtonDone_RDS
            // 
            ButtonDone_RDS.BackColor = Color.Green;
            ButtonDone_RDS.Location = new Point(578, 368);
            ButtonDone_RDS.Name = "ButtonDone_RDS";
            ButtonDone_RDS.Size = new Size(185, 100);
            ButtonDone_RDS.TabIndex = 3;
            ButtonDone_RDS.Text = "Выполнил";
            ButtonDone_RDS.UseVisualStyleBackColor = false;
            ButtonDone_RDS.Click += ButtonDone_RDS_Click;
            // 
            // groupBoxOutput_RDS
            // 
            groupBoxOutput_RDS.Controls.Add(textBoxResults_RDS);
            groupBoxOutput_RDS.Controls.Add(labelResult_RDS);
            groupBoxOutput_RDS.Location = new Point(782, 12);
            groupBoxOutput_RDS.Name = "groupBoxOutput_RDS";
            groupBoxOutput_RDS.Size = new Size(344, 456);
            groupBoxOutput_RDS.TabIndex = 4;
            groupBoxOutput_RDS.TabStop = false;
            groupBoxOutput_RDS.Text = "Вывод данных";
            // 
            // labelResult_RDS
            // 
            labelResult_RDS.AutoSize = true;
            labelResult_RDS.Location = new Point(6, 27);
            labelResult_RDS.Name = "labelResult_RDS";
            labelResult_RDS.Size = new Size(89, 25);
            labelResult_RDS.TabIndex = 0;
            labelResult_RDS.Text = "Результат";
            labelResult_RDS.Click += labelResult_RDS_Click;
            // 
            // textBoxResults_RDS
            // 
            textBoxResults_RDS.Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxResults_RDS.Location = new Point(6, 55);
            textBoxResults_RDS.Multiline = true;
            textBoxResults_RDS.Name = "textBoxResults_RDS";
            textBoxResults_RDS.ReadOnly = true;
            textBoxResults_RDS.ScrollBars = ScrollBars.Vertical;
            textBoxResults_RDS.Size = new Size(332, 375);
            textBoxResults_RDS.TabIndex = 1;
            textBoxResults_RDS.WordWrap = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1138, 489);
            Controls.Add(groupBoxOutput_RDS);
            Controls.Add(ButtonDone_RDS);
            Controls.Add(ButtonHelp_RDS);
            Controls.Add(groupBoxInput_RDS);
            Controls.Add(groupBoxCondition_RDS);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 1 | Вариант 22 | Ренье Д. С.";
            groupBoxCondition_RDS.ResumeLayout(false);
            groupBoxCondition_RDS.PerformLayout();
            groupBoxInput_RDS.ResumeLayout(false);
            groupBoxInput_RDS.PerformLayout();
            groupBoxOutput_RDS.ResumeLayout(false);
            groupBoxOutput_RDS.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_RDS;
        private Label labelCondition_RDS;
        private GroupBox groupBoxInput_RDS;
        private Label labelstartStep_RDS;
        private TextBox textBoxStopStep_RDS;
        private Label labelStopStep_RDS;
        private TextBox textBoxStartStep_RDS;
        private Button ButtonHelp_RDS;
        private Button ButtonDone_RDS;
        private GroupBox groupBoxOutput_RDS;
        private Label labelResult_RDS;
        private TextBox textBoxResults_RDS;
    }
}
