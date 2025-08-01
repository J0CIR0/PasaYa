using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using CapaNegocio;
using CapaNegocio.Modelos;
using CapaPresentacion.Modelos;
namespace CapaPresentacion
{
    public partial class PLogin : Form
    {
        NConexionSql cn = new NConexionSql();

        public PLogin()
        {
            InitializeComponent();
        }

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private static extern void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private static extern void SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnEntrar_Click(object sender, EventArgs e)
        {
            LoginResult result = cn.ConectarSql(TxtCorreo.Text, TxtContrasena.Text);

            if (result.TipoUsuario == "Administrador")
            {
                this.Hide();
                PMenuAdmin menuAdmin = new PMenuAdmin();
                menuAdmin.ShowDialog();
                this.Close();
            }
            else if (result.TipoUsuario == "Cliente")
            {
                this.Hide();
                PConfirmarCompra confirmarCompra = new PConfirmarCompra(result.UsuarioID);
                confirmarCompra.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Correo o contraseña incorrectos", "Error de inicio de sesión",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                TxtCorreo.Text = "CORREO";
                TxtCorreo.ForeColor = Color.DimGray;
                TxtContrasena.Text = "CONTRASEÑA";
                TxtContrasena.ForeColor = Color.DimGray;
                TxtContrasena.UseSystemPasswordChar = false;
            }
        }

        private void TxtCorreo_Enter(object sender, EventArgs e)
        {
            if (TxtCorreo.Text == "CORREO")
            {
                TxtCorreo.Text = "";
                TxtCorreo.ForeColor = Color.LightGray;
            }
        }

        private void TxtCorreo_Leave(object sender, EventArgs e)
        {
            if (TxtCorreo.Text == "")
            {
                TxtCorreo.Text = "CORREO";
                TxtCorreo.ForeColor = Color.DimGray;
            }
        }

        private void TxtContrasena_Enter(object sender, EventArgs e)
        {
            if (TxtContrasena.Text == "CONTRASEÑA")
            {
                TxtContrasena.Text = "";
                TxtContrasena.ForeColor = Color.LightGray;
                TxtContrasena.UseSystemPasswordChar = true;
            }
        }

        private void TxtContrasena_Leave(object sender, EventArgs e)
        {
            if (TxtContrasena.Text == "")
            {
                TxtContrasena.Text = "CONTRASEÑA";
                TxtContrasena.ForeColor = Color.DimGray;
                TxtContrasena.UseSystemPasswordChar = false;
            }
        }

        private void btncerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnminimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void PLogin_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }
    }
}
