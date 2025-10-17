namespace praktika_httpProtokol_WinForms
{
    partial class Form1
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
            txtUrl = new TextBox();
            btnSend = new Button();
            txtResult = new TextBox();
            SuspendLayout();
            // 
            // txtUrl
            // 
            txtUrl.Location = new Point(12, 30);
            txtUrl.Name = "txtUrl";
            txtUrl.Size = new Size(351, 31);
            txtUrl.TabIndex = 0;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(12, 92);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(351, 34);
            btnSend.TabIndex = 1;
            btnSend.Text = "Надіслати запит";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // txtResult
            // 
            txtResult.Location = new Point(12, 163);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.ScrollBars = ScrollBars.Vertical;
            txtResult.Size = new Size(351, 46);
            txtResult.TabIndex = 2;
            txtResult.WordWrap = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(375, 227);
            Controls.Add(txtResult);
            Controls.Add(btnSend);
            Controls.Add(txtUrl);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUrl;
        private Button btnSend;
        private TextBox txtResult;
    }
}
