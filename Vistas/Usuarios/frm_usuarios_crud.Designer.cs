namespace _02_CRUD.Vistas.Usuarios
{
    partial class frm_usuarios_crud
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitulo = new Label();
            this.lblNombreLabel = new Label();
            this.txtNombre = new TextBox();
            this.lblApellido = new Label();
            this.txtApellido = new TextBox();
            this.lblCedula = new Label();
            this.txtCedula = new TextBox();
            this.lblCorreo = new Label();
            this.txtCorreo = new TextBox();
            this.lblContrasenia = new Label();
            this.txtContrasenia = new TextBox();
            this.lblRol = new Label();
            this.cmbRol = new ComboBox();
            this.chkEstado = new CheckBox();
            this.btnGuardar = new Button();
            this.btnNuevo = new Button();
            this.btnEliminar = new Button();
            this.btnCerrar = new Button();
            this.dgvUsuarios = new DataGridView();
            this.lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).BeginInit();
            this.SuspendLayout();

           
            this.lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitulo.Location = new Point(12, 9);
            this.lblTitulo.Size = new Size(250, 30);
            this.lblTitulo.Text = "Gestion de Usuarios";

            this.lblNombreLabel.Location = new Point(12, 50);
            this.lblNombreLabel.Size = new Size(100, 20);
            this.lblNombreLabel.Text = "Nombre:";
            this.txtNombre.Location = new Point(12, 72);
            this.txtNombre.Size = new Size(280, 27);

            
            this.lblApellido.Location = new Point(12, 105);
            this.lblApellido.Size = new Size(100, 20);
            this.lblApellido.Text = "Apellido:";
            this.txtApellido.Location = new Point(12, 127);
            this.txtApellido.Size = new Size(280, 27);

           
            this.lblCedula.Location = new Point(12, 160);
            this.lblCedula.Size = new Size(100, 20);
            this.lblCedula.Text = "Cedula:";
            this.txtCedula.Location = new Point(12, 182);
            this.txtCedula.Size = new Size(280, 27);

       
            this.lblCorreo.Location = new Point(12, 215);
            this.lblCorreo.Size = new Size(100, 20);
            this.lblCorreo.Text = "Correo:";
            this.txtCorreo.Location = new Point(12, 237);
            this.txtCorreo.Size = new Size(280, 27);

          
            this.lblContrasenia.Location = new Point(12, 270);
            this.lblContrasenia.Size = new Size(280, 20);
            this.lblContrasenia.Text = "Contrasenia:";
            this.txtContrasenia.Location = new Point(12, 292);
            this.txtContrasenia.Size = new Size(280, 27);
            this.txtContrasenia.PasswordChar = '*';

     
            this.lblRol.Location = new Point(12, 325);
            this.lblRol.Size = new Size(100, 20);
            this.lblRol.Text = "Rol:";
            this.cmbRol.Location = new Point(12, 347);
            this.cmbRol.Size = new Size(280, 27);
            this.cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;

        
            this.chkEstado.Location = new Point(12, 385);
            this.chkEstado.Size = new Size(100, 24);
            this.chkEstado.Text = "Activo";
            this.chkEstado.Checked = true;

           
            this.btnGuardar.BackColor = Color.FromArgb(0, 122, 204);
            this.btnGuardar.ForeColor = Color.White;
            this.btnGuardar.FlatStyle = FlatStyle.Flat;
            this.btnGuardar.Location = new Point(12, 420);
            this.btnGuardar.Size = new Size(70, 32);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new EventHandler(this.btnGuardar_Click);

    
            this.btnNuevo.FlatStyle = FlatStyle.Flat;
            this.btnNuevo.Location = new Point(88, 420);
            this.btnNuevo.Size = new Size(70, 32);
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.Click += new EventHandler(this.btnNuevo_Click);

         
            this.btnEliminar.BackColor = Color.FromArgb(220, 53, 69);
            this.btnEliminar.ForeColor = Color.White;
            this.btnEliminar.FlatStyle = FlatStyle.Flat;
            this.btnEliminar.Location = new Point(164, 420);
            this.btnEliminar.Size = new Size(70, 32);
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new EventHandler(this.btnEliminar_Click);

          
            this.btnCerrar.FlatStyle = FlatStyle.Flat;
            this.btnCerrar.Location = new Point(240, 420);
            this.btnCerrar.Size = new Size(70, 32);
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.Click += new EventHandler(this.btnCerrar_Click);

           
            this.dgvUsuarios.Location = new Point(310, 50);
            this.dgvUsuarios.Size = new Size(560, 380);
            this.dgvUsuarios.CellClick += new DataGridViewCellEventHandler(this.dgvUsuarios_CellClick);

           
            this.lblTotal.Location = new Point(310, 435);
            this.lblTotal.Size = new Size(200, 23);
            this.lblTotal.Text = "Total: 0 usuarios";

           
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(884, 471);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblNombreLabel);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblApellido);
            this.Controls.Add(this.txtApellido);
            this.Controls.Add(this.lblCedula);
            this.Controls.Add(this.txtCedula);
            this.Controls.Add(this.lblCorreo);
            this.Controls.Add(this.txtCorreo);
            this.Controls.Add(this.lblContrasenia);
            this.Controls.Add(this.txtContrasenia);
            this.Controls.Add(this.lblRol);
            this.Controls.Add(this.cmbRol);
            this.Controls.Add(this.chkEstado);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.dgvUsuarios);
            this.Controls.Add(this.lblTotal);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frm_usuarios_crud";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Administracion de Usuarios";
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblNombreLabel;
        private TextBox txtNombre;
        private Label lblApellido;
        private TextBox txtApellido;
        private Label lblCedula;
        private TextBox txtCedula;
        private Label lblCorreo;
        private TextBox txtCorreo;
        private Label lblContrasenia;
        private TextBox txtContrasenia;
        private Label lblRol;
        private ComboBox cmbRol;
        private CheckBox chkEstado;
        private Button btnGuardar;
        private Button btnNuevo;
        private Button btnEliminar;
        private Button btnCerrar;
        private DataGridView dgvUsuarios;
        private Label lblTotal;
    }
}