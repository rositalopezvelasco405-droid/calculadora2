namespace calculadora
{
    partial class Form2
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
            this.num1 = new System.Windows.Forms.TextBox();
            this.num2 = new System.Windows.Forms.TextBox();
            this.Btnsuma = new System.Windows.Forms.Button();
            this.Btnresta = new System.Windows.Forms.Button();
            this.Btndivision = new System.Windows.Forms.Button();
            this.Btnproducto = new System.Windows.Forms.Button();
            this.num3 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // num1
            // 
            this.num1.ForeColor = System.Drawing.Color.Red;
            this.num1.Location = new System.Drawing.Point(113, 119);
            this.num1.Name = "num1";
            this.num1.Size = new System.Drawing.Size(100, 22);
            this.num1.TabIndex = 1;
            // 
            // num2
            // 
            this.num2.Location = new System.Drawing.Point(113, 171);
            this.num2.Name = "num2";
            this.num2.Size = new System.Drawing.Size(100, 22);
            this.num2.TabIndex = 2;
            // 
            // Btnsuma
            // 
            this.Btnsuma.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.Btnsuma.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.Btnsuma.Location = new System.Drawing.Point(408, 117);
            this.Btnsuma.Name = "Btnsuma";
            this.Btnsuma.Size = new System.Drawing.Size(75, 23);
            this.Btnsuma.TabIndex = 3;
            this.Btnsuma.Text = "suma";
            this.Btnsuma.UseVisualStyleBackColor = false;
            this.Btnsuma.Click += new System.EventHandler(this.Btnsuma_Click);
            // 
            // Btnresta
            // 
            this.Btnresta.BackColor = System.Drawing.Color.LightCoral;
            this.Btnresta.ForeColor = System.Drawing.Color.Red;
            this.Btnresta.Location = new System.Drawing.Point(408, 182);
            this.Btnresta.Name = "Btnresta";
            this.Btnresta.Size = new System.Drawing.Size(75, 23);
            this.Btnresta.TabIndex = 4;
            this.Btnresta.Text = "resta";
            this.Btnresta.UseVisualStyleBackColor = false;
            this.Btnresta.Click += new System.EventHandler(this.Btnresta_Click);
            // 
            // Btndivision
            // 
            this.Btndivision.BackColor = System.Drawing.Color.Silver;
            this.Btndivision.ForeColor = System.Drawing.Color.IndianRed;
            this.Btndivision.Location = new System.Drawing.Point(408, 245);
            this.Btndivision.Name = "Btndivision";
            this.Btndivision.Size = new System.Drawing.Size(75, 23);
            this.Btndivision.TabIndex = 5;
            this.Btndivision.Text = "division";
            this.Btndivision.UseVisualStyleBackColor = false;
            this.Btndivision.Click += new System.EventHandler(this.Btndivision_Click);
            // 
            // Btnproducto
            // 
            this.Btnproducto.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Btnproducto.ForeColor = System.Drawing.Color.Fuchsia;
            this.Btnproducto.Location = new System.Drawing.Point(408, 291);
            this.Btnproducto.Name = "Btnproducto";
            this.Btnproducto.Size = new System.Drawing.Size(75, 23);
            this.Btnproducto.TabIndex = 6;
            this.Btnproducto.Text = "producto";
            this.Btnproducto.UseVisualStyleBackColor = false;
            this.Btnproducto.Click += new System.EventHandler(this.Btnproducto_Click);
            // 
            // num3
            // 
            this.num3.Location = new System.Drawing.Point(113, 245);
            this.num3.Name = "num3";
            this.num3.Size = new System.Drawing.Size(100, 22);
            this.num3.TabIndex = 7;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.num3);
            this.Controls.Add(this.Btnproducto);
            this.Controls.Add(this.Btndivision);
            this.Controls.Add(this.Btnresta);
            this.Controls.Add(this.Btnsuma);
            this.Controls.Add(this.num2);
            this.Controls.Add(this.num1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox num1;
        private System.Windows.Forms.TextBox num2;
        private System.Windows.Forms.Button Btnsuma;
        private System.Windows.Forms.Button Btnresta;
        private System.Windows.Forms.Button Btndivision;
        private System.Windows.Forms.Button Btnproducto;
        private System.Windows.Forms.TextBox num3;
    }
}