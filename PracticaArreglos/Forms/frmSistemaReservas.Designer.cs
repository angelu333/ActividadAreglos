namespace PracticaArreglos.Forms
{
    partial class frmSistemaReservas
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
            this.btnCrearSala = new System.Windows.Forms.Button();
            this.numColumnas = new System.Windows.Forms.NumericUpDown();
            this.lblColumnas = new System.Windows.Forms.Label();
            this.numFilas = new System.Windows.Forms.NumericUpDown();
            this.lblFilas = new System.Windows.Forms.Label();
            this.grpAsientos = new System.Windows.Forms.GroupBox();
            this.dgvAsientos = new System.Windows.Forms.DataGridView();
            this.grpReservas = new System.Windows.Forms.GroupBox();
            this.btnVerificarAsiento = new System.Windows.Forms.Button();
            this.btnReservarConsecutivos = new System.Windows.Forms.Button();
            this.btnLiberarAsiento = new System.Windows.Forms.Button();
            this.btnReservarAsiento = new System.Windows.Forms.Button();
            this.numCantidadAsientos = new System.Windows.Forms.NumericUpDown();
            this.lblCantidadAsientos = new System.Windows.Forms.Label();
            this.numColumnaReserva = new System.Windows.Forms.NumericUpDown();
            this.lblColumnaReserva = new System.Windows.Forms.Label();
            this.numFilaReserva = new System.Windows.Forms.NumericUpDown();
            this.lblFilaReserva = new System.Windows.Forms.Label();
            this.grpResultados = new System.Windows.Forms.GroupBox();
            this.txtSalaCompleta = new System.Windows.Forms.TextBox();
            this.lblSalaCompleta = new System.Windows.Forms.Label();
            this.txtEstadisticas = new System.Windows.Forms.TextBox();
            this.lblEstadisticas = new System.Windows.Forms.Label();
            this.txtResultado = new System.Windows.Forms.TextBox();
            this.lblResultado = new System.Windows.Forms.Label();
            this.btnMostrarSala = new System.Windows.Forms.Button();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.grpConfiguracion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numColumnas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFilas)).BeginInit();
            this.grpAsientos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAsientos)).BeginInit();
            this.grpReservas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidadAsientos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numColumnaReserva)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFilaReserva)).BeginInit();
            this.grpResultados.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitulo.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTitulo.Location = new System.Drawing.Point(12, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(280, 26);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Sistema de Reserva de Asientos";
            // 
            // grpConfiguracion
            // 
            this.grpConfiguracion.Controls.Add(this.btnEjemplo);
            this.grpConfiguracion.Controls.Add(this.btnCrearSala);
            this.grpConfiguracion.Controls.Add(this.numColumnas);
            this.grpConfiguracion.Controls.Add(this.lblColumnas);
            this.grpConfiguracion.Controls.Add(this.numFilas);
            this.grpConfiguracion.Controls.Add(this.lblFilas);
            this.grpConfiguracion.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpConfiguracion.Location = new System.Drawing.Point(12, 50);
            this.grpConfiguracion.Name = "grpConfiguracion";
            this.grpConfiguracion.Size = new System.Drawing.Size(400, 80);
            this.grpConfiguracion.TabIndex = 1;
            this.grpConfiguracion.TabStop = false;
            this.grpConfiguracion.Text = "Configuración de la Sala";
            // 
            // btnEjemplo
            // 
            this.btnEjemplo.BackColor = System.Drawing.Color.LightGreen;
            this.btnEjemplo.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnEjemplo.Location = new System.Drawing.Point(300, 50);
            this.btnEjemplo.Name = "btnEjemplo";
            this.btnEjemplo.Size = new System.Drawing.Size(90, 25);
            this.btnEjemplo.TabIndex = 5;
            this.btnEjemplo.Text = "Ejemplo";
            this.btnEjemplo.UseVisualStyleBackColor = false;
            this.btnEjemplo.Click += new System.EventHandler(this.btnEjemplo_Click);
            // 
            // btnCrearSala
            // 
            this.btnCrearSala.BackColor = System.Drawing.Color.LightBlue;
            this.btnCrearSala.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCrearSala.Location = new System.Drawing.Point(15, 50);
            this.btnCrearSala.Name = "btnCrearSala";
            this.btnCrearSala.Size = new System.Drawing.Size(100, 25);
            this.btnCrearSala.TabIndex = 4;
            this.btnCrearSala.Text = "Crear Sala";
            this.btnCrearSala.UseVisualStyleBackColor = false;
            this.btnCrearSala.Click += new System.EventHandler(this.btnCrearSala_Click);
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
            // grpAsientos
            // 
            this.grpAsientos.Controls.Add(this.dgvAsientos);
            this.grpAsientos.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpAsientos.Location = new System.Drawing.Point(12, 145);
            this.grpAsientos.Name = "grpAsientos";
            this.grpAsientos.Size = new System.Drawing.Size(500, 250);
            this.grpAsientos.TabIndex = 2;
            this.grpAsientos.TabStop = false;
            this.grpAsientos.Text = "Sala de Asientos (L=Libre, O=Ocupado)";
            // 
            // dgvAsientos
            // 
            this.dgvAsientos.AllowUserToAddRows = false;
            this.dgvAsientos.AllowUserToDeleteRows = false;
            this.dgvAsientos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAsientos.Location = new System.Drawing.Point(15, 25);
            this.dgvAsientos.Name = "dgvAsientos";
            this.dgvAsientos.ReadOnly = true;
            this.dgvAsientos.RowHeadersWidth = 50;
            this.dgvAsientos.Size = new System.Drawing.Size(470, 210);
            this.dgvAsientos.TabIndex = 0;
            this.dgvAsientos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAsientos_CellClick);
            // 
            // grpReservas
            // 
            this.grpReservas.Controls.Add(this.btnVerificarAsiento);
            this.grpReservas.Controls.Add(this.btnReservarConsecutivos);
            this.grpReservas.Controls.Add(this.btnLiberarAsiento);
            this.grpReservas.Controls.Add(this.btnReservarAsiento);
            this.grpReservas.Controls.Add(this.numCantidadAsientos);
            this.grpReservas.Controls.Add(this.lblCantidadAsientos);
            this.grpReservas.Controls.Add(this.numColumnaReserva);
            this.grpReservas.Controls.Add(this.lblColumnaReserva);
            this.grpReservas.Controls.Add(this.numFilaReserva);
            this.grpReservas.Controls.Add(this.lblFilaReserva);
            this.grpReservas.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpReservas.Location = new System.Drawing.Point(530, 50);
            this.grpReservas.Name = "grpReservas";
            this.grpReservas.Size = new System.Drawing.Size(350, 200);
            this.grpReservas.TabIndex = 3;
            this.grpReservas.TabStop = false;
            this.grpReservas.Text = "Operaciones de Reserva";
            // 
            // btnVerificarAsiento
            // 
            this.btnVerificarAsiento.BackColor = System.Drawing.Color.LightCyan;
            this.btnVerificarAsiento.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnVerificarAsiento.Location = new System.Drawing.Point(200, 160);
            this.btnVerificarAsiento.Name = "btnVerificarAsiento";
            this.btnVerificarAsiento.Size = new System.Drawing.Size(100, 30);
            this.btnVerificarAsiento.TabIndex = 9;
            this.btnVerificarAsiento.Text = "Verificar Estado";
            this.btnVerificarAsiento.UseVisualStyleBackColor = false;
            this.btnVerificarAsiento.Click += new System.EventHandler(this.btnVerificarAsiento_Click);
            // 
            // btnReservarConsecutivos
            // 
            this.btnReservarConsecutivos.BackColor = System.Drawing.Color.LightYellow;
            this.btnReservarConsecutivos.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnReservarConsecutivos.Location = new System.Drawing.Point(15, 160);
            this.btnReservarConsecutivos.Name = "btnReservarConsecutivos";
            this.btnReservarConsecutivos.Size = new System.Drawing.Size(120, 30);
            this.btnReservarConsecutivos.TabIndex = 8;
            this.btnReservarConsecutivos.Text = "Reservar Consecutivos";
            this.btnReservarConsecutivos.UseVisualStyleBackColor = false;
            this.btnReservarConsecutivos.Click += new System.EventHandler(this.btnReservarConsecutivos_Click);
            // 
            // btnLiberarAsiento
            // 
            this.btnLiberarAsiento.BackColor = System.Drawing.Color.LightCoral;
            this.btnLiberarAsiento.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnLiberarAsiento.Location = new System.Drawing.Point(200, 120);
            this.btnLiberarAsiento.Name = "btnLiberarAsiento";
            this.btnLiberarAsiento.Size = new System.Drawing.Size(100, 30);
            this.btnLiberarAsiento.TabIndex = 7;
            this.btnLiberarAsiento.Text = "Liberar Asiento";
            this.btnLiberarAsiento.UseVisualStyleBackColor = false;
            this.btnLiberarAsiento.Click += new System.EventHandler(this.btnLiberarAsiento_Click);
            // 
            // btnReservarAsiento
            // 
            this.btnReservarAsiento.BackColor = System.Drawing.Color.LightGreen;
            this.btnReservarAsiento.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnReservarAsiento.Location = new System.Drawing.Point(15, 120);
            this.btnReservarAsiento.Name = "btnReservarAsiento";
            this.btnReservarAsiento.Size = new System.Drawing.Size(100, 30);
            this.btnReservarAsiento.TabIndex = 6;
            this.btnReservarAsiento.Text = "Reservar Asiento";
            this.btnReservarAsiento.UseVisualStyleBackColor = false;
            this.btnReservarAsiento.Click += new System.EventHandler(this.btnReservarAsiento_Click);
            // 
            // numCantidadAsientos
            // 
            this.numCantidadAsientos.Location = new System.Drawing.Point(200, 80);
            this.numCantidadAsientos.Name = "numCantidadAsientos";
            this.numCantidadAsientos.Size = new System.Drawing.Size(50, 23);
            this.numCantidadAsientos.TabIndex = 5;
            // 
            // lblCantidadAsientos
            // 
            this.lblCantidadAsientos.AutoSize = true;
            this.lblCantidadAsientos.Location = new System.Drawing.Point(15, 82);
            this.lblCantidadAsientos.Name = "lblCantidadAsientos";
            this.lblCantidadAsientos.Size = new System.Drawing.Size(180, 16);
            this.lblCantidadAsientos.TabIndex = 4;
            this.lblCantidadAsientos.Text = "Cantidad (consecutivos):";
            // 
            // numColumnaReserva
            // 
            this.numColumnaReserva.Location = new System.Drawing.Point(200, 50);
            this.numColumnaReserva.Name = "numColumnaReserva";
            this.numColumnaReserva.Size = new System.Drawing.Size(50, 23);
            this.numColumnaReserva.TabIndex = 3;
            // 
            // lblColumnaReserva
            // 
            this.lblColumnaReserva.AutoSize = true;
            this.lblColumnaReserva.Location = new System.Drawing.Point(120, 52);
            this.lblColumnaReserva.Name = "lblColumnaReserva";
            this.lblColumnaReserva.Size = new System.Drawing.Size(70, 16);
            this.lblColumnaReserva.TabIndex = 2;
            this.lblColumnaReserva.Text = "Columna:";
            // 
            // numFilaReserva
            // 
            this.numFilaReserva.Location = new System.Drawing.Point(50, 50);
            this.numFilaReserva.Name = "numFilaReserva";
            this.numFilaReserva.Size = new System.Drawing.Size(50, 23);
            this.numFilaReserva.TabIndex = 1;
            // 
            // lblFilaReserva
            // 
            this.lblFilaReserva.AutoSize = true;
            this.lblFilaReserva.Location = new System.Drawing.Point(15, 52);
            this.lblFilaReserva.Name = "lblFilaReserva";
            this.lblFilaReserva.Size = new System.Drawing.Size(35, 16);
            this.lblFilaReserva.TabIndex = 0;
            this.lblFilaReserva.Text = "Fila:";
            // 
            // grpResultados
            // 
            this.grpResultados.Controls.Add(this.txtSalaCompleta);
            this.grpResultados.Controls.Add(this.lblSalaCompleta);
            this.grpResultados.Controls.Add(this.txtEstadisticas);
            this.grpResultados.Controls.Add(this.lblEstadisticas);
            this.grpResultados.Controls.Add(this.txtResultado);
            this.grpResultados.Controls.Add(this.lblResultado);
            this.grpResultados.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpResultados.Location = new System.Drawing.Point(12, 410);
            this.grpResultados.Name = "grpResultados";
            this.grpResultados.Size = new System.Drawing.Size(870, 200);
            this.grpResultados.TabIndex = 4;
            this.grpResultados.TabStop = false;
            this.grpResultados.Text = "Resultados y Estadísticas";
            // 
            // txtSalaCompleta
            // 
            this.txtSalaCompleta.Font = new System.Drawing.Font("Consolas", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtSalaCompleta.Location = new System.Drawing.Point(450, 50);
            this.txtSalaCompleta.Multiline = true;
            this.txtSalaCompleta.Name = "txtSalaCompleta";
            this.txtSalaCompleta.ReadOnly = true;
            this.txtSalaCompleta.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtSalaCompleta.Size = new System.Drawing.Size(400, 130);
            this.txtSalaCompleta.TabIndex = 5;
            // 
            // lblSalaCompleta
            // 
            this.lblSalaCompleta.AutoSize = true;
            this.lblSalaCompleta.Location = new System.Drawing.Point(450, 30);
            this.lblSalaCompleta.Name = "lblSalaCompleta";
            this.lblSalaCompleta.Size = new System.Drawing.Size(100, 16);
            this.lblSalaCompleta.TabIndex = 4;
            this.lblSalaCompleta.Text = "Sala Completa:";
            // 
            // txtEstadisticas
            // 
            this.txtEstadisticas.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtEstadisticas.Location = new System.Drawing.Point(15, 100);
            this.txtEstadisticas.Multiline = true;
            this.txtEstadisticas.Name = "txtEstadisticas";
            this.txtEstadisticas.ReadOnly = true;
            this.txtEstadisticas.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtEstadisticas.Size = new System.Drawing.Size(400, 80);
            this.txtEstadisticas.TabIndex = 3;
            // 
            // lblEstadisticas
            // 
            this.lblEstadisticas.AutoSize = true;
            this.lblEstadisticas.Location = new System.Drawing.Point(15, 80);
            this.lblEstadisticas.Name = "lblEstadisticas";
            this.lblEstadisticas.Size = new System.Drawing.Size(85, 16);
            this.lblEstadisticas.TabIndex = 2;
            this.lblEstadisticas.Text = "Estadísticas:";
            // 
            // txtResultado
            // 
            this.txtResultado.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.txtResultado.Location = new System.Drawing.Point(15, 50);
            this.txtResultado.Name = "txtResultado";
            this.txtResultado.ReadOnly = true;
            this.txtResultado.Size = new System.Drawing.Size(400, 23);
            this.txtResultado.TabIndex = 1;
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Location = new System.Drawing.Point(15, 30);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(70, 16);
            this.lblResultado.TabIndex = 0;
            this.lblResultado.Text = "Resultado:";
            // 
            // btnMostrarSala
            // 
            this.btnMostrarSala.BackColor = System.Drawing.Color.LightYellow;
            this.btnMostrarSala.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnMostrarSala.Location = new System.Drawing.Point(530, 260);
            this.btnMostrarSala.Name = "btnMostrarSala";
            this.btnMostrarSala.Size = new System.Drawing.Size(100, 30);
            this.btnMostrarSala.TabIndex = 10;
            this.btnMostrarSala.Text = "Ver Sala Completa";
            this.btnMostrarSala.UseVisualStyleBackColor = false;
            this.btnMostrarSala.Click += new System.EventHandler(this.btnMostrarSala_Click);
            // 
            // btnCalcular
            // 
            this.btnCalcular.BackColor = System.Drawing.Color.Gold;
            this.btnCalcular.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCalcular.Location = new System.Drawing.Point(12, 620);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(120, 40);
            this.btnCalcular.TabIndex = 5;
            this.btnCalcular.Text = "CREAR SALA";
            this.btnCalcular.UseVisualStyleBackColor = false;
            this.btnCalcular.Click += new System.EventHandler(this.btnCrearSala_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.LightCoral;
            this.btnLimpiar.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnLimpiar.Location = new System.Drawing.Point(150, 620);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(100, 40);
            this.btnLimpiar.TabIndex = 6;
            this.btnLimpiar.Text = "LIMPIAR";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.Color.Salmon;
            this.btnCerrar.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCerrar.Location = new System.Drawing.Point(780, 620);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(100, 40);
            this.btnCerrar.TabIndex = 7;
            this.btnCerrar.Text = "CERRAR";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // frmSistemaReservas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(900, 680);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.btnMostrarSala);
            this.Controls.Add(this.grpResultados);
            this.Controls.Add(this.grpReservas);
            this.Controls.Add(this.grpAsientos);
            this.Controls.Add(this.grpConfiguracion);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmSistemaReservas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ejercicio 9 - Sistema de Reserva de Asientos";
            this.grpConfiguracion.ResumeLayout(false);
            this.grpConfiguracion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numColumnas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFilas)).EndInit();
            this.grpAsientos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAsientos)).EndInit();
            this.grpReservas.ResumeLayout(false);
            this.grpReservas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidadAsientos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numColumnaReserva)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFilaReserva)).EndInit();
            this.grpResultados.ResumeLayout(false);
            this.grpResultados.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox grpConfiguracion;
        private System.Windows.Forms.NumericUpDown numColumnas;
        private System.Windows.Forms.Label lblColumnas;
        private System.Windows.Forms.NumericUpDown numFilas;
        private System.Windows.Forms.Label lblFilas;
        private System.Windows.Forms.Button btnEjemplo;
        private System.Windows.Forms.Button btnCrearSala;
        private System.Windows.Forms.GroupBox grpAsientos;
        private System.Windows.Forms.DataGridView dgvAsientos;
        private System.Windows.Forms.GroupBox grpReservas;
        private System.Windows.Forms.NumericUpDown numCantidadAsientos;
        private System.Windows.Forms.Label lblCantidadAsientos;
        private System.Windows.Forms.NumericUpDown numColumnaReserva;
        private System.Windows.Forms.Label lblColumnaReserva;
        private System.Windows.Forms.NumericUpDown numFilaReserva;
        private System.Windows.Forms.Label lblFilaReserva;
        private System.Windows.Forms.Button btnVerificarAsiento;
        private System.Windows.Forms.Button btnReservarConsecutivos;
        private System.Windows.Forms.Button btnLiberarAsiento;
        private System.Windows.Forms.Button btnReservarAsiento;
        private System.Windows.Forms.GroupBox grpResultados;
        private System.Windows.Forms.TextBox txtSalaCompleta;
        private System.Windows.Forms.Label lblSalaCompleta;
        private System.Windows.Forms.TextBox txtEstadisticas;
        private System.Windows.Forms.Label lblEstadisticas;
        private System.Windows.Forms.TextBox txtResultado;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Button btnMostrarSala;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnCerrar;
    }
}
