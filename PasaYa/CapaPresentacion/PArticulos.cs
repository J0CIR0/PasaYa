using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CapaNegocio;
namespace CapaPresentacion
{
    public partial class PArticulos : Form
    {
        private bool IsNuevo = false;
        private bool IsEditar = false;
        public PArticulos()
        {
            InitializeComponent();
            this.TTmensaje.SetToolTip(this.TxtNombre, "Ingrese el nombre del artículo");
            this.TTmensaje.SetToolTip(this.TxtCodigo, "Ingrese el código del artículo");
            this.TTmensaje.SetToolTip(this.TxtDescripcion, "Ingrese la descripción del artículo");
            this.TTmensaje.SetToolTip(this.TxtPrecio, "Ingrese el precio del artículo");
            this.TTmensaje.SetToolTip(this.TxtStock, "Ingrese el stock del artículo");
            this.TTmensaje.SetToolTip(this.CboCategoria, "Seleccione una categoría");
            this.TTmensaje.SetToolTip(this.CboPresentacion, "Seleccione una presentación");
            this.TTmensaje.SetToolTip(this.PctImagen, "Seleccione una imagen para el artículo");
            this.LlenarCombos();
            this.Mostrar();
            this.Habilitar(false);
            this.Botones();
        }
        private void MensajeOk(string mensaje)
        {
            MessageBox.Show(mensaje, "Sistema de Ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void MensajeError(string mensaje)
        {
            MessageBox.Show(mensaje, "Sistema de Ventas", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private void Limpiar()
        {
            this.TxtId.Text = string.Empty;
            this.TxtCodigo.Text = string.Empty;
            this.TxtNombre.Text = string.Empty;
            this.TxtDescripcion.Text = string.Empty;
            this.TxtPrecio.Text = string.Empty;
            this.TxtStock.Text = string.Empty;
            this.PctImagen.Image = PctImagen.Image = null; ;
        }
        private void Habilitar(bool valor)
        {
            this.TxtCodigo.ReadOnly = !valor;
            this.TxtNombre.ReadOnly = !valor;
            this.TxtDescripcion.ReadOnly = !valor;
            this.TxtPrecio.ReadOnly = !valor;
            this.TxtStock.ReadOnly = !valor;
            this.CboCategoria.Enabled = valor;
            this.CboPresentacion.Enabled = valor;
            this.BtnCargar.Enabled = valor;
            this.BtnLimpiar.Enabled = valor;
        }
        private void BtnCargarImagen_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Imágenes (*.jpg;*.png)|*.jpg;*.png";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                this.PctImagen.SizeMode = PictureBoxSizeMode.StretchImage;
                this.PctImagen.Image = Image.FromFile(dialog.FileName);
            }
        }
        private void BtnLimpiarImagen_Click(object sender, EventArgs e)
        {
            this.PctImagen.Image = null;
        }
        private void Botones()
        {
            if (this.IsNuevo || this.IsEditar)
            {
                this.Habilitar(true);
                this.BtnNuevo.Enabled = false;
                this.BtnGuardar.Enabled = true;
                this.BtnCancelar.Enabled = true;
                this.BtnEditar.Enabled = false;
            }
            else
            {
                this.Habilitar(false);
                this.BtnNuevo.Enabled = true;
                this.BtnGuardar.Enabled = false;
                this.BtnCancelar.Enabled = false;
                this.BtnEditar.Enabled = true;
            }
        }
        private void OcultarColumnas()
        {
            this.DataListado.Columns[0].Visible = false;
            this.DataListado.Columns["ArticuloID"].Visible = false;
            this.DataListado.Columns["Imagen"].Visible = false;
        }
        private void Mostrar()
        {
            this.DataListado.DataSource = NArticulos.Mostrar();
            this.OcultarColumnas();
            this.LblTotal.Text = "Total registros: " + Convert.ToString(DataListado.Rows.Count);
        }
        private void BuscarNombre()
        {
            this.DataListado.DataSource = NArticulos.BuscarNombre(this.TxtBuscar.Text);
            this.OcultarColumnas();
            this.LblTotal.Text = "Total registros: " + Convert.ToString(DataListado.Rows.Count);
        }
        private void LlenarCombos()
        {
            this.CboCategoria.DataSource = NCategoria.Mostrar();
            this.CboCategoria.ValueMember = "CategoriaID";
            this.CboCategoria.DisplayMember = "NombreCategoria";

            this.CboPresentacion.DataSource = NPresentacion.Mostrar();
            this.CboPresentacion.ValueMember = "PresentacionID";
            this.CboPresentacion.DisplayMember = "NombrePresentacion";
        }
        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            this.BuscarNombre();
        }
        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            this.IsNuevo = true;
            this.IsEditar = false;
            this.Botones();
            this.Limpiar();
            this.Habilitar(true);
            this.TxtNombre.Focus();
        }
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string rpta = "";
                if (TxtNombre.Text == string.Empty || TxtCodigo.Text == string.Empty || TxtPrecio.Text == string.Empty || TxtStock.Text == string.Empty)
                {
                    MensajeError("Faltan ingresar algunos datos.");
                    ErrorIcono.SetError(TxtNombre, "Ingrese un nombre");
                    ErrorIcono.SetError(TxtCodigo, "Ingrese un código");
                    ErrorIcono.SetError(TxtPrecio, "Ingrese precio");
                    ErrorIcono.SetError(TxtStock, "Ingrese stock");
                }
                else
                {
                    MemoryStream ms = new MemoryStream();
                    PctImagen.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    byte[] imagen = ms.ToArray();
                    decimal precio = Convert.ToDecimal(TxtPrecio.Text);
                    int stock = Convert.ToInt32(TxtStock.Text);
                    if (IsNuevo)
                    {
                        rpta = NArticulos.Insertar(
                            Convert.ToInt32(CboCategoria.SelectedValue),
                            Convert.ToInt32(CboPresentacion.SelectedValue),
                            TxtCodigo.Text.Trim(),
                            TxtNombre.Text.Trim(),
                            TxtDescripcion.Text.Trim(),
                            imagen,
                            precio,
                            stock
                        );
                    }
                    else if (IsEditar)
                    {
                        rpta = NArticulos.Editar(
                            Convert.ToInt32(TxtId.Text),
                            Convert.ToInt32(CboCategoria.SelectedValue),
                            Convert.ToInt32(CboPresentacion.SelectedValue),
                            TxtCodigo.Text.Trim(),
                            TxtNombre.Text.Trim(),
                            TxtDescripcion.Text.Trim(),
                            imagen,
                            precio,
                            stock
                        );
                    }
                    if (rpta.Equals("OK"))
                    {
                        if (IsNuevo)
                            MensajeOk("Se insertó correctamente el artículo.");
                        else
                            MensajeOk("Se actualizó correctamente el artículo.");
                    }
                    else
                    {
                        MensajeError(rpta);
                    }
                    this.IsNuevo = false;
                    this.IsEditar = false;
                    this.Botones();
                    this.Limpiar();
                    this.Mostrar();
                }
            }
            catch (Exception ex)
            {
                MensajeError("Error al guardar: " + ex.Message);
            }
        }
        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (!this.TxtId.Text.Equals(""))
            {
                this.IsEditar = true;
                this.Botones();
                this.Habilitar(true);
            }
            else
            {
                this.MensajeError("Debe seleccionar primero un registro para modificar.");
            }
        }
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.IsNuevo = false;
            this.IsEditar = false;
            this.Botones();
            this.Limpiar();
            this.Habilitar(false);
        }
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult opcion;
                opcion = MessageBox.Show("¿Realmente desea eliminar los registros seleccionados?", "Sistema de Ventas", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (opcion == DialogResult.OK)
                {
                    string Codigo;
                    string rpta = "";
                    foreach (DataGridViewRow row in DataListado.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            Codigo = Convert.ToString(row.Cells["ArticuloID"].Value);
                            rpta = NArticulos.Eliminar(Convert.ToInt32(Codigo));
                            if (rpta.Equals("OK"))
                            {
                                MensajeOk("Se eliminó correctamente el registro");
                            }
                            else
                            {
                                MensajeError(rpta);
                            }
                        }
                    }
                    this.Mostrar();
                }
            }
            catch (Exception ex)
            {
                MensajeError("Error al eliminar: " + ex.Message);
            }
        }
        private void chkEliminar_CheckedChanged(object sender, EventArgs e)
        {
            if (chkEliminar.Checked)
                this.DataListado.Columns[0].Visible = true;
            else
                this.DataListado.Columns[0].Visible = false;
        }
        private void DataListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == DataListado.Columns["Eliminar"].Index)
            {
                DataGridViewCheckBoxCell chkEliminar = (DataGridViewCheckBoxCell)DataListado.Rows[e.RowIndex].Cells["Eliminar"];
                chkEliminar.Value = !Convert.ToBoolean(chkEliminar.Value);
            }
        }
        private void DataListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                TxtId.Text = Convert.ToString(DataListado.CurrentRow.Cells["ArticuloID"].Value);
                TxtCodigo.Text = Convert.ToString(DataListado.CurrentRow.Cells["Codigo"].Value);
                TxtNombre.Text = Convert.ToString(DataListado.CurrentRow.Cells["Nombre"].Value);
                TxtDescripcion.Text = Convert.ToString(DataListado.CurrentRow.Cells["Descripcion"].Value);
                CboCategoria.SelectedValue = Convert.ToInt32(DataListado.CurrentRow.Cells["CategoriaID"].Value);
                CboPresentacion.SelectedValue = Convert.ToInt32(DataListado.CurrentRow.Cells["PresentacionID"].Value);
                byte[] imagenBytes = (byte[])DataListado.CurrentRow.Cells["Imagen"].Value;
                if (imagenBytes != null && imagenBytes.Length > 0)
                {
                    using (var ms = new System.IO.MemoryStream(imagenBytes))
                    {
                        PctImagen.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    PctImagen.Image = null;
                }
                tabControl1.SelectedIndex = 1;
            }
        }
        private void BtnCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Imagenes (*.jpg;*.png)|*.jpg;*.png";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                this.PctImagen.SizeMode = PictureBoxSizeMode.StretchImage;
                this.PctImagen.Image = Image.FromFile(dialog.FileName);
            }
        }
        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            this.PctImagen.Image = PctImagen.Image = null;
        }

        private void BtnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
