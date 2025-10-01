namespace PracticaArreglos.Forms
{
    partial class frmAnalisisCalificaciones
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
            this.lblAlumnos = new System.Windows.Forms.Label();
            this.numAlumnos = new System.Windows.Forms.NumericUpDown();
            this.lblParciales = new System.Windows.Forms.Label();
            this.numParciales = new System.Windows.Forms.NumericUpDown();
            this.btnCrearMatriz = new System.Windows.Forms.Button();
            this.btnEjemplo = new System.Windows.Forms.Button();
            this.grpCalificaciones = new System.Windows.Forms.GroupBox();
            this.dgvCalificaciones = new System.Windows.Forms.DataGridView();
            this.grpResultados = new System.Windows.Forms.GroupBox();
            this.lblPromedioMasAlto = new System.Windows.Forms.Label();
            this.lblPromedioMasBajo = new System.Windows.Forms.Label();
            this.lblReprobados = new System.Windows.Forms.Label();
            this.txtPromediosPorAlumno = new System.Windows.Forms.TextBox();
            this.txtDistribucion = new System.Windows.Forms.TextBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.grpConfiguracion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAlumnos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numParciales)).BeginInit();
            this.grpCalificaciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCalificaciones)).BeginInit();
            this.grpResultados.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitulo.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitulo.Location = new System.Drawing.Point(12, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(280, 26);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Análisis de Calificaciones";
            // 
            // grpConfiguracion
            // 
            this.grpConfiguracion.Controls.Add(this.btnEjemplo);
            this.grpConfiguracion.Controls.Add(this.btnCrearMatriz);
            this.grpConfiguracion.Controls.Add(this.numParciales);
            this.grpConfiguracion.Controls.Add(this.lblParciales);
            this.grpConfiguracion.Controls.Add(this.numAlumnos);
            this.grpConfiguracion.Controls.Add(this.lblAlumnos);
            this.grpConfiguracion.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpConfiguracion.Location = new System.Drawing.Point(12, 50);
            this.grpConfiguracion.Name = "grpConfiguracion";
            this.grpConfiguracion.Size = new System.Drawing.Size(400, 80);
            this.grpConfiguracion.TabIndex = 1;
            this.grpConfiguracion.TabStop = false;
            this.grpConfiguracion.Text = "Configuración de la Matriz";
            // 
            // lblAlumnos
            // 
            this.lblAlumnos.AutoSize = true;
            this.lblAlumnos.Location = new System.Drawing.Point(15, 25);
            this.lblAlumnos.Name = "lblAlumnos";
            this.lblAlumnos.Size = new System.Drawing.Size(70, 16);
            this.lblAlumnos.TabIndex = 0;
            this.lblAlumnos.Text = "Alumnos:";
            // 
            // numAlumnos
            // 
            this.numAlumnos.Location = new System.Drawing.Point(90, 23);
            this.numAlumnos.Name = "numAlumnos";
            this.numAlumnos.Size = new System.Drawing.Size(60, 23);
            this.numAlumnos.TabIndex = 1;
            // 
            // lblParciales
            // 
            this.lblParciales.AutoSize = true;
            this.lblParciales.Location = new System.Drawing.Point(170, 25);
            this.lblParciales.Name = "lblParciales";
            this.lblParciales.Size = new System.Drawing.Size(70, 16);
            this.lblParciales.TabIndex = 2;
            this.lblParciales.Text = "Parciales:";
            // 
            // numParciales
            // 
            this.numParciales.Location = new System.Drawing.Point(245, 23);
            this.numParciales.Name = "numParciales";
            this.numParciales.Size = new System.Drawing.Size(60, 23);
            this.numParciales.TabIndex = 3;
            // 
            // btnCrearMatriz
            // 
            this.btnCrearMatriz.BackColor = System.Drawing.Color.LightBlue;
            this.btnCrearMatriz.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCrearMatriz.Location = new System.Drawing.Point(15, 50);
            this.btnCrearMatriz.Name = "btnCrearMatriz";
            this.btnCrearMatriz.Size = new System.Drawing.Size(100, 25);
            this.btnCrearMatriz.TabIndex = 4;
            this.btnCrearMatriz.Text = "Crear Matriz";
            this.btnCrearMatriz.UseVisualStyleBackColor = false;
            this.btnCrearMatriz.Click += new System.EventHandler(this.btnCrearMatriz_Click);
            // 
            // btnEjemplo
            // 
            this.btnEjemplo.BackColor = System.Drawing.Color.LightGreen;
            this.btnEjemplo.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnEjemplo.Location = new System.Drawing.Point(125, 50);
            this.btnEjemplo.Name = "btnEjemplo";
            this.btnEjemplo.Size = new System.Drawing.Size(100, 25);
            this.btnEjemplo.TabIndex = 5;
            this.btnEjemplo.Text = "Generar Ejemplo";
            this.btnEjemplo.UseVisualStyleBackColor = false;
            this.btnEjemplo.Click += new System.EventHandler(this.btnEjemplo_Click);
            // 
            // grpCalificaciones
            // 
            this.grpCalificaciones.Controls.Add(this.dgvCalificaciones);
            this.grpCalificaciones.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpCalificaciones.Location = new System.Drawing.Point(12, 145);
            this.grpCalificaciones.Name = "grpCalificaciones";
            this.grpCalificaciones.Size = new System.Drawing.Size(400, 200);
            this.grpCalificaciones.TabIndex = 2;
            this.grpCalificaciones.TabStop = false;
            this.grpCalificaciones.Text = "Matriz de Calificaciones";
            // 
            // dgvCalificaciones
            // 
            this.dgvCalificaciones.AllowUserToAddRows = false;
            this.dgvCalificaciones.AllowUserToDeleteRows = false;
            this.dgvCalificaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCalificaciones.Location = new System.Drawing.Point(15, 25);
            this.dgvCalificaciones.Name = "dgvCalificaciones";
            this.dgvCalificaciones.RowHeadersWidth = 100;
            this.dgvCalificaciones.Size = new System.Drawing.Size(370, 160);
            this.dgvCalificaciones.TabIndex = 0;
            // 
            // grpResultados
            // 
            this.grpResultados.Controls.Add(this.txtDistribucion);
            this.grpResultados.Controls.Add(this.txtPromediosPorAlumno);
            this.grpResultados.Controls.Add(this.lblReprobados);
            this.grpResultados.Controls.Add(this.lblPromedioMasBajo);
            this.grpResultados.Controls.Add(this.lblPromedioMasAlto);
            this.grpResultados.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpResultados.Location = new System.Drawing.Point(430, 50);
            this.grpResultados.Name = "grpResultados";
            this.grpResultados.Size = new System.Drawing.Size(350, 295);
            this.grpResultados.TabIndex = 3;
            this.grpResultados.TabStop = false;
            this.grpResultados.Text = "Resultados del Análisis";
            // 
            // lblPromedioMasAlto
            // 
            this.lblPromedioMasAlto.AutoSize = true;
            this.lblPromedioMasAlto.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPromedioMasAlto.ForeColor = System.Drawing.Color.Green;
            this.lblPromedioMasAlto.Location = new System.Drawing.Point(15, 25);
            this.lblPromedioMasAlto.Name = "lblPromedioMasAlto";
            this.lblPromedioMasAlto.Size = new System.Drawing.Size(150, 16);
            this.lblPromedioMasAlto.TabIndex = 0;
            this.lblPromedioMasAlto.Text = "Promedio Más Alto: --";
            // 
            // lblPromedioMasBajo
            // 
            this.lblPromedioMasBajo.AutoSize = true;
            this.lblPromedioMasBajo.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPromedioMasBajo.ForeColor = System.Drawing.Color.Red;
            this.lblPromedioMasBajo.Location = new System.Drawing.Point(15, 50);
            this.lblPromedioMasBajo.Name = "lblPromedioMasBajo";
            this.lblPromedioMasBajo.Size = new System.Drawing.Size(150, 16);
            this.lblPromedioMasBajo.TabIndex = 1;
            this.lblPromedioMasBajo.Text = "Promedio Más Bajo: --";
            // 
            // lblReprobados
            // 
            this.lblReprobados.AutoSize = true;
            this.lblReprobados.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblReprobados.ForeColor = System.Drawing.Color.Orange;
            this.lblReprobados.Location = new System.Drawing.Point(15, 75);
            this.lblReprobados.Name = "lblReprobados";
            this.lblReprobados.Size = new System.Drawing.Size(200, 16);
            this.lblReprobados.TabIndex = 2;
            this.lblReprobados.Text = "Calificaciones Reprobadas: --";
            // 
            // txtPromediosPorAlumno
            // 
            this.txtPromediosPorAlumno.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtPromediosPorAlumno.Location = new System.Drawing.Point(15, 100);
            this.txtPromediosPorAlumno.Multiline = true;
            this.txtPromediosPorAlumno.Name = "txtPromediosPorAlumno";
            this.txtPromediosPorAlumno.ReadOnly = true;
            this.txtPromediosPorAlumno.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPromediosPorAlumno.Size = new System.Drawing.Size(320, 60);
            this.txtPromediosPorAlumno.TabIndex = 3;
            // 
            // txtDistribucion
            // 
            this.txtDistribucion.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtDistribucion.Location = new System.Drawing.Point(15, 170);
            this.txtDistribucion.Multiline = true;
            this.txtDistribucion.Name = "txtDistribucion";
            this.txtDistribucion.ReadOnly = true;
            this.txtDistribucion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDistribucion.Size = new System.Drawing.Size(320, 110);
            this.txtDistribucion.TabIndex = 4;
            // 
            // btnCalcular
            // 
            this.btnCalcular.BackColor = System.Drawing.Color.Gold;
            this.btnCalcular.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCalcular.Location = new System.Drawing.Point(12, 360);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(120, 40);
            this.btnCalcular.TabIndex = 4;
            this.btnCalcular.Text = "CALCULAR";
            this.btnCalcular.UseVisualStyleBackColor = false;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.LightCoral;
            this.btnLimpiar.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnLimpiar.Location = new System.Drawing.Point(150, 360);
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
            this.btnCerrar.Location = new System.Drawing.Point(680, 360);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(100, 40);
            this.btnCerrar.TabIndex = 6;
            this.btnCerrar.Text = "CERRAR";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // frmAnalisisCalificaciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(800, 420);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.grpResultados);
            this.Controls.Add(this.grpCalificaciones);
            this.Controls.Add(this.grpConfiguracion);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmAnalisisCalificaciones";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ejercicio 7 - Análisis de Calificaciones";
            this.grpConfiguracion.ResumeLayout(false);
            this.grpConfiguracion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAlumnos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numParciales)).EndInit();
            this.grpCalificaciones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCalificaciones)).EndInit();
            this.grpResultados.ResumeLayout(false);
            this.grpResultados.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox grpConfiguracion;
        private System.Windows.Forms.NumericUpDown numParciales;
        private System.Windows.Forms.Label lblParciales;
        private System.Windows.Forms.NumericUpDown numAlumnos;
        private System.Windows.Forms.Label lblAlumnos;
        private System.Windows.Forms.Button btnEjemplo;
        private System.Windows.Forms.Button btnCrearMatriz;
        private System.Windows.Forms.GroupBox grpCalificaciones;
        private System.Windows.Forms.DataGridView dgvCalificaciones;
        private System.Windows.Forms.GroupBox grpResultados;
        private System.Windows.Forms.TextBox txtDistribucion;
        private System.Windows.Forms.TextBox txtPromediosPorAlumno;
        private System.Windows.Forms.Label lblReprobados;
        private System.Windows.Forms.Label lblPromedioMasBajo;
        private System.Windows.Forms.Label lblPromedioMasAlto;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnCerrar;
    }
}
