namespace GestionPracticasPreprofesionales
{
    partial class FrmReporteCertificacion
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
            this.btnCargarSello = new System.Windows.Forms.Button();
            this.picSelloInstitucional = new System.Windows.Forms.PictureBox();
            this.lblSello = new System.Windows.Forms.Label();
            this.chkAptoTitulacion = new System.Windows.Forms.CheckBox();
            this.dtpFechaEmision = new System.Windows.Forms.DateTimePicker();
            this.lblFechaEmision = new System.Windows.Forms.Label();
            this.txtHorasValidadas = new System.Windows.Forms.TextBox();
            this.lblHorasValidadas = new System.Windows.Forms.Label();
            this.cmbPeriodo = new System.Windows.Forms.ComboBox();
            this.lblPeriodo = new System.Windows.Forms.Label();
            this.cmbEstudiante = new System.Windows.Forms.ComboBox();
            this.lblEstudiante = new System.Windows.Forms.Label();
            this.cmbTipoReporte = new System.Windows.Forms.ComboBox();
            this.lblTipoReporte = new System.Windows.Forms.Label();
            this.txtCodigoCertificado = new System.Windows.Forms.TextBox();
            this.lblCodigoCertificado = new System.Windows.Forms.Label();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnGenerarReporte = new System.Windows.Forms.Button();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.dgvDatos = new System.Windows.Forms.DataGridView();
            this.colCertificado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstudiante = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPeriodo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoras = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colApto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlEncabezado.SuspendLayout();
            this.grpDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSelloInstitucional)).BeginInit();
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
            this.lblTitulo.Text = "Reportes y Certificación de Culminación";
            // grpDatos
            this.grpDatos.Controls.Add(this.btnCargarSello);
            this.grpDatos.Controls.Add(this.picSelloInstitucional);
            this.grpDatos.Controls.Add(this.lblSello);
            this.grpDatos.Controls.Add(this.chkAptoTitulacion);
            this.grpDatos.Controls.Add(this.dtpFechaEmision);
            this.grpDatos.Controls.Add(this.lblFechaEmision);
            this.grpDatos.Controls.Add(this.txtHorasValidadas);
            this.grpDatos.Controls.Add(this.lblHorasValidadas);
            this.grpDatos.Controls.Add(this.cmbPeriodo);
            this.grpDatos.Controls.Add(this.lblPeriodo);
            this.grpDatos.Controls.Add(this.cmbEstudiante);
            this.grpDatos.Controls.Add(this.lblEstudiante);
            this.grpDatos.Controls.Add(this.cmbTipoReporte);
            this.grpDatos.Controls.Add(this.lblTipoReporte);
            this.grpDatos.Controls.Add(this.txtCodigoCertificado);
            this.grpDatos.Controls.Add(this.lblCodigoCertificado);
            this.grpDatos.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpDatos.Location = new System.Drawing.Point(20, 65);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Size = new System.Drawing.Size(880, 185);
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Datos de Certificación y Reporte";
            // Campos izquierda y centro
            this.lblCodigoCertificado.AutoSize = true;
            this.lblCodigoCertificado.Location = new System.Drawing.Point(18, 30);
            this.lblCodigoCertificado.Text = "N° Certificado:";
            this.txtCodigoCertificado.Location = new System.Drawing.Point(120, 27);
            this.txtCodigoCertificado.Name = "txtCodigoCertificado";
            this.txtCodigoCertificado.Size = new System.Drawing.Size(140, 24);

            this.lblTipoReporte.AutoSize = true;
            this.lblTipoReporte.Location = new System.Drawing.Point(280, 30);
            this.lblTipoReporte.Text = "Tipo Reporte:";
            this.cmbTipoReporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoReporte.Items.AddRange(new object[] {
            "Certificado de Culminación",
            "Reporte Estadístico de Horas",
            "Reporte de Convenios Vigentes"});
            this.cmbTipoReporte.Location = new System.Drawing.Point(375, 27);
            this.cmbTipoReporte.Name = "cmbTipoReporte";
            this.cmbTipoReporte.Size = new System.Drawing.Size(260, 24);

            this.lblEstudiante.AutoSize = true;
            this.lblEstudiante.Location = new System.Drawing.Point(18, 70);
            this.lblEstudiante.Text = "Estudiante:";
            this.cmbEstudiante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstudiante.Items.AddRange(new object[] {
            "0924587123 - Joel Caizaguano",
            "0918273645 - María López"});
            this.cmbEstudiante.Location = new System.Drawing.Point(120, 67);
            this.cmbEstudiante.Name = "cmbEstudiante";
            this.cmbEstudiante.Size = new System.Drawing.Size(240, 24);

            this.lblPeriodo.AutoSize = true;
            this.lblPeriodo.Location = new System.Drawing.Point(380, 70);
            this.lblPeriodo.Text = "Periodo:";
            this.cmbPeriodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPeriodo.Items.AddRange(new object[] { "2026-CI", "2026-CII" });
            this.cmbPeriodo.Location = new System.Drawing.Point(445, 67);
            this.cmbPeriodo.Name = "cmbPeriodo";
            this.cmbPeriodo.Size = new System.Drawing.Size(190, 24);

            this.lblHorasValidadas.AutoSize = true;
            this.lblHorasValidadas.Location = new System.Drawing.Point(18, 110);
            this.lblHorasValidadas.Text = "Horas Total:";
            this.txtHorasValidadas.Location = new System.Drawing.Point(120, 107);
            this.txtHorasValidadas.Name = "txtHorasValidadas";
            this.txtHorasValidadas.Size = new System.Drawing.Size(140, 24);

            this.lblFechaEmision.AutoSize = true;
            this.lblFechaEmision.Location = new System.Drawing.Point(280, 110);
            this.lblFechaEmision.Text = "Fecha Emisión:";
            this.dtpFechaEmision.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaEmision.Location = new System.Drawing.Point(380, 107);
            this.dtpFechaEmision.Name = "dtpFechaEmision";
            this.dtpFechaEmision.Size = new System.Drawing.Size(140, 24);

            this.chkAptoTitulacion.AutoSize = true;
            this.chkAptoTitulacion.Checked = true;
            this.chkAptoTitulacion.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAptoTitulacion.Location = new System.Drawing.Point(120, 148);
            this.chkAptoTitulacion.Name = "chkAptoTitulacion";
            this.chkAptoTitulacion.Text = "Apto para proceso de titulación (Validación Final)";
            // PictureBox (Sello institucional)
            this.lblSello.AutoSize = true;
            this.lblSello.Location = new System.Drawing.Point(680, 20);
            this.lblSello.Text = "Sello / Firma Institucional:";
            this.picSelloInstitucional.BackColor = System.Drawing.Color.WhiteSmoke;
            this.picSelloInstitucional.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picSelloInstitucional.Location = new System.Drawing.Point(680, 42);
            this.picSelloInstitucional.Name = "picSelloInstitucional";
            this.picSelloInstitucional.Size = new System.Drawing.Size(170, 95);
            this.picSelloInstitucional.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.btnCargarSello.Location = new System.Drawing.Point(680, 143);
            this.btnCargarSello.Name = "btnCargarSello";
            this.btnCargarSello.Size = new System.Drawing.Size(170, 28);
            this.btnCargarSello.Text = "Cargar Sello...";
            this.btnCargarSello.Click += new System.EventHandler(this.btnCargarSello_Click);
            // Botones CRUD + Generar
            this.btnNuevo.BackColor = System.Drawing.Color.FromArgb(13, 59, 102);
            this.btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNuevo.ForeColor = System.Drawing.Color.White;
            this.btnNuevo.Location = new System.Drawing.Point(20, 260);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(105, 34);
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = false;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);

            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(13, 59, 102);
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(135, 260);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(105, 34);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            this.btnEditar.BackColor = System.Drawing.Color.FromArgb(13, 59, 102);
            this.btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEditar.ForeColor = System.Drawing.Color.White;
            this.btnEditar.Location = new System.Drawing.Point(250, 260);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(105, 34);
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = false;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);

            this.btnEliminar.BackColor = System.Drawing.Color.Firebrick;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Location = new System.Drawing.Point(365, 260);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(105, 34);
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            this.btnCancelar.BackColor = System.Drawing.Color.Gray;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(480, 260);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(105, 34);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            this.btnGenerarReporte.BackColor = System.Drawing.Color.SeaGreen;
            this.btnGenerarReporte.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerarReporte.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGenerarReporte.ForeColor = System.Drawing.Color.White;
            this.btnGenerarReporte.Location = new System.Drawing.Point(715, 260);
            this.btnGenerarReporte.Name = "btnGenerarReporte";
            this.btnGenerarReporte.Size = new System.Drawing.Size(185, 34);
            this.btnGenerarReporte.Text = "Emitir Certificado PDF";
            this.btnGenerarReporte.UseVisualStyleBackColor = false;
            this.btnGenerarReporte.Click += new System.EventHandler(this.btnGenerarReporte_Click);
            // Buscar & DataGridView
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBuscar.Location = new System.Drawing.Point(20, 308);
            this.lblBuscar.Text = "Buscar:";
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBuscar.Location = new System.Drawing.Point(80, 305);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(300, 24);

            this.dgvDatos.AllowUserToAddRows = false;
            this.dgvDatos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDatos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCertificado, this.colTipo, this.colEstudiante, this.colPeriodo, this.colHoras, this.colFecha, this.colApto});
            this.dgvDatos.Location = new System.Drawing.Point(20, 338);
            this.dgvDatos.Name = "dgvDatos";
            this.dgvDatos.ReadOnly = true;
            this.dgvDatos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDatos.Size = new System.Drawing.Size(880, 185);

            this.colCertificado.HeaderText = "N° Cert.";
            this.colTipo.HeaderText = "Tipo Reporte";
            this.colEstudiante.HeaderText = "Estudiante";
            this.colPeriodo.HeaderText = "Periodo";
            this.colHoras.HeaderText = "Horas";
            this.colFecha.HeaderText = "Emisión";
            this.colApto.HeaderText = "Apto Titulación";
            // FrmReporteCertificacion
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(920, 540);
            this.Controls.Add(this.dgvDatos);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.lblBuscar);
            this.Controls.Add(this.btnGenerarReporte);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.grpDatos);
            this.Controls.Add(this.pnlEncabezado);
            this.Name = "FrmReporteCertificacion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reportes y Certificación";
            this.Load += new System.EventHandler(this.FrmReporteCertificacion_Load);
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSelloInstitucional)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.Label lblCodigoCertificado;
        private System.Windows.Forms.TextBox txtCodigoCertificado;
        private System.Windows.Forms.Label lblTipoReporte;
        private System.Windows.Forms.ComboBox cmbTipoReporte;
        private System.Windows.Forms.Label lblEstudiante;
        private System.Windows.Forms.ComboBox cmbEstudiante;
        private System.Windows.Forms.Label lblPeriodo;
        private System.Windows.Forms.ComboBox cmbPeriodo;
        private System.Windows.Forms.Label lblHorasValidadas;
        private System.Windows.Forms.TextBox txtHorasValidadas;
        private System.Windows.Forms.Label lblFechaEmision;
        private System.Windows.Forms.DateTimePicker dtpFechaEmision;
        private System.Windows.Forms.CheckBox chkAptoTitulacion;
        private System.Windows.Forms.Label lblSello;
        private System.Windows.Forms.PictureBox picSelloInstitucional;
        private System.Windows.Forms.Button btnCargarSello;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnGenerarReporte;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.DataGridView dgvDatos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCertificado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstudiante;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPeriodo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoras;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApto;
    }
}