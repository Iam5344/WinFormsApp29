namespace WinFormsApp29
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
            txtUri = new TextBox();
            txtResult = new TextBox();
            btnSend = new Button();
            SuspendLayout();
            // 
            // txtUri
            // 
            txtUri.Location = new Point(0, 12);
            txtUri.Name = "txtUri";
            txtUri.Size = new Size(100, 23);
            txtUri.TabIndex = 0;
            // 
            // txtResult
            // 
            txtResult.Location = new Point(0, 115);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.ScrollBars = ScrollBars.Vertical;
            txtResult.Size = new Size(182, 114);
            txtResult.TabIndex = 1;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(0, 42);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(75, 23);
            btnSend.TabIndex = 2;
            btnSend.Text = "button1";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSend);
            Controls.Add(txtResult);
            Controls.Add(txtUri);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUri;
        private TextBox txtResult;
        private Button btnSend;
    }
}
