namespace Tyuiu.ReneDS.Sprint6.Task6.V23
{
    partial class FormAbout
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout));
            labelAbout_RDS = new Label();
            ButtonOk_RDS = new Button();
            pictureBoxAuthor_RDS = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAuthor_RDS).BeginInit();
            SuspendLayout();
            // 
            // labelAbout_RDS
            // 
            labelAbout_RDS.AutoSize = true;
            labelAbout_RDS.Location = new Point(247, 31);
            labelAbout_RDS.Name = "labelAbout_RDS";
            labelAbout_RDS.Size = new Size(461, 200);
            labelAbout_RDS.TabIndex = 0;
            labelAbout_RDS.Text = resources.GetString("labelAbout_RDS.Text");
            labelAbout_RDS.Click += labelAbout_RDS_Click;
            // 
            // ButtonOk_RDS
            // 
            ButtonOk_RDS.DialogResult = DialogResult.OK;
            ButtonOk_RDS.Location = new Point(596, 250);
            ButtonOk_RDS.Name = "ButtonOk_RDS";
            ButtonOk_RDS.Size = new Size(112, 34);
            ButtonOk_RDS.TabIndex = 1;
            ButtonOk_RDS.Text = "ОК";
            ButtonOk_RDS.UseVisualStyleBackColor = true;
            ButtonOk_RDS.Click += ButtonOk_RDS_Click;
            // 
            // pictureBoxAuthor_RDS
            // 
            pictureBoxAuthor_RDS.Location = new Point(36, 31);
            pictureBoxAuthor_RDS.Name = "pictureBoxAuthor_RDS";
            pictureBoxAuthor_RDS.Size = new Size(174, 220);
            pictureBoxAuthor_RDS.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxAuthor_RDS.TabIndex = 2;
            pictureBoxAuthor_RDS.TabStop = false;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(717, 296);
            Controls.Add(pictureBoxAuthor_RDS);
            Controls.Add(ButtonOk_RDS);
            Controls.Add(labelAbout_RDS);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе";
            ((System.ComponentModel.ISupportInitialize)pictureBoxAuthor_RDS).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelAbout_RDS;
        private Button ButtonOk_RDS;
        private PictureBox pictureBoxAuthor_RDS;
    }
}