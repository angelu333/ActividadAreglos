namespace PracticaArreglos.Forms
{
    partial class frmCalculo5x10
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblInstrucciones = new System.Windows.Forms.Label();
            this.lblMinimo = new System.Windows.Forms.Label();
            this.txtMinimo = new System.Windows.Forms.TextBox();
            this.lblMaximo = new System.Windows.Forms.Label();
            this.txtMaximo = new System.Windows.Forms.TextBox();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnEjemplo = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.lblResultado = new System.Windows.Forms.Label();
            this.pnlMatriz = new System.Windows.Forms.Panel();
            this.pnlArreglos = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitulo.Location = new System.Drawing.Point(150, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(400, 26);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "EJERCICIO 5: CÁLCULO MATRIZ 5x10";
            this.lblTitulo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            // 
            // lblInstrucciones
            // 
            this.lblInstrucciones.Font = new System.Drawing.Font("Arial", 10F);
            this.lblInstrucciones.Location = new System.Drawing.Point(50, 60);
            this.lblInstrucciones.Name = "lblInstrucciones";
            this.lblInstrucciones.Size = new System.Drawing.Size(600, 40);
            this.lblInstrucciones.TabIndex = 1;
            this.lblInstrucciones.Text = "Llena una matriz de 5×10 con números aleatorios. Calcula la suma y el promedio por cada fila y por cada columna.\nIngresa el rango de números aleatorios y presiona Generar.";
            // 
            // lblMinimo
            // 
            this.lblMinimo.AutoSize = true;
            this.lblMinimo.Font = new System.Drawing.Font("Arial", 12F);
            this.lblMinimo.Location = new System.Drawing.Point(50, 120);
            this.lblMinimo.Name = "lblMinimo";
            this.lblMinimo.Size = new System.Drawing.Size(60, 18);
            this.lblMinimo.TabIndex = 2;
            this.lblMinimo.Text = "Mínimo:";
            // 
            // txtMinimo
            // 
            this.txtMinimo.Font = new System.Drawing.Font("Arial", 12F);
            this.txtMinimo.Location = new System.Drawing.Point(120, 118);
            this.txtMinimo.Name = "txtMinimo";
            this.txtMinimo.Size = new System.Drawing.Size(80, 26);
            this.txtMinimo.TabIndex = 3;
            // 
            // lblMaximo
            // 
            this.lblMaximo.AutoSize = true;
            this.lblMaximo.Font = new System.Drawing.Font("Arial", 12F);
            this.lblMaximo.Location = new System.Drawing.Point(220, 120);
            this.lblMaximo.Name = "lblMaximo";
            this.lblMaximo.Size = new System.Drawing.Size(65, 18);
            this.lblMaximo.TabIndex = 4;
            this.lblMaximo.Text = "Máximo:";
            // 
            // txtMaximo
            // 
            this.txtMaximo.Font = new System.Drawing.Font("Arial", 12F);
            this.txtMaximo.Location = new System.Drawing.Point(290, 118);
            this.txtMaximo.Name = "txtMaximo";
            this.txtMaximo.Size = new System.Drawing.Size(80, 26);
            this.txtMaximo.TabIndex = 5;
            // 
            // btnGenerar
            // 
            this.btnGenerar.BackColor = System.Drawing.Color.LightGreen;
            this.btnGenerar.Font = new System.Drawing.Font("Arial", 12F);
            this.btnGenerar.Location = new System.Drawing.Point(400, 115);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(100, 35);
            this.btnGenerar.TabIndex = 6;
            this.btnGenerar.Text = "Generar";
            this.btnGenerar.UseVisualStyleBackColor = false;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.LightYellow;
            this.btnLimpiar.Font = new System.Drawing.Font("Arial", 12F);
            this.btnLimpiar.Location = new System.Drawing.Point(520, 115);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(100, 35);
            this.btnLimpiar.TabIndex = 7;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnEjemplo
            // 
            this.btnEjemplo.BackColor = System.Drawing.Color.LightBlue;
            this.btnEjemplo.Font = new System.Drawing.Font("Arial", 12F);
            this.btnEjemplo.Location = new System.Drawing.Point(640, 115);
            this.btnEjemplo.Name = "btnEjemplo";
            this.btnEjemplo.Size = new System.Drawing.Size(100, 35);
            this.btnEjemplo.TabIndex = 8;
            this.btnEjemplo.Text = "Ejemplo";
            this.btnEjemplo.UseVisualStyleBackColor = false;
            this.btnEjemplo.Click += new System.EventHandler(this.btnEjemplo_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.Color.LightCoral;
            this.btnCerrar.Font = new System.Drawing.Font("Arial", 12F);
            this.btnCerrar.Location = new System.Drawing.Point(350, 500);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(100, 35);
            this.btnCerrar.TabIndex = 9;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblResultado.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblResultado.Location = new System.Drawing.Point(50, 170);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(100, 19);
            this.lblResultado.TabIndex = 10;
            this.lblResultado.Text = "Resultado: ";
            // 
            // pnlMatriz
            // 
            this.pnlMatriz.BackColor = System.Drawing.Color.AliceBlue;
            this.pnlMatriz.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMatriz.Location = new System.Drawing.Point(50, 200);
            this.pnlMatriz.Name = "pnlMatriz";
            this.pnlMatriz.Size = new System.Drawing.Size(400, 200);
            this.pnlMatriz.TabIndex = 11;
            this.pnlMatriz.AutoScroll = true;
            // 
            // pnlArreglos
            // 
            this.pnlArreglos.BackColor = System.Drawing.Color.LightYellow;
            this.pnlArreglos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlArreglos.Location = new System.Drawing.Point(470, 200);
            this.pnlArreglos.Name = "pnlArreglos";
            this.pnlArreglos.Size = new System.Drawing.Size(650, 200);
            this.pnlArreglos.TabIndex = 12;
            this.pnlArreglos.AutoScroll = true;
            this.pnlArreglos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right))); 
            // 
            // frmCalculo5x10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1200, 550);
            this.Controls.Add(this.pnlArreglos);
            this.Controls.Add(this.pnlMatriz);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnEjemplo);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnGenerar);
            this.Controls.Add(this.txtMaximo);
            this.Controls.Add(this.lblMaximo);
            this.Controls.Add(this.txtMinimo);
            this.Controls.Add(this.lblMinimo);
            this.Controls.Add(this.lblInstrucciones);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new System.Drawing.Size(1200, 550);
            this.Name = "frmCalculo5x10";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ejercicio 5 - Cálculo Matriz 5x10";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblInstrucciones;
        private System.Windows.Forms.Label lblMinimo;
        private System.Windows.Forms.TextBox txtMinimo;
        private System.Windows.Forms.Label lblMaximo;
        private System.Windows.Forms.TextBox txtMaximo;
        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnEjemplo;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Panel pnlMatriz;
        private System.Windows.Forms.Panel pnlArreglos;
    }
}