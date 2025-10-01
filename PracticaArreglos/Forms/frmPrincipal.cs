using System;
using System.Drawing;
using System.Windows.Forms;

namespace PracticaArreglos.Forms
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnEjercicio1_Click(object sender, EventArgs e)
        {
            var frmEjercicio1 = new frmContarCeros();
            frmEjercicio1.ShowDialog();
        }

        private void btnEjercicio2_Click(object sender, EventArgs e)
        {
            var frmEjercicio2 = new frmCuadradoMagico();
            frmEjercicio2.ShowDialog();
        }

        private void btnEjercicio3_Click(object sender, EventArgs e)
        {
            var frmEjercicio3 = new frmOperacionesMatrices();
            frmEjercicio3.ShowDialog();
        }

        private void btnEjercicio4_Click(object sender, EventArgs e)
        {
            var frmEjercicio4 = new frmMatrizIdentidad();
            frmEjercicio4.ShowDialog();
        }

        private void btnEjercicio5_Click(object sender, EventArgs e)
        {
            var frmEjercicio5 = new frmCalculo5x10();
            frmEjercicio5.ShowDialog();
        }

        private void btnEjercicio6_Click(object sender, EventArgs e)
        {
            var frmEjercicio6 = new frmAnalisisVentas();
            frmEjercicio6.ShowDialog();
        }

        private void btnEjercicio7_Click(object sender, EventArgs e)
        {
            var frmEjercicio7 = new frmAnalisisCalificaciones();
            frmEjercicio7.ShowDialog();
        }

        private void btnEjercicio8_Click(object sender, EventArgs e)
        {
            var frmEjercicio8 = new frmBuscaminas();
            frmEjercicio8.ShowDialog();
        }

        private void btnEjercicio9_Click(object sender, EventArgs e)
        {
            var frmEjercicio9 = new frmSistemaReservas();
            frmEjercicio9.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}