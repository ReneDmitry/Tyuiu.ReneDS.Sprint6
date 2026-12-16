namespace Tyuiu.ReneDS.Sprint6.Task6.V23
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
            ButtonHelp_RDS = new Button();
            groupBoxCondition_RDS = new GroupBox();
            labelCondition_RDS = new Label();
            groupBoxInput_RDS = new GroupBox();
            textBoxIn_RDS = new TextBox();
            groupBoxOutput_RDS = new GroupBox();
            textBoxOut_RDS = new TextBox();
            toolTip_RDS = new ToolTip(components);
            openFileDialogTask_RDS = new OpenFileDialog();
            groupBoxInput_RDS.SuspendLayout();
            groupBoxOutput_RDS.SuspendLayout();
            SuspendLayout();
            // 
            // ButtonOpenFile_RDS
            // 
            ButtonOpenFile_RDS.BackColor = SystemColors.MenuHighlight;
            ButtonOpenFile_RDS.Location = new Point(12, 12);
            ButtonOpenFile_RDS.Name = "ButtonOpenFile_RDS";
            ButtonOpenFile_RDS.Size = new Size(159, 94);
            ButtonOpenFile_RDS.TabIndex = 0;
            ButtonOpenFile_RDS.Text = "Открыть файл";
            toolTip_RDS.SetToolTip(ButtonOpenFile_RDS, "Открыть файл. Выбери текстовый файл для обработки.");
            ButtonOpenFile_RDS.UseVisualStyleBackColor = false;
            ButtonOpenFile_RDS.Click += ButtonOpenFile_RDS_Click;
            // 
            // ButtonDone_RDS
            // 
            ButtonDone_RDS.BackColor = Color.ForestGreen;
            ButtonDone_RDS.Location = new Point(177, 12);
            ButtonDone_RDS.Name = "ButtonDone_RDS";
            ButtonDone_RDS.Size = new Size(154, 94);
            ButtonDone_RDS.TabIndex = 1;
            ButtonDone_RDS.Text = "Выполнить";
            toolTip_RDS.SetToolTip(ButtonDone_RDS, "Найти слова с латинской буквой s и вывести их через пробел");
            ButtonDone_RDS.UseVisualStyleBackColor = false;
            ButtonDone_RDS.Click += ButtonDone_RDS_Click;
            // 
            // ButtonHelp_RDS
            // 
            ButtonHelp_RDS.BackColor = SystemColors.Highlight;
            ButtonHelp_RDS.Location = new Point(1010, 12);
            ButtonHelp_RDS.Name = "ButtonHelp_RDS";
            ButtonHelp_RDS.Size = new Size(112, 94);
            ButtonHelp_RDS.TabIndex = 2;
            ButtonHelp_RDS.Text = "?";
            ButtonHelp_RDS.UseVisualStyleBackColor = false;
            ButtonHelp_RDS.Click += ButtonHelp_RDS_Click;
            // 
            // groupBoxCondition_RDS
            // 
            groupBoxCondition_RDS.Location = new Point(12, 112);
            groupBoxCondition_RDS.Name = "groupBoxCondition_RDS";
            groupBoxCondition_RDS.Size = new Size(1110, 117);
            groupBoxCondition_RDS.TabIndex = 3;
            groupBoxCondition_RDS.TabStop = false;
            groupBoxCondition_RDS.Text = "Условие";
            // 
            // labelCondition_RDS
            // 
            labelCondition_RDS.AutoSize = true;
            labelCondition_RDS.Location = new Point(12, 139);
            labelCondition_RDS.Name = "labelCondition_RDS";
            labelCondition_RDS.Size = new Size(1104, 75);
            labelCondition_RDS.TabIndex = 0;
            labelCondition_RDS.Text = resources.GetString("labelCondition_RDS.Text");
            // 
            // groupBoxInput_RDS
            // 
            groupBoxInput_RDS.Controls.Add(textBoxIn_RDS);
            groupBoxInput_RDS.Location = new Point(12, 235);
            groupBoxInput_RDS.Name = "groupBoxInput_RDS";
            groupBoxInput_RDS.Size = new Size(570, 540);
            groupBoxInput_RDS.TabIndex = 4;
            groupBoxInput_RDS.TabStop = false;
            groupBoxInput_RDS.Text = "Ввод";
            // 
            // textBoxIn_RDS
            // 
            textBoxIn_RDS.Dock = DockStyle.Fill;
            textBoxIn_RDS.Location = new Point(3, 27);
            textBoxIn_RDS.Multiline = true;
            textBoxIn_RDS.Name = "textBoxIn_RDS";
            textBoxIn_RDS.ReadOnly = true;
            textBoxIn_RDS.ScrollBars = ScrollBars.Vertical;
            textBoxIn_RDS.Size = new Size(564, 510);
            textBoxIn_RDS.TabIndex = 0;
            // 
            // groupBoxOutput_RDS
            // 
            groupBoxOutput_RDS.Controls.Add(textBoxOut_RDS);
            groupBoxOutput_RDS.Location = new Point(598, 235);
            groupBoxOutput_RDS.Name = "groupBoxOutput_RDS";
            groupBoxOutput_RDS.Size = new Size(532, 540);
            groupBoxOutput_RDS.TabIndex = 5;
            groupBoxOutput_RDS.TabStop = false;
            groupBoxOutput_RDS.Text = "Вывод";
            // 
            // textBoxOut_RDS
            // 
            textBoxOut_RDS.Dock = DockStyle.Fill;
            textBoxOut_RDS.Location = new Point(3, 27);
            textBoxOut_RDS.Multiline = true;
            textBoxOut_RDS.Name = "textBoxOut_RDS";
            textBoxOut_RDS.ReadOnly = true;
            textBoxOut_RDS.ScrollBars = ScrollBars.Vertical;
            textBoxOut_RDS.Size = new Size(526, 510);
            textBoxOut_RDS.TabIndex = 0;
            // 
            // toolTip_RDS
            // 
            toolTip_RDS.ToolTipIcon = ToolTipIcon.Info;
            toolTip_RDS.ToolTipTitle = "Подсказка";
            // 
            // openFileDialogTask_RDS
            // 
            openFileDialogTask_RDS.Filter = "Текстовые файлы (*.txt)|*.txt";
            openFileDialogTask_RDS.Title = "Выбери текстовый файл";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1142, 787);
            Controls.Add(groupBoxOutput_RDS);
            Controls.Add(groupBoxInput_RDS);
            Controls.Add(labelCondition_RDS);
            Controls.Add(groupBoxCondition_RDS);
            Controls.Add(ButtonHelp_RDS);
            Controls.Add(ButtonDone_RDS);
            Controls.Add(ButtonOpenFile_RDS);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 6 | Вариант 23 | Ренье Д. С.";
            groupBoxInput_RDS.ResumeLayout(false);
            groupBoxInput_RDS.PerformLayout();
            groupBoxOutput_RDS.ResumeLayout(false);
            groupBoxOutput_RDS.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ButtonOpenFile_RDS;
        private Button ButtonDone_RDS;
        private Button ButtonHelp_RDS;
        private GroupBox groupBoxCondition_RDS;
        private Label labelCondition_RDS;
        private GroupBox groupBoxInput_RDS;
        private TextBox textBoxIn_RDS;
        private GroupBox groupBoxOutput_RDS;
        private TextBox textBoxOut_RDS;
        private ToolTip toolTip_RDS;
        private OpenFileDialog openFileDialogTask_RDS;
    }
}
