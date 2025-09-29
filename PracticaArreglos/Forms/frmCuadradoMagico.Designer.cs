namespace PracticaArreglos.Forms
{
    partial class frmCuadradoMagico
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
            this.lblTamaño = new System.Windows.Forms.Label();
            this.cmbTamaño = new System.Windows.Forms.ComboBox();
            this.pnlMatriz = new System.Windows.Forms.Panel();
            this.btnVerificar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnEjemplo = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.lblResultado = new System.Windows.Forms.Label();
            this.lblSumasTitle = new System.Windows.Forms.Label();
            this.pnlSumas = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitulo.Location = new System.Drawing.Point(200, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(300, 26);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "EJERCICIO 2: CUADRADO MÁGICO";
            this.lblTitulo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            // 
            // lblInstrucciones
            // 
            this.lblInstrucciones.Font = new System.Drawing.Font("Arial", 10F);
            this.lblInstrucciones.Location = new System.Drawing.Point(50, 60);
            this.lblInstrucciones.Name = "lblInstrucciones";
            this.lblInstrucciones.Size = new System.Drawing.Size(600, 40);
            this.lblInstrucciones.TabIndex = 1;
            this.lblInstrucciones.Text = "Un cuadrado mágico es una matriz donde la suma de cada fila, columna y diagonal es igual.\nIngrese los números en la matriz y presione Verificar.";
            // 
            // lblTamaño
            // 
            this.lblTamaño.AutoSize = true;
            this.lblTamaño.Font = new System.Drawing.Font("Arial", 12F);
            this.lblTamaño.Location = new System.Drawing.Point(50, 120);
            this.lblTamaño.Name = "lblTamaño";
            this.lblTamaño.Size = new System.Drawing.Size(70, 18);
            this.lblTamaño.TabIndex = 2;
            this.lblTamaño.Text = "Tamaño:";
            // 
            // cmbTamaño
            // 
            this.cmbTamaño.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTamaño.Font = new System.Drawing.Font("Arial", 11F);
            this.cmbTamaño.FormattingEnabled = true;
            this.cmbTamaño.Items.AddRange(new object[] { "3", "4", "5" });
            this.cmbTamaño.Location = new System.Drawing.Point(130, 118);
            this.cmbTamaño.Name = "cmbTamaño";
            this.cmbTamaño.Size = new System.Drawing.Size(60, 25);
            this.cmbTamaño.TabIndex = 3;
            this.cmbTamaño.SelectedIndex = 0;
            this.cmbTamaño.SelectedIndexChanged += new System.EventHandler(this.cmbTamaño_SelectedIndexChanged);
            // 
            // pnlMatriz
            // 
            this.pnlMatriz.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMatriz.Location = new System.Drawing.Point(50, 160);
            this.pnlMatriz.Name = "pnlMatriz";
            this.pnlMatriz.Size = new System.Drawing.Size(200, 200);
            this.pnlMatriz.TabIndex = 4;
            // 
            // btnVerificar
            // 
            this.btnVerificar.BackColor = System.Drawing.Color.LightGreen;
            this.btnVerificar.Font = new System.Drawing.Font("Arial", 12F);
            this.btnVerificar.Location = new System.Drawing.Point(300, 160);
            this.btnVerificar.Name = "btnVerificar";
            this.btnVerificar.Size = new System.Drawing.Size(100, 35);
            this.btnVerificar.TabIndex = 5;
            this.btnVerificar.Text = "Verificar";
            this.btnVerificar.UseVisualStyleBackColor = false;
            this.btnVerificar.Click += new System.EventHandler(this.btnVerificar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.LightYellow;
            this.btnLimpiar.Font = new System.Drawing.Font("Arial", 12F);
            this.btnLimpiar.Location = new System.Drawing.Point(300, 210);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(100, 35);
            this.btnLimpiar.TabIndex = 6;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnEjemplo
            // 
            this.btnEjemplo.BackColor = System.Drawing.Color.LightBlue;
            this.btnEjemplo.Font = new System.Drawing.Font("Arial", 12F);
            this.btnEjemplo.Location = new System.Drawing.Point(300, 260);
            this.btnEjemplo.Name = "btnEjemplo";
            this.btnEjemplo.Size = new System.Drawing.Size(100, 35);
            this.btnEjemplo.TabIndex = 7;
            this.btnEjemplo.Text = "Ejemplo";
            this.btnEjemplo.UseVisualStyleBackColor = false;
            this.btnEjemplo.Click += new System.EventHandler(this.btnEjemplo_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.Color.LightCoral;
            this.btnCerrar.Font = new System.Drawing.Font("Arial", 12F);
            this.btnCerrar.Location = new System.Drawing.Point(300, 310);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(100, 35);
            this.btnCerrar.TabIndex = 8;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblResultado.Location = new System.Drawing.Point(50, 380);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(108, 22);
            this.lblResultado.TabIndex = 9;
            this.lblResultado.Text = "Resultado: ";
            // 
            // lblSumasTitle
            // 
            this.lblSumasTitle.AutoSize = true;
            this.lblSumasTitle.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblSumasTitle.Location = new System.Drawing.Point(450, 160);
            this.lblSumasTitle.Name = "lblSumasTitle";
            this.lblSumasTitle.Size = new System.Drawing.Size(150, 19);
            this.lblSumasTitle.TabIndex = 10;
            this.lblSumasTitle.Text = "VERIFICACIÓN:";
            // 
            // pnlSumas
            // 
            this.pnlSumas.BackColor = System.Drawing.Color.AliceBlue;
            this.pnlSumas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSumas.Location = new System.Drawing.Point(450, 190);
            this.pnlSumas.Name = "pnlSumas";
            this.pnlSumas.Size = new System.Drawing.Size(250, 200);
            this.pnlSumas.TabIndex = 11;
            this.pnlSumas.AutoScroll = true;
            this.pnlSumas.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // frmCuadradoMagico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(750, 450);
            this.Controls.Add(this.pnlSumas);
            this.Controls.Add(this.lblSumasTitle);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnEjemplo);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnVerificar);
            this.Controls.Add(this.pnlMatriz);
            this.Controls.Add(this.cmbTamaño);
            this.Controls.Add(this.lblTamaño);
            this.Controls.Add(this.lblInstrucciones);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new System.Drawing.Size(720, 450);
            this.Name = "frmCuadradoMagico";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ejercicio 2 - Cuadrado Mágico";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblInstrucciones;
        private System.Windows.Forms.Label lblTamaño;
        private System.Windows.Forms.ComboBox cmbTamaño;
        private System.Windows.Forms.Panel pnlMatriz;
        private System.Windows.Forms.Button btnVerificar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnEjemplo;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Label lblSumasTitle;
        private System.Windows.Forms.Panel pnlSumas;
    }
}