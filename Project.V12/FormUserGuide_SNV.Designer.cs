#nullable disable

namespace Project.V12
{
    partial class FormUserGuide_SNV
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
            tableLayoutPanelGuide_SNV = new TableLayoutPanel();
            flowLayoutPanelGuideButtons_SNV = new FlowLayoutPanel();
            buttonCloseGuide_SNV = new Button();
            richTextBoxGuide_SNV = new RichTextBox();
            tableLayoutPanelGuide_SNV.SuspendLayout();
            flowLayoutPanelGuideButtons_SNV.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanelGuide_SNV
            // 
            tableLayoutPanelGuide_SNV.BackColor = Color.FromArgb(244, 247, 250);
            tableLayoutPanelGuide_SNV.ColumnCount = 1;
            tableLayoutPanelGuide_SNV.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelGuide_SNV.Controls.Add(richTextBoxGuide_SNV, 0, 0);
            tableLayoutPanelGuide_SNV.Controls.Add(flowLayoutPanelGuideButtons_SNV, 0, 1);
            tableLayoutPanelGuide_SNV.Dock = DockStyle.Fill;
            tableLayoutPanelGuide_SNV.Location = new Point(0, 0);
            tableLayoutPanelGuide_SNV.Name = "tableLayoutPanelGuide_SNV";
            tableLayoutPanelGuide_SNV.Padding = new Padding(14);
            tableLayoutPanelGuide_SNV.RowCount = 2;
            tableLayoutPanelGuide_SNV.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelGuide_SNV.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tableLayoutPanelGuide_SNV.Size = new Size(944, 681);
            tableLayoutPanelGuide_SNV.TabIndex = 0;
            // 
            // flowLayoutPanelGuideButtons_SNV
            // 
            flowLayoutPanelGuideButtons_SNV.AutoSize = true;
            flowLayoutPanelGuideButtons_SNV.Dock = DockStyle.Fill;
            flowLayoutPanelGuideButtons_SNV.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanelGuideButtons_SNV.Location = new Point(20, 630);
            flowLayoutPanelGuideButtons_SNV.Name = "flowLayoutPanelGuideButtons_SNV";
            flowLayoutPanelGuideButtons_SNV.Padding = new Padding(0, 8, 0, 0);
            flowLayoutPanelGuideButtons_SNV.Size = new Size(904, 44);
            flowLayoutPanelGuideButtons_SNV.TabIndex = 1;
            flowLayoutPanelGuideButtons_SNV.WrapContents = false;
            // 
            // buttonCloseGuide_SNV
            // 
            buttonCloseGuide_SNV.DialogResult = DialogResult.Cancel;
            buttonCloseGuide_SNV.Location = new Point(774, 11);
            buttonCloseGuide_SNV.Name = "buttonCloseGuide_SNV";
            buttonCloseGuide_SNV.Size = new Size(130, 33);
            buttonCloseGuide_SNV.TabIndex = 0;
            buttonCloseGuide_SNV.Text = "Закрыть";
            buttonCloseGuide_SNV.UseVisualStyleBackColor = true;
            // 
            // richTextBoxGuide_SNV
            // 
            richTextBoxGuide_SNV.BackColor = Color.White;
            richTextBoxGuide_SNV.BorderStyle = BorderStyle.FixedSingle;
            richTextBoxGuide_SNV.Dock = DockStyle.Fill;
            richTextBoxGuide_SNV.Font = new Font("Segoe UI", 10F, GraphicsUnit.Point);
            richTextBoxGuide_SNV.Location = new Point(20, 20);
            richTextBoxGuide_SNV.Name = "richTextBoxGuide_SNV";
            richTextBoxGuide_SNV.ReadOnly = true;
            richTextBoxGuide_SNV.ScrollBars = RichTextBoxScrollBars.Vertical;
            richTextBoxGuide_SNV.Size = new Size(904, 604);
            richTextBoxGuide_SNV.TabIndex = 0;
            richTextBoxGuide_SNV.Text = "";
            // 
            // FormUserGuide_SNV
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCloseGuide_SNV;
            ClientSize = new Size(944, 681);
            Controls.Add(tableLayoutPanelGuide_SNV);
            Font = new Font("Segoe UI", 9F, GraphicsUnit.Point);
            MinimumSize = new Size(760, 520);
            Name = "FormUserGuide_SNV";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Руководство пользователя — Персональные ЭВМ";
            tableLayoutPanelGuide_SNV.ResumeLayout(false);
            tableLayoutPanelGuide_SNV.PerformLayout();
            flowLayoutPanelGuideButtons_SNV.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanelGuide_SNV;
        private FlowLayoutPanel flowLayoutPanelGuideButtons_SNV;
        private Button buttonCloseGuide_SNV;
        private RichTextBox richTextBoxGuide_SNV;
    }
}
