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

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}