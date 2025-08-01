using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using CapaPresentacion.Modelos;

using System.Linq;

namespace CapaPresentacion
{
    public partial class PConfirmarCompra : Form
    {
        private int usuarioID;

        public PConfirmarCompra(int usuarioID)
        {
            InitializeComponent();
            this.usuarioID = usuarioID;
            CargarCarritoPendiente();
        }

        private async void CargarCarritoPendiente()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = $"http://localhost:5289/api/carrito/pendiente/{usuarioID}";
                    var response = await client.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        var carrito = JsonConvert.DeserializeObject<CarritoDTO>(json);
                        dgvDetalles.Rows.Clear();
                        foreach (var item in carrito.Detalles)
                        {
                            dgvDetalles.Rows.Add(item.ArticuloID, item.Cantidad, item.PrecioUnitario);
                        }

                        lblTotal.Text = "Bs. " + carrito.Detalles.Sum(i => i.Cantidad * i.PrecioUnitario);
                        btnConfirmarCompra.Tag = carrito.CarritoID;
                    }
                    else
                    {
                        MessageBox.Show("No tienes carritos pendientes.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar carrito: " + ex.Message);
            }
        }

        private async void btnConfirmarCompra_Click(object sender, EventArgs e)
        {
            int carritoID = (int)btnConfirmarCompra.Tag;

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var response = await client.PostAsync($"http://localhost:5289/api/carrito/confirmar/{carritoID}", null);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Compra confirmada con éxito.");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo confirmar la compra.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void SALIR_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Estás seguro de que quieres salir?", "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Hide();
                PLogin login = new PLogin();
                login.ShowDialog();
                this.Close();

            }
        }
    }
}
