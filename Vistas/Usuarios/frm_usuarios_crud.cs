using _02_CRUD.Controladores;
using _02_CRUD.Modelos;

namespace _02_CRUD.Vistas.Usuarios
{
    public partial class frm_usuarios_crud : Form
    {
        private readonly Usuario_Controller_EF _usuarioController;
        private readonly Rol_Controller _rolController;
        private int? _idSeleccionado = null;

        public frm_usuarios_crud()
        {
            InitializeComponent();
            _usuarioController = new Usuario_Controller_EF();
            _rolController = new Rol_Controller();
            ConfigurarFormulario();
        }

        private void ConfigurarFormulario()
        {
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            CargarRoles();
            CargarUsuarios();
            LimpiarFormulario();
        }

        private void CargarRoles()
        {
            try
            {
                var roles = _rolController.obtenerActivos();
                cmbRol.DataSource = null;
                cmbRol.DataSource = roles;
                cmbRol.DisplayMember = "Nombre_Rol";
                cmbRol.ValueMember = "Id_Rol";
                cmbRol.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar roles: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarUsuarios()
        {
            try
            {
                var usuarios = _usuarioController.obtenerTodos();

                var lista = usuarios.Select(u => new
                {
                    u.Id_Usuario,
                    NombreCompleto = $"{u.Nombre_Usuario} {u.Apellido_Usuario}",
                    u.Cedula_Usuario,
                    u.Correo_Usuario,
                    Rol = u.Rol != null ? u.Rol.Nombre_Rol : "Sin asignar",
                    Activo = u.Estado ? "Si" : "No",
                    Fecha = u.Fecha_Ingreso.ToString("dd/MM/yyyy")
                }).ToList();

                dgvUsuarios.DataSource = lista;

                if (dgvUsuarios.Columns.Count > 0)
                {
                    if (dgvUsuarios.Columns.Contains("Id_Usuario"))
                        dgvUsuarios.Columns["Id_Usuario"].HeaderText = "ID";

                    if (dgvUsuarios.Columns.Contains("NombreCompleto"))
                        dgvUsuarios.Columns["NombreCompleto"].HeaderText = "Nombre";

                    if (dgvUsuarios.Columns.Contains("Cedula_Usuario"))
                        dgvUsuarios.Columns["Cedula_Usuario"].HeaderText = "Cedula";

                    if (dgvUsuarios.Columns.Contains("Correo_Usuario"))
                        dgvUsuarios.Columns["Correo_Usuario"].HeaderText = "Correo";

                    if (dgvUsuarios.Columns.Contains("Rol"))
                        dgvUsuarios.Columns["Rol"].HeaderText = "Rol";

                    if (dgvUsuarios.Columns.Contains("Activo"))
                        dgvUsuarios.Columns["Activo"].HeaderText = "Activo";

                    if (dgvUsuarios.Columns.Contains("Fecha"))
                        dgvUsuarios.Columns["Fecha"].HeaderText = "Fecha";
                }

                lblTotal.Text = $"Total: {usuarios.Count} usuarios";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar usuarios: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormulario()
        {
            _idSeleccionado = null;
            txtNombre.Clear();
            txtApellido.Clear();
            txtCedula.Clear();
            txtCorreo.Clear();
            txtContrasenia.Clear();
            cmbRol.SelectedIndex = -1;
            chkEstado.Checked = true;
            btnGuardar.Text = "Guardar";
            lblContrasenia.Text = "Contrasenia:";
            txtNombre.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es requerido", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("El apellido es requerido", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtApellido.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCedula.Text))
            {
                MessageBox.Show("La cedula es requerida", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCedula.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCorreo.Text) || !txtCorreo.Text.Contains("@"))
            {
                MessageBox.Show("Ingrese un correo valido", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCorreo.Focus();
                return;
            }
            if (!_idSeleccionado.HasValue && string.IsNullOrWhiteSpace(txtContrasenia.Text))
            {
                MessageBox.Show("La contrasenia es requerida", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContrasenia.Focus();
                return;
            }

            var usuario = new Usuario_Model
            {
                Nombre_Usuario = txtNombre.Text.Trim(),
                Apellido_Usuario = txtApellido.Text.Trim(),
                Cedula_Usuario = txtCedula.Text.Trim(),
                Correo_Usuario = txtCorreo.Text.Trim(),
                contasenia = txtContrasenia.Text,
                Estado = chkEstado.Checked,
                Id_Rol = cmbRol.SelectedValue != null ? (int?)cmbRol.SelectedValue : null
            };

            string resultado;

            if (_idSeleccionado.HasValue)
            {
                usuario.Id_Usuario = _idSeleccionado.Value;
                resultado = _usuarioController.actualizar(usuario);
            }
            else
            {
                resultado = _usuarioController.insertar(usuario);
            }

            if (resultado == "ok")
            {
                MessageBox.Show(_idSeleccionado.HasValue ? "Usuario actualizado" : "Usuario creado",
                    "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarUsuarios();
                LimpiarFormulario();
            }
            else
            {
                MessageBox.Show(resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var idUsuario = Convert.ToInt32(dgvUsuarios.Rows[e.RowIndex].Cells["Id_Usuario"].Value);
                var usuario = _usuarioController.obtenerPorId(idUsuario);

                if (usuario != null)
                {
                    _idSeleccionado = usuario.Id_Usuario;
                    txtNombre.Text = usuario.Nombre_Usuario;
                    txtApellido.Text = usuario.Apellido_Usuario;
                    txtCedula.Text = usuario.Cedula_Usuario;
                    txtCorreo.Text = usuario.Correo_Usuario;
                    txtContrasenia.Clear();
                    chkEstado.Checked = usuario.Estado;

                    if (usuario.Id_Rol.HasValue)
                        cmbRol.SelectedValue = usuario.Id_Rol.Value;
                    else
                        cmbRol.SelectedIndex = -1;

                    btnGuardar.Text = "Actualizar";
                    lblContrasenia.Text = "Contrasenia: (vacio = mantener)";
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!_idSeleccionado.HasValue)
            {
                MessageBox.Show("Seleccione un usuario para eliminar", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmacion = MessageBox.Show("Esta seguro de eliminar este usuario?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                var resultado = _usuarioController.eliminar(_idSeleccionado.Value);

                if (resultado == "ok")
                {
                    MessageBox.Show("Usuario eliminado", "Exito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarUsuarios();
                    LimpiarFormulario();
                }
                else
                {
                    MessageBox.Show(resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
