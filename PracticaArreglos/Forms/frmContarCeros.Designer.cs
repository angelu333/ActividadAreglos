namespace PracticaArreglos.Forms
{
    partial class frmContarCeros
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
            this.lblNumeros = new System.Windows.Forms.Label();
            this.txtNumeros = new System.Windows.Forms.TextBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnEjemplo = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.lblArreglo = new System.Windows.Forms.Label();
            this.txtArregloMostrado = new System.Windows.Forms.TextBox();
            this.lblResultadoTitulo = new System.Windows.Forms.Label();
            this.pnlResultados = new System.Windows.Forms.Panel();
            this.lblTotalCeros = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitulo.Location = new System.Drawing.Point(120, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(360, 26);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "EJERCICIO 1: CONTAR CEROS EN ARREGLO";
            this.lblTitulo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            // 
            // lblInstrucciones
            // 
            this.lblInstrucciones.Font = new System.Drawing.Font("Arial", 10F);
            this.lblInstrucciones.Location = new System.Drawing.Point(50, 60);
            this.lblInstrucciones.Name = "lblInstrucciones";
            this.lblInstrucciones.Size = new System.Drawing.Size(500, 50);
            this.lblInstrucciones.TabIndex = 1;
            this.lblInstrucciones.Text = "Ingrese los números del arreglo (uno por línea o separados por comas).\nEl programa contará cuántos ceros aparecen en cada renglón.\nEjemplo: 02576, 00038, 29634";
            // 
            // lblNumeros
            // 
            this.lblNumeros.AutoSize = true;
            this.lblNumeros.Font = new System.Drawing.Font("Arial", 12F);
            this.lblNumeros.Location = new System.Drawing.Point(50, 130);
            this.lblNumeros.Name = "lblNumeros";
            this.lblNumeros.Size = new System.Drawing.Size(78, 18);
            this.lblNumeros.TabIndex = 2;
            this.lblNumeros.Text = "Números:";
            // 
            // txtNumeros
            // 
            this.txtNumeros.Font = new System.Drawing.Font("Courier New", 11F);
            this.txtNumeros.Location = new System.Drawing.Point(150, 128);
            this.txtNumeros.Multiline = true;
            this.txtNumeros.Name = "txtNumeros";
            this.txtNumeros.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNumeros.Size = new System.Drawing.Size(200, 80);
            this.txtNumeros.TabIndex = 3;
            // 
            // btnCalcular
            // 
            this.btnCalcular.BackColor = System.Drawing.Color.LightGreen;
            this.btnCalcular.Font = new System.Drawing.Font("Arial", 12F);
            this.btnCalcular.Location = new System.Drawing.Point(380, 128);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(100, 35);
            this.btnCalcular.TabIndex = 4;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = false;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.LightYellow;
            this.btnLimpiar.Font = new System.Drawing.Font("Arial", 12F);
            this.btnLimpiar.Location = new System.Drawing.Point(380, 173);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(100, 35);
            this.btnLimpiar.TabIndex = 5;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnEjemplo
            // 
            this.btnEjemplo.BackColor = System.Drawing.Color.LightBlue;
            this.btnEjemplo.Font = new System.Drawing.Font("Arial", 12F);
            this.btnEjemplo.Location = new System.Drawing.Point(500, 128);
            this.btnEjemplo.Name = "btnEjemplo";
            this.btnEjemplo.Size = new System.Drawing.Size(100, 35);
            this.btnEjemplo.TabIndex = 6;
            this.btnEjemplo.Text = "Ejemplo";
            this.btnEjemplo.UseVisualStyleBackColor = false;
            this.btnEjemplo.Click += new System.EventHandler(this.btnEjemplo_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.Color.LightCoral;
            this.btnCerrar.Font = new System.Drawing.Font("Arial", 12F);
            this.btnCerrar.Location = new System.Drawing.Point(500, 173);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(100, 35);
            this.btnCerrar.TabIndex = 7;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // lblArreglo
            // 
            this.lblArreglo.AutoSize = true;
            this.lblArreglo.Font = new System.Drawing.Font("Arial", 12F);
            this.lblArreglo.Location = new System.Drawing.Point(50, 230);
            this.lblArreglo.Name = "lblArreglo";
            this.lblArreglo.Size = new System.Drawing.Size(66, 18);
            this.lblArreglo.TabIndex = 8;
            this.lblArreglo.Text = "Arreglo:";
            // 
            // txtArregloMostrado
            // 
            this.txtArregloMostrado.Font = new System.Drawing.Font("Courier New", 11F);
            this.txtArregloMostrado.Location = new System.Drawing.Point(150, 228);
            this.txtArregloMostrado.Name = "txtArregloMostrado";
            this.txtArregloMostrado.ReadOnly = true;
            this.txtArregloMostrado.Size = new System.Drawing.Size(450, 24);
            this.txtArregloMostrado.TabIndex = 9;
            this.txtArregloMostrado.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // lblResultadoTitulo
            // 
            this.lblResultadoTitulo.AutoSize = true;
            this.lblResultadoTitulo.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblResultadoTitulo.Location = new System.Drawing.Point(50, 270);
            this.lblResultadoTitulo.Name = "lblResultadoTitulo";
            this.lblResultadoTitulo.Size = new System.Drawing.Size(180, 19);
            this.lblResultadoTitulo.TabIndex = 10;
            this.lblResultadoTitulo.Text = "CONTEO DE CEROS:";
            // 
            // pnlResultados
            // 
            this.pnlResultados.BackColor = System.Drawing.Color.AliceBlue;
            this.pnlResultados.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResultados.Location = new System.Drawing.Point(50, 300);
            this.pnlResultados.Name = "pnlResultados";
            this.pnlResultados.Size = new System.Drawing.Size(550, 150);
            this.pnlResultados.TabIndex = 11;
            this.pnlResultados.AutoScroll = true;
            this.pnlResultados.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // lblTotalCeros
            // 
            this.lblTotalCeros.AutoSize = true;
            this.lblTotalCeros.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalCeros.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTotalCeros.Location = new System.Drawing.Point(50, 470);
            this.lblTotalCeros.Name = "lblTotalCeros";
            this.lblTotalCeros.Size = new System.Drawing.Size(200, 19);
            this.lblTotalCeros.TabIndex = 12;
            this.lblTotalCeros.Text = "Total de ceros: 0";
            // 
            // frmContarCeros
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(650, 520);
            this.Controls.Add(this.lblTotalCeros);
            this.Controls.Add(this.pnlResultados);
            this.Controls.Add(this.lblResultadoTitulo);
            this.Controls.Add(this.txtArregloMostrado);
            this.Controls.Add(this.lblArreglo);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnEjemplo);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.txtNumeros);
            this.Controls.Add(this.lblNumeros);
            this.Controls.Add(this.lblInstrucciones);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new System.Drawing.Size(650, 520);
            this.Name = "frmContarCeros";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ejercicio 1 - Contar Ceros en Arreglo";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblInstrucciones;
        private System.Windows.Forms.Label lblNumeros;
        private System.Windows.Forms.TextBox txtNumeros;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnEjemplo;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Label lblArreglo;
        private System.Windows.Forms.TextBox txtArregloMostrado;
        private System.Windows.Forms.Label lblResultadoTitulo;
        private System.Windows.Forms.Panel pnlResultados;
        private System.Windows.Forms.Label lblTotalCeros;
    }
}