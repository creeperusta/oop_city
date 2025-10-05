namespace oop_city
{
    partial class Form1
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
            this.citybutton = new System.Windows.Forms.Button();
            this.webcolor = new System.Windows.Forms.ColorDialog();
            this.coloring = new System.Windows.Forms.Button();
            this.citynames = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // citybutton
            // 
            this.citybutton.Font = new System.Drawing.Font("Noto Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.citybutton.Location = new System.Drawing.Point(318, 297);
            this.citybutton.Name = "citybutton";
            this.citybutton.Size = new System.Drawing.Size(143, 37);
            this.citybutton.TabIndex = 0;
            this.citybutton.Text = "citybutton";
            this.citybutton.UseVisualStyleBackColor = true;
            this.citybutton.Click += new System.EventHandler(this.citybutton_Click);
            // 
            // coloring
            // 
            this.coloring.Font = new System.Drawing.Font("Noto Sans Lao", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.coloring.Location = new System.Drawing.Point(318, 340);
            this.coloring.Name = "coloring";
            this.coloring.Size = new System.Drawing.Size(143, 50);
            this.coloring.TabIndex = 1;
            this.coloring.Text = "coloring";
            this.coloring.UseVisualStyleBackColor = true;
            this.coloring.Click += new System.EventHandler(this.coloring_Click);
            // 
            // citynames
            // 
            this.citynames.AutoSize = true;
            this.citynames.Font = new System.Drawing.Font("rainyhearts", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.citynames.Location = new System.Drawing.Point(335, 70);
            this.citynames.Name = "citynames";
            this.citynames.Size = new System.Drawing.Size(75, 35);
            this.citynames.TabIndex = 2;
            this.citynames.Text = "aaa";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.citynames);
            this.Controls.Add(this.coloring);
            this.Controls.Add(this.citybutton);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button citybutton;
        private System.Windows.Forms.ColorDialog webcolor;
        private System.Windows.Forms.Button coloring;
        private System.Windows.Forms.Label citynames;
    }
}

