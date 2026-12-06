namespace Tyuiu.ReneDS.Sprint6.Task0.V20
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBoxInput_RDS = new GroupBox();
            labelVarX_RDS = new Label();
            textBoxVarX_RDS = new TextBox();
            groupBoxResults_RDS = new GroupBox();
            textBoxResults_RDS = new TextBox();
            labelResults_RDS = new Label();
            buttonDone_RDS = new Button();
            buttonHelp_RDS = new Button();
            groupBoxCondition_RDS = new GroupBox();
            pictureBoxFormula_RDS = new PictureBox();
            labelCondition_RDS = new Label();
            groupBoxInput_RDS.SuspendLayout();
            groupBoxResults_RDS.SuspendLayout();
            groupBoxCondition_RDS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_RDS).BeginInit();
            SuspendLayout();
            // 
            // groupBoxInput_RDS
            // 
            groupBoxInput_RDS.Controls.Add(labelVarX_RDS);
            groupBoxInput_RDS.Controls.Add(textBoxVarX_RDS);
            groupBoxInput_RDS.Location = new Point(12, 252);
            groupBoxInput_RDS.Name = "groupBoxInput_RDS";
            groupBoxInput_RDS.Size = new Size(347, 115);
            groupBoxInput_RDS.TabIndex = 0;
            groupBoxInput_RDS.TabStop = false;
            groupBoxInput_RDS.Text = "Ввод данных";
            // 
            // labelVarX_RDS
            // 
            labelVarX_RDS.AutoSize = true;
            labelVarX_RDS.Location = new Point(21, 27);
            labelVarX_RDS.Name = "labelVarX_RDS";
            labelVarX_RDS.Size = new Size(130, 25);
            labelVarX_RDS.TabIndex = 2;
            labelVarX_RDS.Text = "Переменная X";
            // 
            // textBoxVarX_RDS
            // 
            textBoxVarX_RDS.Location = new Point(21, 55);
            textBoxVarX_RDS.Name = "textBoxVarX_RDS";
            textBoxVarX_RDS.Size = new Size(305, 31);
            textBoxVarX_RDS.TabIndex = 0;
            textBoxVarX_RDS.Text = "3";
            textBoxVarX_RDS.KeyPress += textBoxVarX_RDS_KeyPress;
            // 
            // groupBoxResults_RDS
            // 
            groupBoxResults_RDS.Controls.Add(textBoxResults_RDS);
            groupBoxResults_RDS.Controls.Add(labelResults_RDS);
            groupBoxResults_RDS.Location = new Point(365, 252);
            groupBoxResults_RDS.Name = "groupBoxResults_RDS";
            groupBoxResults_RDS.Size = new Size(344, 115);
            groupBoxResults_RDS.TabIndex = 1;
            groupBoxResults_RDS.TabStop = false;
            groupBoxResults_RDS.Text = "Вывод данных ";
            // 
            // textBoxResults_RDS
            // 
            textBoxResults_RDS.Location = new Point(23, 55);
            textBoxResults_RDS.Name = "textBoxResults_RDS";
            textBoxResults_RDS.Size = new Size(302, 31);
            textBoxResults_RDS.TabIndex = 1;
            // 
            // labelResults_RDS
            // 
            labelResults_RDS.AutoSize = true;
            labelResults_RDS.Location = new Point(23, 27);
            labelResults_RDS.Name = "labelResults_RDS";
            labelResults_RDS.Size = new Size(89, 25);
            labelResults_RDS.TabIndex = 0;
            labelResults_RDS.Text = "Результат";
            labelResults_RDS.Click += labelResults_RDS_Click;
            // 
            // buttonDone_RDS
            // 
            buttonDone_RDS.Location = new Point(561, 373);
            buttonDone_RDS.Name = "buttonDone_RDS";
            buttonDone_RDS.Size = new Size(148, 34);
            buttonDone_RDS.TabIndex = 2;
            buttonDone_RDS.Text = "Выполнить";
            buttonDone_RDS.UseVisualStyleBackColor = true;
            buttonDone_RDS.Click += ButtonDone_RDS_Click;
            // 
            // buttonHelp_RDS
            // 
            buttonHelp_RDS.Location = new Point(521, 373);
            buttonHelp_RDS.Name = "buttonHelp_RDS";
            buttonHelp_RDS.Size = new Size(34, 34);
            buttonHelp_RDS.TabIndex = 3;
            buttonHelp_RDS.Text = "?";
            buttonHelp_RDS.UseVisualStyleBackColor = true;
            buttonHelp_RDS.Click += ButtonHelp_RDS_Click;
            // 
            // groupBoxCondition_RDS
            // 
            groupBoxCondition_RDS.Controls.Add(pictureBoxFormula_RDS);
            groupBoxCondition_RDS.Controls.Add(labelCondition_RDS);
            groupBoxCondition_RDS.ImeMode = ImeMode.NoControl;
            groupBoxCondition_RDS.Location = new Point(12, 12);
            groupBoxCondition_RDS.Name = "groupBoxCondition_RDS";
            groupBoxCondition_RDS.Size = new Size(697, 234);
            groupBoxCondition_RDS.TabIndex = 4;
            groupBoxCondition_RDS.TabStop = false;
            groupBoxCondition_RDS.Text = "Условие";
            // 
            // pictureBoxFormula_RDS
            // 
            pictureBoxFormula_RDS.ErrorImage = null;
            pictureBoxFormula_RDS.Image = (Image)resources.GetObject("pictureBoxFormula_RDS.Image");
            pictureBoxFormula_RDS.Location = new Point(436, 55);
            pictureBoxFormula_RDS.Name = "pictureBoxFormula_RDS";
            pictureBoxFormula_RDS.Size = new Size(233, 102);
            pictureBoxFormula_RDS.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxFormula_RDS.TabIndex = 1;
            pictureBoxFormula_RDS.TabStop = false;
            // 
            // labelCondition_RDS
            // 
            labelCondition_RDS.AutoSize = true;
            labelCondition_RDS.Location = new Point(21, 67);
            labelCondition_RDS.Name = "labelCondition_RDS";
            labelCondition_RDS.Size = new Size(362, 50);
            labelCondition_RDS.TabIndex = 0;
            labelCondition_RDS.Text = "Вычислить значение выражения при x = 3.\nОкруглить до трёх знаков после запятой.";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(721, 415);
            Controls.Add(groupBoxCondition_RDS);
            Controls.Add(buttonHelp_RDS);
            Controls.Add(buttonDone_RDS);
            Controls.Add(groupBoxResults_RDS);
            Controls.Add(groupBoxInput_RDS);
            Name = "FormMain";
            Text = "Form1";
            Load += FormMain_Load;
            groupBoxInput_RDS.ResumeLayout(false);
            groupBoxInput_RDS.PerformLayout();
            groupBoxResults_RDS.ResumeLayout(false);
            groupBoxResults_RDS.PerformLayout();
            groupBoxCondition_RDS.ResumeLayout(false);
            groupBoxCondition_RDS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_RDS).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxInput_RDS;
        private TextBox textBoxVarX_RDS;
        private GroupBox groupBoxResults_RDS;
        private Label labelVarX_RDS;
        private Label labelResults_RDS;
        private TextBox textBoxResults_RDS;
        private Button buttonDone_RDS;
        private Button buttonHelp_RDS;
        private GroupBox groupBoxCondition_RDS;
        private Label labelCondition_RDS;
        private PictureBox pictureBoxFormula_RDS;
    }
}
