using CapaNegocio;
using System;
using System.Windows.Forms;
namespace CapaPresentacion
{
    public partial class PMenuAdmin : Form
    {
        public PMenuAdmin()
        {
            InitializeComponent();
            CustomInitialize();
        }
        private void CustomInitialize()
        {
            this.Text = "Menú Principal - Administrador";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }
        private void BtnCategorias_Click(object sender, EventArgs e)
        {
            PCategoria formCategoria = new PCategoria();
            formCategoria.ShowDialog();
        }
        private void BtnArticulos_Click(object sender, EventArgs e)
        {
            PArticulos formArticulo = new PArticulos();
            formArticulo.ShowDialog();
        }
        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void PMenuAdmin_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "¿Está seguro que desea salir del sistema?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
        private void BtnPresentaciones_Click(object sender, EventArgs e)
        {
            PPresentacion formPresentacion = new PPresentacion();
            formPresentacion.ShowDialog();
        }
    }
}