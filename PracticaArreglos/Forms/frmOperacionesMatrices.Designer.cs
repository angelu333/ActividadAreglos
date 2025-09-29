namespace PracticaArreglos.Forms
{
    partial class frmOperacionesMatrices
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
            this.lblMatriz1 = new System.Windows.Forms.Label();
            this.pnlMatriz1 = new System.Windows.Forms.Panel();
            this.lblMatriz2 = new System.Windows.Forms.Label();
            this.pnlMatriz2 = new System.Windows.Forms.Panel();
            this.btnSumar = new System.Windows.Forms.Button();
            this.btnRestar = new System.Windows.Forms.Button();
            this.btnMultiplicar = new System.Windows.Forms.Button();
            this.btnDividir = new System.Windows.Forms.Button();
            this.lblResultadoTitle = new System.Windows.Forms.Label();
            this.pnlResultado = new System.Windows.Forms.Panel();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnEjemplo = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.lblOperacionRealizada = new System.Windows.Forms.Label();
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
            this.lblTitulo.Text = "EJERCICIO 3: OPERACIONES CON MATRICES";
            this.lblTitulo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            // 
            // lblInstrucciones
            // 
            this.lblInstrucciones.Font = new System.Drawing.Font("Arial", 10F);
            this.lblInstrucciones.Location = new System.Drawing.Point(50, 60);
            this.lblInstrucciones.Name = "lblInstrucciones";
            this.lblInstrucciones.Size = new System.Drawing.Size(700, 40);
            this.lblInstrucciones.TabIndex = 1;
            this.lblInstrucciones.Text = "Ingrese los valores directamente en las celdas de cada matriz.\nSeleccione el tamaño de las matrices y la operación que desea realizar.";
            this.lblInstrucciones.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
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
            this.cmbTamaño.Items.AddRange(new object[] { "2x2", "3x3", "2x3", "3x2" });
            this.cmbTamaño.Location = new System.Drawing.Point(130, 118);
            this.cmbTamaño.Name = "cmbTamaño";
            this.cmbTamaño.Size = new System.Drawing.Size(80, 25);
            this.cmbTamaño.TabIndex = 3;
            this.cmbTamaño.SelectedIndex = 0;
            this.cmbTamaño.SelectedIndexChanged += new System.EventHandler(this.cmbTamaño_SelectedIndexChanged);
            // 
            // lblMatriz1
            // 
            this.lblMatriz1.AutoSize = true;
            this.lblMatriz1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblMatriz1.Location = new System.Drawing.Point(50, 160);
            this.lblMatriz1.Name = "lblMatriz1";
            this.lblMatriz1.Size = new System.Drawing.Size(80, 19);
            this.lblMatriz1.TabIndex = 4;
            this.lblMatriz1.Text = "MATRIZ 1:";
            this.lblMatriz1.Anchor = System.Windows.Forms.AnchorStyles.None;
            // 
            // pnlMatriz1
            // 
            this.pnlMatriz1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMatriz1.Location = new System.Drawing.Point(50, 190);
            this.pnlMatriz1.Name = "pnlMatriz1";
            this.pnlMatriz1.Size = new System.Drawing.Size(180, 180);
            this.pnlMatriz1.TabIndex = 5;
            this.pnlMatriz1.Anchor = System.Windows.Forms.AnchorStyles.None;
            // 
            // lblMatriz2
            // 
            this.lblMatriz2.AutoSize = true;
            this.lblMatriz2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblMatriz2.Location = new System.Drawing.Point(260, 160);
            this.lblMatriz2.Name = "lblMatriz2";
            this.lblMatriz2.Size = new System.Drawing.Size(80, 19);
            this.lblMatriz2.TabIndex = 6;
            this.lblMatriz2.Text = "MATRIZ 2:";
            this.lblMatriz2.Anchor = System.Windows.Forms.AnchorStyles.None;
            // 
            // pnlMatriz2
            // 
            this.pnlMatriz2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMatriz2.Location = new System.Drawing.Point(260, 190);
            this.pnlMatriz2.Name = "pnlMatriz2";
            this.pnlMatriz2.Size = new System.Drawing.Size(180, 180);
            this.pnlMatriz2.TabIndex = 7;
            this.pnlMatriz2.Anchor = System.Windows.Forms.AnchorStyles.None;
            // 
            // btnSumar
            // 
            this.btnSumar.BackColor = System.Drawing.Color.LightGreen;
            this.btnSumar.Font = new System.Drawing.Font("Arial", 12F);
            this.btnSumar.Location = new System.Drawing.Point(50, 360);
            this.btnSumar.Name = "btnSumar";
            this.btnSumar.Size = new System.Drawing.Size(100, 35);
            this.btnSumar.TabIndex = 8;
            this.btnSumar.Text = "Sumar";
            this.btnSumar.UseVisualStyleBackColor = false;
            this.btnSumar.Click += new System.EventHandler(this.btnSumar_Click);
            this.btnSumar.Anchor = System.Windows.Forms.AnchorStyles.None;
            // 
            // btnRestar
            // 
            this.btnRestar.BackColor = System.Drawing.Color.LightBlue;
            this.btnRestar.Font = new System.Drawing.Font("Arial", 12F);
            this.btnRestar.Location = new System.Drawing.Point(170, 360);
            this.btnRestar.Name = "btnRestar";
            this.btnRestar.Size = new System.Drawing.Size(100, 35);
            this.btnRestar.TabIndex = 9;
            this.btnRestar.Text = "Restar";
            this.btnRestar.UseVisualStyleBackColor = false;
            this.btnRestar.Click += new System.EventHandler(this.btnRestar_Click);
            this.btnRestar.Anchor = System.Windows.Forms.AnchorStyles.None;
            // 
            // btnMultiplicar
            // 
            this.btnMultiplicar.BackColor = System.Drawing.Color.LightCoral;
            this.btnMultiplicar.Font = new System.Drawing.Font("Arial", 12F);
            this.btnMultiplicar.Location = new System.Drawing.Point(290, 360);
            this.btnMultiplicar.Name = "btnMultiplicar";
            this.btnMultiplicar.Size = new System.Drawing.Size(100, 35);
            this.btnMultiplicar.TabIndex = 10;
            this.btnMultiplicar.Text = "Multiplicar";
            this.btnMultiplicar.UseVisualStyleBackColor = false;
            this.btnMultiplicar.Click += new System.EventHandler(this.btnMultiplicar_Click);
            this.btnMultiplicar.Anchor = System.Windows.Forms.AnchorStyles.None;
            // 
            // btnDividir
            // 
            this.btnDividir.BackColor = System.Drawing.Color.LightYellow;
            this.btnDividir.Font = new System.Drawing.Font("Arial", 12F);
            this.btnDividir.Location = new System.Drawing.Point(410, 360);
            this.btnDividir.Name = "btnDividir";
            this.btnDividir.Size = new System.Drawing.Size(100, 35);
            this.btnDividir.TabIndex = 11;
            this.btnDividir.Text = "Dividir";
            this.btnDividir.UseVisualStyleBackColor = false;
            this.btnDividir.Click += new System.EventHandler(this.btnDividir_Click);
            this.btnDividir.Anchor = System.Windows.Forms.AnchorStyles.None;
            // 
            // lblResultadoTitle
            // 
            this.lblResultadoTitle.AutoSize = true;
            this.lblResultadoTitle.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblResultadoTitle.Location = new System.Drawing.Point(470, 160);
            this.lblResultadoTitle.Name = "lblResultadoTitle";
            this.lblResultadoTitle.Size = new System.Drawing.Size(105, 19);
            this.lblResultadoTitle.TabIndex = 12;
            this.lblResultadoTitle.Text = "RESULTADO:";
            this.lblResultadoTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            // 
            // pnlResultado
            // 
            this.pnlResultado.BackColor = System.Drawing.Color.AliceBlue;
            this.pnlResultado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResultado.Location = new System.Drawing.Point(470, 190);
            this.pnlResultado.Name = "pnlResultado";
            this.pnlResultado.Size = new System.Drawing.Size(180, 180);
            this.pnlResultado.TabIndex = 13;
            this.pnlResultado.Anchor = System.Windows.Forms.AnchorStyles.None;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.LightGray;
            this.btnLimpiar.Font = new System.Drawing.Font("Arial", 12F);
            this.btnLimpiar.Location = new System.Drawing.Point(530, 360);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(100, 35);
            this.btnLimpiar.TabIndex = 14;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            this.btnLimpiar.Anchor = System.Windows.Forms.AnchorStyles.None;
            // 
            // btnEjemplo
            // 
            this.btnEjemplo.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnEjemplo.Font = new System.Drawing.Font("Arial", 12F);
            this.btnEjemplo.Location = new System.Drawing.Point(650, 360);
            this.btnEjemplo.Name = "btnEjemplo";
            this.btnEjemplo.Size = new System.Drawing.Size(100, 35);
            this.btnEjemplo.TabIndex = 15;
            this.btnEjemplo.Text = "Ejemplo";
            this.btnEjemplo.UseVisualStyleBackColor = false;
            this.btnEjemplo.Click += new System.EventHandler(this.btnEjemplo_Click);
            this.btnEjemplo.Anchor = System.Windows.Forms.AnchorStyles.None;
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.Color.LightCoral;
            this.btnCerrar.Font = new System.Drawing.Font("Arial", 12F);
            this.btnCerrar.Location = new System.Drawing.Point(350, 420);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(100, 35);
            this.btnCerrar.TabIndex = 16;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            this.btnCerrar.Anchor = System.Windows.Forms.AnchorStyles.None;
            // 
            // lblOperacionRealizada
            // 
            this.lblOperacionRealizada.AutoSize = true;
            this.lblOperacionRealizada.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblOperacionRealizada.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblOperacionRealizada.Location = new System.Drawing.Point(50, 420);
            this.lblOperacionRealizada.Name = "lblOperacionRealizada";
            this.lblOperacionRealizada.Size = new System.Drawing.Size(173, 19);
            this.lblOperacionRealizada.TabIndex = 17;
            this.lblOperacionRealizada.Text = "Operación realizada: ";
            this.lblOperacionRealizada.Anchor = System.Windows.Forms.AnchorStyles.None;
            // 
            // frmOperacionesMatrices
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.lblOperacionRealizada);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnEjemplo);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.pnlResultado);
            this.Controls.Add(this.lblResultadoTitle);
            this.Controls.Add(this.btnDividir);
            this.Controls.Add(this.btnMultiplicar);
            this.Controls.Add(this.btnRestar);
            this.Controls.Add(this.btnSumar);
            this.Controls.Add(this.pnlMatriz2);
            this.Controls.Add(this.lblMatriz2);
            this.Controls.Add(this.pnlMatriz1);
            this.Controls.Add(this.lblMatriz1);
            this.Controls.Add(this.cmbTamaño);
            this.Controls.Add(this.lblTamaño);
            this.Controls.Add(this.lblInstrucciones);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "frmOperacionesMatrices";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ejercicio 3 - Operaciones con Matrices";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblInstrucciones;
        private System.Windows.Forms.Label lblTamaño;
        private System.Windows.Forms.ComboBox cmbTamaño;
        private System.Windows.Forms.Label lblMatriz1;
        private System.Windows.Forms.Panel pnlMatriz1;
        private System.Windows.Forms.Label lblMatriz2;
        private System.Windows.Forms.Panel pnlMatriz2;
        private System.Windows.Forms.Button btnSumar;
        private System.Windows.Forms.Button btnRestar;
        private System.Windows.Forms.Button btnMultiplicar;
        private System.Windows.Forms.Button btnDividir;
        private System.Windows.Forms.Label lblResultadoTitle;
        private System.Windows.Forms.Panel pnlResultado;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnEjemplo;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Label lblOperacionRealizada;
    }
}