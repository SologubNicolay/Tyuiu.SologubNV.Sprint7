#nullable disable

namespace Project.V12
{
    partial class FormAbout_SNV
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout_SNV));
            labelAboutDeveloper_SNV = new Label();
            buttonAboutOk_SNV = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // labelAboutDeveloper_SNV
            // 
            labelAboutDeveloper_SNV.BackColor = Color.White;
            labelAboutDeveloper_SNV.BorderStyle = BorderStyle.FixedSingle;
            labelAboutDeveloper_SNV.Font = new Font("Segoe UI", 12F);
            labelAboutDeveloper_SNV.Location = new Point(316, 12);
            labelAboutDeveloper_SNV.Name = "labelAboutDeveloper_SNV";
            labelAboutDeveloper_SNV.Padding = new Padding(10);
            labelAboutDeveloper_SNV.Size = new Size(245, 223);
            labelAboutDeveloper_SNV.TabIndex = 0;
            labelAboutDeveloper_SNV.Text = "Разработчик: Сологуб Н.В.\r\nГруппа ИБКСб-26-1\r\n\r\nПрограмма разработана в\r\nрамках изучения языка C#\r\n\r\nТюменский индустриальный\r\nуниверситет (с) 2026\r\nИМЦТ(с) 2026";
            labelAboutDeveloper_SNV.Click += labelAboutDeveloper_SNV_Click;
            // 
            // buttonAboutOk_SNV
            // 
            buttonAboutOk_SNV.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonAboutOk_SNV.DialogResult = DialogResult.Cancel;
            buttonAboutOk_SNV.Location = new Point(470, 399);
            buttonAboutOk_SNV.Name = "buttonAboutOk_SNV";
            buttonAboutOk_SNV.Size = new Size(100, 40);
            buttonAboutOk_SNV.TabIndex = 1;
            buttonAboutOk_SNV.Text = "Ок";
            buttonAboutOk_SNV.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(283, 309);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // FormAbout_SNV
            // 
            AcceptButton = buttonAboutOk_SNV;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 243, 243);
            CancelButton = buttonAboutOk_SNV;
            ClientSize = new Size(595, 459);
            Controls.Add(pictureBox1);
            Controls.Add(buttonAboutOk_SNV);
            Controls.Add(labelAboutDeveloper_SNV);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout_SNV";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "О разработчике";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label labelAboutDeveloper_SNV;
        private Button buttonAboutOk_SNV;
        private PictureBox pictureBox1;
    }
}
