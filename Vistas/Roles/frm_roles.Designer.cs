namespace _02_CRUD.Vistas.Roles
{
    partial class frm_roles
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
            this.lblNombre = new Label();
            this.txtNombre = new TextBox();
            this.lblDescripcion = new Label();
            this.txtDescripcion = new TextBox();
            this.chkEstado = new CheckBox();
            this.btnGuardar = new Button();
            this.btnNuevo = new Button();
            this.btnEliminar = new Button();
            this.btnCerrar = new Button();
            this.dgvRoles = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoles)).BeginInit();
            this.SuspendLayout();

            
            this.lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitulo.Location = new Point(12, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new Size(200, 30);
            this.lblTitulo.Text = "Gestion de Roles";

            
            this.lblNombre.Location = new Point(12, 50);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new Size(120, 23);
            this.lblNombre.Text = "Nombre del Rol:";

          
            this.txtNombre.Location = new Point(12, 73);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new Size(280, 27);
            this.txtNombre.MaxLength = 50;

          
            this.lblDescripcion.Location = new Point(12, 110);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new Size(100, 23);
            this.lblDescripcion.Text = "Descripcion:";

          
            this.txtDescripcion.Location = new Point(12, 133);
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new Size(280, 60);
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.MaxLength = 200;

          
            this.chkEstado.Location = new Point(12, 200);
            this.chkEstado.Name = "chkEstado";
            this.chkEstado.Size = new Size(100, 24);
            this.chkEstado.Text = "Activo";
            this.chkEstado.Checked = true;

         
            this.btnGuardar.BackColor = Color.FromArgb(0, 122, 204);
            this.btnGuardar.ForeColor = Color.White;
            this.btnGuardar.FlatStyle = FlatStyle.Flat;
            this.btnGuardar.Location = new Point(12, 235);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new Size(75, 30);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new EventHandler(this.btnGuardar_Click);

          
            this.btnNuevo.FlatStyle = FlatStyle.Flat;
            this.btnNuevo.Location = new Point(93, 235);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new Size(75, 30);
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.Click += new EventHandler(this.btnNuevo_Click);

            
            this.btnEliminar.BackColor = Color.FromArgb(220, 53, 69);
            this.btnEliminar.ForeColor = Color.White;
            this.btnEliminar.FlatStyle = FlatStyle.Flat;
            this.btnEliminar.Location = new Point(174, 235);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new Size(75, 30);
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new EventHandler(this.btnEliminar_Click);

           
            this.btnCerrar.FlatStyle = FlatStyle.Flat;
            this.btnCerrar.Location = new Point(255, 235);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new Size(75, 30);
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.Click += new EventHandler(this.btnCerrar_Click);

          
            this.dgvRoles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRoles.Location = new Point(310, 50);
            this.dgvRoles.Name = "dgvRoles";
            this.dgvRoles.Size = new Size(460, 215);
            this.dgvRoles.CellClick += new DataGridViewCellEventHandler(this.dgvRoles_CellClick);

          
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(784, 281);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblDescripcion);
            this.Controls.Add(this.txtDescripcion);
            this.Controls.Add(this.chkEstado);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.dgvRoles);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frm_roles";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Administracion de Roles";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoles)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private CheckBox chkEstado;
        private Button btnGuardar;
        private Button btnNuevo;
        private Button btnEliminar;
        private Button btnCerrar;
        private DataGridView dgvRoles;
    }
}
