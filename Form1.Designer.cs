namespace CSModify
{
    partial class MainForm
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
            ckboxThirdperson = new CheckBox();
            ckboxNightvision = new CheckBox();
            textboxNightvision = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // ckboxThirdperson
            // 
            ckboxThirdperson.AutoSize = true;
            ckboxThirdperson.Location = new Point(12, 12);
            ckboxThirdperson.Name = "ckboxThirdperson";
            ckboxThirdperson.Size = new Size(74, 19);
            ckboxThirdperson.TabIndex = 0;
            ckboxThirdperson.Text = "第三人稱";
            ckboxThirdperson.UseVisualStyleBackColor = true;
            ckboxThirdperson.CheckedChanged += ckboxThirdperson_CheckedChanged;
            // 
            // ckboxNightvision
            // 
            ckboxNightvision.AutoSize = true;
            ckboxNightvision.Location = new Point(12, 37);
            ckboxNightvision.Name = "ckboxNightvision";
            ckboxNightvision.Size = new Size(50, 19);
            ckboxNightvision.TabIndex = 1;
            ckboxNightvision.Text = "夜視";
            ckboxNightvision.UseVisualStyleBackColor = true;
            ckboxNightvision.CheckedChanged += ckboxNightvision_CheckedChanged;
            // 
            // textboxNightvision
            // 
            textboxNightvision.Location = new Point(268, 12);
            textboxNightvision.Name = "textboxNightvision";
            textboxNightvision.Size = new Size(83, 23);
            textboxNightvision.TabIndex = 2;
            textboxNightvision.TextAlign = HorizontalAlignment.Center;
            textboxNightvision.TextChanged += textboxNightvision_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(207, 15);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 3;
            label1.Text = "夜視強度";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(363, 201);
            Controls.Add(label1);
            Controls.Add(textboxNightvision);
            Controls.Add(ckboxNightvision);
            Controls.Add(ckboxThirdperson);
            Name = "MainForm";
            Text = "Form1";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox ckboxThirdperson;
        private CheckBox ckboxNightvision;
        private TextBox textboxNightvision;
        private Label label1;
    }
}
