namespace LastHT
{
    partial class Form1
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
            this.textBoxValue = new System.Windows.Forms.TextBox();
            this.labelResult = new System.Windows.Forms.Label();
            this.buttonLess = new System.Windows.Forms.Button();
            this.buttonGreater = new System.Windows.Forms.Button();
            this.buttonEven = new System.Windows.Forms.Button();
            this.buttonOdd = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBoxValue
            // 
            this.textBoxValue.Location = new System.Drawing.Point(30, 30);
            this.textBoxValue.Name = "textBoxValue";
            this.textBoxValue.Size = new System.Drawing.Size(120, 20);
            this.textBoxValue.TabIndex = 0;
            // 
            // labelResult
            // 
            this.labelResult.AutoSize = true;
            this.labelResult.Location = new System.Drawing.Point(30, 70);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(46, 13);
            this.labelResult.TabIndex = 1;
            this.labelResult.Text = "Result...";
            // 
            // buttonLess
            // 
            this.buttonLess.Location = new System.Drawing.Point(180, 28);
            this.buttonLess.Name = "buttonLess";
            this.buttonLess.Size = new System.Drawing.Size(110, 23);
            this.buttonLess.TabIndex = 2;
            this.buttonLess.Text = "Check Less";
            this.buttonLess.UseVisualStyleBackColor = true;
            this.buttonLess.Click += new System.EventHandler(this.buttonLess_Click);
            // 
            // buttonGreater
            // 
            this.buttonGreater.Location = new System.Drawing.Point(180, 68);
            this.buttonGreater.Name = "buttonGreater";
            this.buttonGreater.Size = new System.Drawing.Size(110, 23);
            this.buttonGreater.TabIndex = 3;
            this.buttonGreater.Text = "Check Greater";
            this.buttonGreater.UseVisualStyleBackColor = true;
            this.buttonGreater.Click += new System.EventHandler(this.buttonGreater_Click);
            // 
            // buttonEven
            // 
            this.buttonEven.Location = new System.Drawing.Point(30, 110);
            this.buttonEven.Name = "buttonEven";
            this.buttonEven.Size = new System.Drawing.Size(120, 23);
            this.buttonEven.TabIndex = 4;
            this.buttonEven.Text = "Show Even";
            this.buttonEven.UseVisualStyleBackColor = true;
            this.buttonEven.Click += new System.EventHandler(this.buttonEven_Click);
            // 
            // buttonOdd
            // 
            this.buttonOdd.Location = new System.Drawing.Point(180, 110);
            this.buttonOdd.Name = "buttonOdd";
            this.buttonOdd.Size = new System.Drawing.Size(110, 23);
            this.buttonOdd.TabIndex = 5;
            this.buttonOdd.Text = "Show Odd";
            this.buttonOdd.UseVisualStyleBackColor = true;
            this.buttonOdd.Click += new System.EventHandler(this.buttonOdd_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(330, 160);
            this.Controls.Add(this.textBoxValue);
            this.Controls.Add(this.labelResult);
            this.Controls.Add(this.buttonLess);
            this.Controls.Add(this.buttonGreater);
            this.Controls.Add(this.buttonEven);
            this.Controls.Add(this.buttonOdd);
            this.Name = "Form1";
            this.Text = "Array Test";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox textBoxValue;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.Button buttonLess;
        private System.Windows.Forms.Button buttonGreater;
        private System.Windows.Forms.Button buttonEven;
        private System.Windows.Forms.Button buttonOdd;
    }
}
