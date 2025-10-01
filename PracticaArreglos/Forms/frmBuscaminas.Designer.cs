namespace PracticaArreglos.Forms
{
    partial class frmBuscaminas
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.grpConfiguracion = new System.Windows.Forms.GroupBox();
            this.btnEjemplo = new System.Windows.Forms.Button();
            this.btnCrearTablero = new System.Windows.Forms.Button();
            this.numMinas = new System.Windows.Forms.NumericUpDown();
            this.lblMinas = new System.Windows.Forms.Label();
            this.numColumnas = new System.Windows.Forms.NumericUpDown();
            this.lblColumnas = new System.Windows.Forms.Label();
            this.numFilas = new System.Windows.Forms.NumericUpDown();
            this.lblFilas = new System.Windows.Forms.Label();
            this.grpTablero = new System.Windows.Forms.GroupBox();
            this.dgvTablero = new System.Windows.Forms.DataGridView();
            this.grpResultados = new System.Windows.Forms.GroupBox();
            this.txtEstadisticas = new System.Windows.Forms.TextBox();
            this.lblEstadisticas = new System.Windows.Forms.Label();
            this.txtTableroCompleto = new System.Windows.Forms.TextBox();
            this.lblTableroCompleto = new System.Windows.Forms.Label();
            this.btnMostrarTablero = new System.Windows.Forms.Button();
            this.btnExplicacion = new System.Windows.Forms.Button();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.grpConfiguracion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMinas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numColumnas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFilas)).BeginInit();
            this.grpTablero.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTablero)).BeginInit();
            this.grpResultados.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitulo.ForeColor = System.Drawing.Color.DarkRed;
            this.lblTitulo.Location = new System.Drawing.Point(12, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(200, 26);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Lógica Buscaminas";
            // 
            // grpConfiguracion
            // 
            this.grpConfiguracion.Controls.Add(this.btnEjemplo);
            this.grpConfiguracion.Controls.Add(this.btnCrearTablero);
            this.grpConfiguracion.Controls.Add(this.numMinas);
            this.grpConfiguracion.Controls.Add(this.lblMinas);
            this.grpConfiguracion.Controls.Add(this.numColumnas);
            this.grpConfiguracion.Controls.Add(this.lblColumnas);
            this.grpConfiguracion.Controls.Add(this.numFilas);
            this.grpConfiguracion.Controls.Add(this.lblFilas);
            this.grpConfiguracion.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpConfiguracion.Location = new System.Drawing.Point(12, 50);
            this.grpConfiguracion.Name = "grpConfiguracion";
            this.grpConfiguracion.Size = new System.Drawing.Size(500, 80);
            this.grpConfiguracion.TabIndex = 1;
            this.grpConfiguracion.TabStop = false;
            this.grpConfiguracion.Text = "Configuración del Tablero";
            // 
            // btnEjemplo
            // 
            this.btnEjemplo.BackColor = System.Drawing.Color.LightGreen;
            this.btnEjemplo.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnEjemplo.Location = new System.Drawing.Point(400, 50);
            this.btnEjemplo.Name = "btnEjemplo";
            this.btnEjemplo.Size = new System.Drawing.Size(90, 25);
            this.btnEjemplo.TabIndex = 7;
            this.btnEjemplo.Text = "Ejemplo 8x8";
            this.btnEjemplo.UseVisualStyleBackColor = false;
            this.btnEjemplo.Click += new System.EventHandler(this.btnEjemplo_Click);
            // 
            // btnCrearTablero
            // 
            this.btnCrearTablero.BackColor = System.Drawing.Color.LightBlue;
            this.btnCrearTablero.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCrearTablero.Location = new System.Drawing.Point(15, 50);
            this.btnCrearTablero.Name = "btnCrearTablero";
            this.btnCrearTablero.Size = new System.Drawing.Size(100, 25);
            this.btnCrearTablero.TabIndex = 6;
            this.btnCrearTablero.Text = "Crear Tablero";
            this.btnCrearTablero.UseVisualStyleBackColor = false;
            this.btnCrearTablero.Click += new System.EventHandler(this.btnCrearTablero_Click);
            // 
            // numMinas
            // 
            this.numMinas.Location = new System.Drawing.Point(350, 25);
            this.numMinas.Name = "numMinas";
            this.numMinas.Size = new System.Drawing.Size(60, 23);
            this.numMinas.TabIndex = 5;
            // 
            // lblMinas
            // 
            this.lblMinas.AutoSize = true;
            this.lblMinas.Location = new System.Drawing.Point(300, 27);
            this.lblMinas.Name = "lblMinas";
            this.lblMinas.Size = new System.Drawing.Size(50, 16);
            this.lblMinas.TabIndex = 4;
            this.lblMinas.Text = "Minas:";
            // 
            // numColumnas
            // 
            this.numColumnas.Location = new System.Drawing.Point(240, 25);
            this.numColumnas.Name = "numColumnas";
            this.numColumnas.Size = new System.Drawing.Size(50, 23);
            this.numColumnas.TabIndex = 3;
            this.numColumnas.ValueChanged += new System.EventHandler(this.numColumnas_ValueChanged);
            // 
            // lblColumnas
            // 
            this.lblColumnas.AutoSize = true;
            this.lblColumnas.Location = new System.Drawing.Point(170, 27);
            this.lblColumnas.Name = "lblColumnas";
            this.lblColumnas.Size = new System.Drawing.Size(70, 16);
            this.lblColumnas.TabIndex = 2;
            this.lblColumnas.Text = "Columnas:";
            // 
            // numFilas
            // 
            this.numFilas.Location = new System.Drawing.Point(90, 25);
            this.numFilas.Name = "numFilas";
            this.numFilas.Size = new System.Drawing.Size(50, 23);
            this.numFilas.TabIndex = 1;
            this.numFilas.ValueChanged += new System.EventHandler(this.numFilas_ValueChanged);
            // 
            // lblFilas
            // 
            this.lblFilas.AutoSize = true;
            this.lblFilas.Location = new System.Drawing.Point(15, 27);
            this.lblFilas.Name = "lblFilas";
            this.lblFilas.Size = new System.Drawing.Size(45, 16);
            this.lblFilas.TabIndex = 0;
            this.lblFilas.Text = "Filas:";
            // 
            // grpTablero
            // 
            this.grpTablero.Controls.Add(this.dgvTablero);
            this.grpTablero.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpTablero.Location = new System.Drawing.Point(12, 145);
            this.grpTablero.Name = "grpTablero";
            this.grpTablero.Size = new System.Drawing.Size(500, 300);
            this.grpTablero.TabIndex = 2;
            this.grpTablero.TabStop = false;
            this.grpTablero.Text = "Tablero de Buscaminas";
            // 
            // dgvTablero
            // 
            this.dgvTablero.AllowUserToAddRows = false;
            this.dgvTablero.AllowUserToDeleteRows = false;
            this.dgvTablero.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTablero.Location = new System.Drawing.Point(15, 25);
            this.dgvTablero.Name = "dgvTablero";
            this.dgvTablero.ReadOnly = true;
            this.dgvTablero.RowHeadersWidth = 50;
            this.dgvTablero.Size = new System.Drawing.Size(470, 260);
            this.dgvTablero.TabIndex = 0;
            // 
            // grpResultados
            // 
            this.grpResultados.Controls.Add(this.txtEstadisticas);
            this.grpResultados.Controls.Add(this.lblEstadisticas);
            this.grpResultados.Controls.Add(this.txtTableroCompleto);
            this.grpResultados.Controls.Add(this.lblTableroCompleto);
            this.grpResultados.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpResultados.Location = new System.Drawing.Point(530, 50);
            this.grpResultados.Name = "grpResultados";
            this.grpResultados.Size = new System.Drawing.Size(350, 395);
            this.grpResultados.TabIndex = 3;
            this.grpResultados.TabStop = false;
            this.grpResultados.Text = "Resultados y Estadísticas";
            // 
            // txtEstadisticas
            // 
            this.txtEstadisticas.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtEstadisticas.Location = new System.Drawing.Point(15, 50);
            this.txtEstadisticas.Multiline = true;
            this.txtEstadisticas.Name = "txtEstadisticas";
            this.txtEstadisticas.ReadOnly = true;
            this.txtEstadisticas.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtEstadisticas.Size = new System.Drawing.Size(320, 80);
            this.txtEstadisticas.TabIndex = 3;
            // 
            // lblEstadisticas
            // 
            this.lblEstadisticas.AutoSize = true;
            this.lblEstadisticas.Location = new System.Drawing.Point(15, 30);
            this.lblEstadisticas.Name = "lblEstadisticas";
            this.lblEstadisticas.Size = new System.Drawing.Size(85, 16);
            this.lblEstadisticas.TabIndex = 2;
            this.lblEstadisticas.Text = "Estadísticas:";
            // 
            // txtTableroCompleto
            // 
            this.txtTableroCompleto.Font = new System.Drawing.Font("Consolas", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtTableroCompleto.Location = new System.Drawing.Point(15, 180);
            this.txtTableroCompleto.Multiline = true;
            this.txtTableroCompleto.Name = "txtTableroCompleto";
            this.txtTableroCompleto.ReadOnly = true;
            this.txtTableroCompleto.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtTableroCompleto.Size = new System.Drawing.Size(320, 200);
            this.txtTableroCompleto.TabIndex = 1;
            // 
            // lblTableroCompleto
            // 
            this.lblTableroCompleto.AutoSize = true;
            this.lblTableroCompleto.Location = new System.Drawing.Point(15, 160);
            this.lblTableroCompleto.Name = "lblTableroCompleto";
            this.lblTableroCompleto.Size = new System.Drawing.Size(120, 16);
            this.lblTableroCompleto.TabIndex = 0;
            this.lblTableroCompleto.Text = "Tablero Completo:";
            // 
            // btnMostrarTablero
            // 
            this.btnMostrarTablero.BackColor = System.Drawing.Color.LightYellow;
            this.btnMostrarTablero.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnMostrarTablero.Location = new System.Drawing.Point(130, 50);
            this.btnMostrarTablero.Name = "btnMostrarTablero";
            this.btnMostrarTablero.Size = new System.Drawing.Size(100, 25);
            this.btnMostrarTablero.TabIndex = 8;
            this.btnMostrarTablero.Text = "Ver Tablero";
            this.btnMostrarTablero.UseVisualStyleBackColor = false;
            this.btnMostrarTablero.Click += new System.EventHandler(this.btnMostrarTablero_Click);
            // 
            // btnExplicacion
            // 
            this.btnExplicacion.BackColor = System.Drawing.Color.LightCyan;
            this.btnExplicacion.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnExplicacion.Location = new System.Drawing.Point(240, 50);
            this.btnExplicacion.Name = "btnExplicacion";
            this.btnExplicacion.Size = new System.Drawing.Size(100, 25);
            this.btnExplicacion.TabIndex = 9;
            this.btnExplicacion.Text = "Explicación";
            this.btnExplicacion.UseVisualStyleBackColor = false;
            this.btnExplicacion.Click += new System.EventHandler(this.btnExplicacion_Click);
            // 
            // btnCalcular
            // 
            this.btnCalcular.BackColor = System.Drawing.Color.Gold;
            this.btnCalcular.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCalcular.Location = new System.Drawing.Point(12, 460);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(120, 40);
            this.btnCalcular.TabIndex = 4;
            this.btnCalcular.Text = "GENERAR";
            this.btnCalcular.UseVisualStyleBackColor = false;
            this.btnCalcular.Click += new System.EventHandler(this.btnCrearTablero_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.LightCoral;
            this.btnLimpiar.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnLimpiar.Location = new System.Drawing.Point(150, 460);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(100, 40);
            this.btnLimpiar.TabIndex = 5;
            this.btnLimpiar.Text = "LIMPIAR";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.Color.Salmon;
            this.btnCerrar.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCerrar.Location = new System.Drawing.Point(780, 460);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(100, 40);
            this.btnCerrar.TabIndex = 6;
            this.btnCerrar.Text = "CERRAR";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // frmBuscaminas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(900, 520);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.btnExplicacion);
            this.Controls.Add(this.btnMostrarTablero);
            this.Controls.Add(this.grpResultados);
            this.Controls.Add(this.grpTablero);
            this.Controls.Add(this.grpConfiguracion);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmBuscaminas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ejercicio 8 - Lógica de Buscaminas";
            this.grpConfiguracion.ResumeLayout(false);
            this.grpConfiguracion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMinas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numColumnas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFilas)).EndInit();
            this.grpTablero.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTablero)).EndInit();
            this.grpResultados.ResumeLayout(false);
            this.grpResultados.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox grpConfiguracion;
        private System.Windows.Forms.NumericUpDown numMinas;
        private System.Windows.Forms.Label lblMinas;
        private System.Windows.Forms.NumericUpDown numColumnas;
        private System.Windows.Forms.Label lblColumnas;
        private System.Windows.Forms.NumericUpDown numFilas;
        private System.Windows.Forms.Label lblFilas;
        private System.Windows.Forms.Button btnEjemplo;
        private System.Windows.Forms.Button btnCrearTablero;
        private System.Windows.Forms.GroupBox grpTablero;
        private System.Windows.Forms.DataGridView dgvTablero;
        private System.Windows.Forms.GroupBox grpResultados;
        private System.Windows.Forms.TextBox txtEstadisticas;
        private System.Windows.Forms.Label lblEstadisticas;
        private System.Windows.Forms.TextBox txtTableroCompleto;
        private System.Windows.Forms.Label lblTableroCompleto;
        private System.Windows.Forms.Button btnMostrarTablero;
        private System.Windows.Forms.Button btnExplicacion;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnCerrar;
    }
}
