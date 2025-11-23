using _02_CRUD.Controladores;
using _02_CRUD.Modelos;

namespace _02_CRUD.Vistas.Roles
{
    public partial class frm_roles : Form
    {
        private readonly Rol_Controller _rolController;
        private int? _idSeleccionado = null;

        public frm_roles()
        {
            InitializeComponent();
            _rolController = new Rol_Controller();
            ConfigurarFormulario();
        }

        private void ConfigurarFormulario()
        {
            // Configurar DataGridView
            dgvRoles.AllowUserToAddRows = false;
            dgvRoles.AllowUserToDeleteRows = false;
            dgvRoles.ReadOnly = true;
            dgvRoles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRoles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Cargar datos
            CargarRoles();
            LimpiarFormulario();
        }

        private void CargarRoles()
        {
            try
            {
                var roles = _rolController.obtenerTodos();
                dgvRoles.DataSource = null;
                dgvRoles.DataSource = roles;

                // Ocultar columnas innecesarias
                if (dgvRoles.Columns.Contains("Usuarios"))
                    dgvRoles.Columns["Usuarios"].Visible = false;

                dgvRoles.Columns["Id_Rol"].HeaderText = "ID";
                dgvRoles.Columns["Nombre_Rol"].HeaderText = "Nombre";
                dgvRoles.Columns["Descripcion"].HeaderText = "Descripcion";
                dgvRoles.Columns["Estado"].HeaderText = "Activo";
                dgvRoles.Columns["Fecha_Creacion"].HeaderText = "Fecha Creacion";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar roles: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormulario()
        {
            _idSeleccionado = null;
            txtNombre.Clear();
            txtDescripcion.Clear();
            chkEstado.Checked = true;
            btnGuardar.Text = "Guardar";
            txtNombre.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del rol es requerido", "Validacion",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            var rol = new Rol_Model
            {
                Nombre_Rol = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Estado = chkEstado.Checked
            };

            string resultado;

            if (_idSeleccionado.HasValue)
            {
                rol.Id_Rol = _idSeleccionado.Value;
                resultado = _rolController.actualizar(rol);
            }
            else
            {
                resultado = _rolController.insertar(rol);
            }

            if (resultado == "ok")
            {
                MessageBox.Show(_idSeleccionado.HasValue ? "Rol actualizado" : "Rol creado",
                    "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarRoles();
                LimpiarFormulario();
            }
            else
            {
                MessageBox.Show(resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvRoles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var fila = dgvRoles.Rows[e.RowIndex];
                _idSeleccionado = Convert.ToInt32(fila.Cells["Id_Rol"].Value);
                txtNombre.Text = fila.Cells["Nombre_Rol"].Value?.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value?.ToString();
                chkEstado.Checked = Convert.ToBoolean(fila.Cells["Estado"].Value);
                btnGuardar.Text = "Actualizar";
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!_idSeleccionado.HasValue)
            {
                MessageBox.Show("Seleccione un rol para eliminar", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmacion = MessageBox.Show("¿Esta seguro de eliminar este rol?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                var resultado = _rolController.eliminar(_idSeleccionado.Value);

                if (resultado == "ok")
                {
                    MessageBox.Show("Rol eliminado", "Exito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarRoles();
                    LimpiarFormulario();
                }
                else
                {
                    MessageBox.Show(resultado, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}