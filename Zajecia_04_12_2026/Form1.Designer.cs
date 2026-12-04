namespace Zajecia_04_12_2026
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
            btTestApp = new Button();
            rtbDisplay = new RichTextBox();
            SuspendLayout();
            // 
            // btTestApp
            // 
            btTestApp.Location = new Point(24, 30);
            btTestApp.Name = "btTestApp";
            btTestApp.Size = new Size(205, 23);
            btTestApp.TabIndex = 0;
            btTestApp.Text = "Run Test";
            btTestApp.UseVisualStyleBackColor = true;
            btTestApp.Click += btTestApp_Click;
            // 
            // rtbDisplay
            // 
            rtbDisplay.Location = new Point(24, 68);
            rtbDisplay.Name = "rtbDisplay";
            rtbDisplay.Size = new Size(205, 308);
            rtbDisplay.TabIndex = 1;
            rtbDisplay.Text = "";
            rtbDisplay.TextChanged += rtbDisplay_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(rtbDisplay);
            Controls.Add(btTestApp);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btTestApp;
        private RichTextBox rtbDisplay;
    }
}
