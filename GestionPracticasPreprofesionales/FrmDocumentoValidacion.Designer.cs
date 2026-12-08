namespace GestionPracticasPreprofesionales
{
    partial class FrmDocumentoValidacion
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.grpDatos = new System.Windows.Forms.GroupBox();
            this.grpEstado = new System.Windows.Forms.GroupBox();
            this.rdbRechazado = new System.Windows.Forms.RadioButton();
            this.rdbAprobado = new System.Windows.Forms.RadioButton();
            this.rdbPendiente = new System.Windows.Forms.RadioButton();
            this.lstRequisitos = new System.Windows.Forms.ListBox();
            this.lblRequisitos = new System.Windows.Forms.Label();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.lblObservaciones = new System.Windows.Forms.Label();
            this.dtpFechaRevision = new System.Windows.Forms.DateTimePicker();
            this.lblFechaRevision = new System.Windows.Forms.Label();
            this.cmbValidador = new System.Windows.Forms.ComboBox();
            this.lblValidador = new System.Windows.Forms.Label();
            this.cmbTipoDocumento = new System.Windows.Forms.ComboBox();
            this.lblTipoDocumento = new System.Windows.Forms.Label();
            this.cmbEstudiante = new System.Windows.Forms.ComboBox();
            this.lblEstudiante = new System.Windows.Forms.Label();
            this.txtCodigoDoc = new System.Windows.Forms.TextBox();
            this.lblCodigoDoc = new System.Windows.Forms.Label();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.dgvDatos = new System.Windows.Forms.DataGridView();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstudiante = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValidador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlEncabezado.SuspendLayout();
            this.grpDatos.SuspendLayout();
            this.grpEstado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).BeginInit();
            this.SuspendLayout();
            // pnlEncabezado
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(13, 59, 102);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(920, 55);
            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(350, 25);
            this.lblTitulo.Text = "Validación Institucional de Documentos";
            // grpDatos
            this.grpDatos.Controls.Add(this.grpEstado);
            this.grpDatos.Controls.Add(this.lstRequisitos);
            this.grpDatos.Controls.Add(this.lblRequisitos);
            this.grpDatos.Controls.Add(this.txtObservaciones);
            this.grpDatos.Controls.Add(this.lblObservaciones);
            this.grpDatos.Controls.Add(this.dtpFechaRevision);
            this.grpDatos.Controls.Add(this.lblFechaRevision);
            this.grpDatos.Controls.Add(this.cmbValidador);
            this.grpDatos.Controls.Add(this.lblValidador);
            this.grpDatos.Controls.Add(this.cmbTipoDocumento);
            this.grpDatos.Controls.Add(this.lblTipoDocumento);
            this.grpDatos.Controls.Add(this.cmbEstudiante);
            this.grpDatos.Controls.Add(this.lblEstudiante);
            this.grpDatos.Controls.Add(this.txtCodigoDoc);
            this.grpDatos.Controls.Add(this.lblCodigoDoc);
            this.grpDatos.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpDatos.Location = new System.Drawing.Point(20, 65);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Size = new System.Drawing.Size(880, 195);
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Datos del Documento a Validar";
            // lblCodigoDoc & txtCodigoDoc
            this.lblCodigoDoc.AutoSize = true;
            this.lblCodigoDoc.Location = new System.Drawing.Point(18, 30);
            this.lblCodigoDoc.Name = "lblCodigoDoc";
            this.lblCodigoDoc.Text = "Código Doc.:";
            this.txtCodigoDoc.Location = new System.Drawing.Point(110, 27);
            this.txtCodigoDoc.Name = "txtCodigoDoc";
            this.txtCodigoDoc.Size = new System.Drawing.Size(130, 24);
            // lblEstudiante & cmbEstudiante
            this.lblEstudiante.AutoSize = true;
            this.lblEstudiante.Location = new System.Drawing.Point(260, 30);
            this.lblEstudiante.Name = "lblEstudiante";
            this.lblEstudiante.Text = "Estudiante:";
            this.cmbEstudiante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstudiante.Items.AddRange(new object[] {
            "0924587123 - Joel Caizaguano",
            "0918273645 - María López",
            "0956473829 - Carlos Vera"});
            this.cmbEstudiante.Location = new System.Drawing.Point(340, 27);
            this.cmbEstudiante.Name = "cmbEstudiante";
            this.cmbEstudiante.Size = new System.Drawing.Size(230, 24);
            // lblTipoDocumento & cmbTipoDocumento
            this.lblTipoDocumento.AutoSize = true;
            this.lblTipoDocumento.Location = new System.Drawing.Point(18, 70);
            this.lblTipoDocumento.Name = "lblTipoDocumento";
            this.lblTipoDocumento.Text = "Documento:";
            this.cmbTipoDocumento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoDocumento.Items.AddRange(new object[] {
            "Carta de Aceptación",
            "Bitácoras Semanales",
            "Certificado Empresarial",
            "Informe Final de Prácticas"});
            this.cmbTipoDocumento.Location = new System.Drawing.Point(110, 67);
            this.cmbTipoDocumento.Name = "cmbTipoDocumento";
            this.cmbTipoDocumento.Size = new System.Drawing.Size(210, 24);
            // lblValidador & cmbValidador
            this.lblValidador.AutoSize = true;
            this.lblValidador.Location = new System.Drawing.Point(340, 70);
            this.lblValidador.Name = "lblValidador";
            this.lblValidador.Text = "Validador:";
            this.cmbValidador.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbValidador.Items.AddRange(new object[] {
            "Ing. Roberto Sánchez",
            "Mgs. Elena Morales"});
            this.cmbValidador.Location = new System.Drawing.Point(410, 67);
            this.cmbValidador.Name = "cmbValidador";
            this.cmbValidador.Size = new System.Drawing.Size(160, 24);
            // lblFechaRevision & dtpFechaRevision
            this.lblFechaRevision.AutoSize = true;
            this.lblFechaRevision.Location = new System.Drawing.Point(18, 110);
            this.lblFechaRevision.Name = "lblFechaRevision";
            this.lblFechaRevision.Text = "Fecha Rev.:";
            this.dtpFechaRevision.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaRevision.Location = new System.Drawing.Point(110, 107);
            this.dtpFechaRevision.Name = "dtpFechaRevision";
            this.dtpFechaRevision.Size = new System.Drawing.Size(130, 24);
            // lblObservaciones & txtObservaciones
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Location = new System.Drawing.Point(18, 150);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Text = "Observación:";
            this.txtObservaciones.Location = new System.Drawing.Point(110, 147);
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.Size = new System.Drawing.Size(460, 24);
            // grpEstado (RadioButtons)
            this.grpEstado.Controls.Add(this.rdbRechazado);
            this.grpEstado.Controls.Add(this.rdbAprobado);
            this.grpEstado.Controls.Add(this.rdbPendiente);
            this.grpEstado.Location = new System.Drawing.Point(260, 98);
            this.grpEstado.Name = "grpEstado";
            this.grpEstado.Size = new System.Drawing.Size(310, 42);
            this.grpEstado.TabStop = false;
            this.grpEstado.Text = "Estado de Validación";
            this.rdbPendiente.AutoSize = true;
            this.rdbPendiente.Checked = true;
            this.rdbPendiente.Location = new System.Drawing.Point(10, 17);
            this.rdbPendiente.Name = "rdbPendiente";
            this.rdbPendiente.Text = "Pendiente";
            this.rdbAprobado.AutoSize = true;
            this.rdbAprobado.Location = new System.Drawing.Point(105, 17);
            this.rdbAprobado.Name = "rdbAprobado";
            this.rdbAprobado.Text = "Aprobado";
            this.rdbRechazado.AutoSize = true;
            this.rdbRechazado.Location = new System.Drawing.Point(200, 17);
            this.rdbRechazado.Name = "rdbRechazado";
            this.rdbRechazado.Text = "Rechazado";
            // lblRequisitos & lstRequisitos (ListBox)
            this.lblRequisitos.AutoSize = true;
            this.lblRequisitos.Location = new System.Drawing.Point(590, 25);
            this.lblRequisitos.Name = "lblRequisitos";
            this.lblRequisitos.Text = "Checklist de Requisitos:";
            this.lstRequisitos.Items.AddRange(new object[] {
            "✓ Horas mínimas cumplidas (240h)",
            "✓ Firma y sello empresarial",
            "✓ Evaluación tutor aprobada",
            "✓ Informe técnico sin observaciones"});
            this.lstRequisitos.Location = new System.Drawing.Point(590, 47);
            this.lstRequisitos.Name = "lstRequisitos";
            this.lstRequisitos.Size = new System.Drawing.Size(270, 125);
            // Botones CRUD
            this.btnNuevo.BackColor = System.Drawing.Color.FromArgb(13, 59, 102);
            this.btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNuevo.ForeColor = System.Drawing.Color.White;
            this.btnNuevo.Location = new System.Drawing.Point(20, 270);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(105, 34);
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = false;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);

            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(13, 59, 102);
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(135, 270);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(105, 34);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            this.btnEditar.BackColor = System.Drawing.Color.FromArgb(13, 59, 102);
            this.btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEditar.ForeColor = System.Drawing.Color.White;
            this.btnEditar.Location = new System.Drawing.Point(250, 270);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(105, 34);
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = false;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);

            this.btnEliminar.BackColor = System.Drawing.Color.Firebrick;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Location = new System.Drawing.Point(365, 270);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(105, 34);
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            this.btnCancelar.BackColor = System.Drawing.Color.Gray;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(480, 270);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(105, 34);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // Buscar & DataGridView
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBuscar.Location = new System.Drawing.Point(20, 318);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Text = "Buscar:";
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBuscar.Location = new System.Drawing.Point(80, 315);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(300, 24);

            this.dgvDatos.AllowUserToAddRows = false;
            this.dgvDatos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDatos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCodigo, this.colEstudiante, this.colTipo, this.colFecha, this.colEstado, this.colValidador});
            this.dgvDatos.Location = new System.Drawing.Point(20, 348);
            this.dgvDatos.Name = "dgvDatos";
            this.dgvDatos.ReadOnly = true;
            this.dgvDatos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDatos.Size = new System.Drawing.Size(880, 175);

            this.colCodigo.HeaderText = "Código";
            this.colEstudiante.HeaderText = "Estudiante";
            this.colTipo.HeaderText = "Documento";
            this.colFecha.HeaderText = "Fecha Rev.";
            this.colEstado.HeaderText = "Estado";
            this.colValidador.HeaderText = "Validador";
            // FrmDocumentoValidacion
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(920, 540);
            this.Controls.Add(this.dgvDatos);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.lblBuscar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.grpDatos);
            this.Controls.Add(this.pnlEncabezado);
            this.Name = "FrmDocumentoValidacion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Validación de Documentos";
            this.Load += new System.EventHandler(this.FrmDocumentoValidacion_Load);
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            this.grpEstado.ResumeLayout(false);
            this.grpEstado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.Label lblCodigoDoc;
        private System.Windows.Forms.TextBox txtCodigoDoc;
        private System.Windows.Forms.Label lblEstudiante;
        private System.Windows.Forms.ComboBox cmbEstudiante;
        private System.Windows.Forms.Label lblTipoDocumento;
        private System.Windows.Forms.ComboBox cmbTipoDocumento;
        private System.Windows.Forms.Label lblValidador;
        private System.Windows.Forms.ComboBox cmbValidador;
        private System.Windows.Forms.Label lblFechaRevision;
        private System.Windows.Forms.DateTimePicker dtpFechaRevision;
        private System.Windows.Forms.Label lblObservaciones;
        private System.Windows.Forms.TextBox txtObservaciones;
        private System.Windows.Forms.GroupBox grpEstado;
        private System.Windows.Forms.RadioButton rdbPendiente;
        private System.Windows.Forms.RadioButton rdbAprobado;
        private System.Windows.Forms.RadioButton rdbRechazado;
        private System.Windows.Forms.Label lblRequisitos;
        private System.Windows.Forms.ListBox lstRequisitos;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.DataGridView dgvDatos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstudiante;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValidador;
    }
}