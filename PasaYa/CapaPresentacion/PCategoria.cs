using CapaNegocio;
using System;
using System.Data;
using System.Windows.Forms;
namespace CapaPresentacion
{
    public partial class PCategoria : Form
    {
        private bool IsNuevo = false;
        private bool IsEditar = false;
        public PCategoria()
        {
            InitializeComponent();

            this.MensajeAyuda.SetToolTip(this.TxtNombre, "Ingrese el nombre de la categoría");
            this.MensajeAyuda.SetToolTip(this.TxtDescripcion, "Ingrese una descripción para la categoría");
            this.TTmensaje.SetToolTip(this.BtnGuardar, "Guardar datos");
            this.TTmensaje.SetToolTip(this.BtnCancelar, "Cancelar operación");
            this.TTmensaje.SetToolTip(this.BtnEditar, "Editar categoría seleccionada");
            this.TTmensaje.SetToolTip(this.BtnEliminar, "Eliminar categoría(s) seleccionada(s)");
            this.TTmensaje.SetToolTip(this.BtnNuevo, "Nueva categoría");
            this.Mostrar();
            this.Habilitar(false);
            this.Botones();
            this.BtnEliminar.Enabled = false;
        }
        private void Limpiar()
        {
            this.TxtId.Text = string.Empty;
            this.TxtNombre.Text = string.Empty;
            this.TxtDescripcion.Text = string.Empty;
        }
        private void Habilitar(bool valor)
        {
            this.TxtNombre.ReadOnly = !valor;
            this.TxtDescripcion.ReadOnly = !valor;
            this.TxtId.ReadOnly = true;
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
                this.BtnEliminar.Enabled = false;
            }
            else
            {
                this.Habilitar(false);
                this.BtnNuevo.Enabled = true;
                this.BtnGuardar.Enabled = false;
                this.BtnCancelar.Enabled = false;
                this.BtnEditar.Enabled = true;
                this.BtnEliminar.Enabled = this.CheckEliminar.Checked;
            }
        }
        private void Mostrar()
        {
            this.DataListado.DataSource = NCategoria.Mostrar();
            if (!this.DataListado.Columns.Contains("Eliminar"))
            {
                DataGridViewCheckBoxColumn chkEliminar = new DataGridViewCheckBoxColumn
                {
                    Name = "Eliminar",
                    HeaderText = "Eliminar",
                    Width = 50
                };
                this.DataListado.Columns.Insert(0, chkEliminar);
            }
            this.DataListado.Columns["Eliminar"].ReadOnly = false;
            if (this.DataListado.Columns.Contains("CategoriaID"))
                this.DataListado.Columns["CategoriaID"].HeaderText = "ID";
            if (this.DataListado.Columns.Contains("NombreCategoria"))
                this.DataListado.Columns["NombreCategoria"].HeaderText = "Nombre";
            if (this.DataListado.Columns.Contains("DescripcionCategoria"))
                this.DataListado.Columns["DescripcionCategoria"].HeaderText = "Descripción";
            if (this.DataListado.Columns.Contains("CategoriaID"))
                this.DataListado.Columns["CategoriaID"].ReadOnly = true;
            if (this.DataListado.Columns.Contains("NombreCategoria"))
                this.DataListado.Columns["NombreCategoria"].ReadOnly = true;
            if (this.DataListado.Columns.Contains("DescripcionCategoria"))
                this.DataListado.Columns["DescripcionCategoria"].ReadOnly = true;
            this.LblTotal.Text = "Total registros: " + Convert.ToString(this.DataListado.Rows.Count);
        }
        private void CheckEliminar_CheckedChanged(object sender, EventArgs e)
        {
            if (this.CheckEliminar.Checked)
            {
                this.DataListado.Columns["Eliminar"].Visible = true;
                this.BtnEliminar.Enabled = true;
            }
            else
            {
                this.DataListado.Columns["Eliminar"].Visible = false;
                this.BtnEliminar.Enabled = false;
            }
        }
        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            this.IsNuevo = true;
            this.IsEditar = false;
            this.Limpiar();
            this.Habilitar(true);
            this.Botones();
            this.TxtNombre.Focus();
            this.tabControl1.SelectedIndex = 1;
        }
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string rpta = "";

                if (string.IsNullOrWhiteSpace(this.TxtNombre.Text))
                {
                    MessageBox.Show("Debe ingresar un nombre para la categoría", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.TxtNombre.Focus();
                    return;
                }
                if (this.IsNuevo)
                {
                    rpta = NCategoria.Insertar(this.TxtNombre.Text.Trim(), this.TxtDescripcion.Text.Trim());
                }
                else if (this.IsEditar)
                {
                    rpta = NCategoria.Editar(Convert.ToInt32(this.TxtId.Text), this.TxtNombre.Text.Trim(), this.TxtDescripcion.Text.Trim());
                }
                if (rpta.Equals("OK"))
                {
                    MessageBox.Show(this.IsNuevo ? "Registro insertado correctamente" : "Registro actualizado correctamente", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.IsNuevo = false;
                    this.IsEditar = false;
                    this.Botones();
                    this.Limpiar();
                    this.Mostrar();
                    this.tabControl1.SelectedIndex = 0;
                }
                else
                {
                    MessageBox.Show(rpta, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.IsNuevo = false;
            this.IsEditar = false;
            this.Botones();
            this.Limpiar();
            this.Habilitar(false);
            this.tabControl1.SelectedIndex = 0;
        }
        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(this.TxtId.Text))
            {
                this.IsEditar = true;
                this.IsNuevo = false;
                this.Botones();
                this.Habilitar(true);
                this.tabControl1.SelectedIndex = 1;
            }
            else
            {
                MessageBox.Show("Debe seleccionar un registro para editar", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!CheckEliminar.Checked)
                {
                    MessageBox.Show("Debe activar la opción 'Eliminar' para borrar registros.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult opcion = MessageBox.Show("¿Está seguro de eliminar los registros seleccionados?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (opcion == DialogResult.Yes)
                {
                    foreach (DataGridViewRow fila in DataListado.Rows)
                    {
                        DataGridViewCheckBoxCell chkEliminar = (DataGridViewCheckBoxCell)fila.Cells["Eliminar"];
                        if (chkEliminar.Value != null && (bool)chkEliminar.Value)
                        {
                            int id = Convert.ToInt32(fila.Cells["CategoriaID"].Value);
                            string rpta = NCategoria.Eliminar(id);
                            if (!rpta.Equals("OK"))
                            {
                                MessageBox.Show("Error al eliminar ID " + id + ": " + rpta, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    this.Mostrar();
                    this.CheckEliminar.Checked = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void DataListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                this.TxtId.Text = this.DataListado.Rows[e.RowIndex].Cells["CategoriaID"].Value.ToString();
                this.TxtNombre.Text = this.DataListado.Rows[e.RowIndex].Cells["NombreCategoria"].Value.ToString();
                this.TxtDescripcion.Text = this.DataListado.Rows[e.RowIndex].Cells["DescripcionCategoria"].Value.ToString();
                this.tabControl1.SelectedIndex = 1;
                this.IsNuevo = false;
                this.IsEditar = false;
                this.Botones();
                this.Habilitar(false);
            }
        }
        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            this.Mostrar();
        }
        private void PCategoria_Load(object sender, EventArgs e)
        {
            this.Mostrar();
            this.Habilitar(false);
            this.Botones();
            this.CheckEliminar.Checked = false;
            this.DataListado.Columns["Eliminar"].Visible = false;
        }

        private void BtnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
