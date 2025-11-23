namespace _02_CRUD.Vistas.Dashboad
{
    using _02_CRUD.Vistas.Usuarios;
    using _02_CRUD.Vistas.Roles;

    public partial class frm_dashboard : Form
    {
        public frm_dashboard()
        {
            InitializeComponent();
        }

        // ===== MENU USUARIOS (existente) =====
        private void listaDeUsuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_lista_usuarios = new frm_lista_usuarios();
            frm_lista_usuarios.ShowDialog();
        }

        private void agregaUsuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_insrtar = new frm_insertar_usuario();
            frm_insrtar.ShowDialog();
        }

        private void editarUsuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_lista_usuarios = new frm_lista_usuarios();
            frm_lista_usuarios.ShowDialog();
        }

        // ===== NUEVO: CRUD USUARIOS CON EF CORE =====
        private void usuariosCRUDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new frm_usuarios_crud();
            frm.ShowDialog();
        }

      
        private void rolesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new frm_roles();
            frm.ShowDialog();
        }

        private void rolesToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            var frm = new _02_CRUD.Vistas.Roles.frm_roles();
            frm.ShowDialog();
        }

        private void usuariosCRUDToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            var frm = new _02_CRUD.Vistas.Usuarios.frm_usuarios_crud();
            frm.ShowDialog();
        }
    }
}