namespace calculadora
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.Ususario = new System.Windows.Forms.Label();
            this.Lbl2 = new System.Windows.Forms.Label();
            this.textuser1 = new System.Windows.Forms.TextBox();
            this.textconclave = new System.Windows.Forms.TextBox();
            this.Btningresar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Ususario
            // 
            this.Ususario.AutoSize = true;
            this.Ususario.Location = new System.Drawing.Point(105, 103);
            this.Ususario.Name = "Ususario";
            this.Ususario.Size = new System.Drawing.Size(51, 16);
            this.Ususario.TabIndex = 0;
            this.Ususario.Text = "usuario";
            // 
            // Lbl2
            // 
            this.Lbl2.AutoSize = true;
            this.Lbl2.Location = new System.Drawing.Point(105, 146);
            this.Lbl2.Name = "Lbl2";
            this.Lbl2.Size = new System.Drawing.Size(74, 16);
            this.Lbl2.TabIndex = 1;
            this.Lbl2.Text = "contraseña";
            // 
            // textuser1
            // 
            this.textuser1.Location = new System.Drawing.Point(257, 103);
            this.textuser1.Name = "textuser1";
            this.textuser1.Size = new System.Drawing.Size(100, 22);
            this.textuser1.TabIndex = 2;
            // 
            // textconclave
            // 
            this.textconclave.Location = new System.Drawing.Point(257, 174);
            this.textconclave.Name = "textconclave";
            this.textconclave.Size = new System.Drawing.Size(100, 22);
            this.textconclave.TabIndex = 3;
            // 
            // Btningresar
            // 
            this.Btningresar.Location = new System.Drawing.Point(479, 146);
            this.Btningresar.Name = "Btningresar";
            this.Btningresar.Size = new System.Drawing.Size(75, 23);
            this.Btningresar.TabIndex = 4;
            this.Btningresar.Text = "ingresar";
            this.Btningresar.UseVisualStyleBackColor = true;
            this.Btningresar.Click += new System.EventHandler(this.Btningresar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Btningresar);
            this.Controls.Add(this.textconclave);
            this.Controls.Add(this.textuser1);
            this.Controls.Add(this.Lbl2);
            this.Controls.Add(this.Ususario);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Ususario;
        private System.Windows.Forms.Label Lbl2;
        private System.Windows.Forms.TextBox textuser1;
        private System.Windows.Forms.TextBox textconclave;
        private System.Windows.Forms.Button Btningresar;
    }
}

