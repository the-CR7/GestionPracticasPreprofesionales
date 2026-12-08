namespace GestionPracticasPreprofesionales
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.mnsPrincipal = new System.Windows.Forms.MenuStrip();
            this.mnuInicio = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuConvenios = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEstudiantes = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSeguimiento = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEvaluacion = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReportes = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReporteCertificacion = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuValidacion = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDocumentoValidacion = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAdministradores = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCerrarSesion = new System.Windows.Forms.ToolStripMenuItem();
            this.mnsPrincipal.SuspendLayout();
            this.SuspendLayout();
            // mnsPrincipal
            this.mnsPrincipal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.mnsPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuInicio,
            this.mnuConvenios,
            this.mnuEstudiantes,
            this.mnuSeguimiento,
            this.mnuEvaluacion,
            this.mnuReportes,
            this.mnuValidacion,
            this.mnuCerrarSesion});
            this.mnsPrincipal.Location = new System.Drawing.Point(0, 0);
            this.mnsPrincipal.Name = "mnsPrincipal";
            this.mnsPrincipal.Size = new System.Drawing.Size(1024, 27);
            // Menús principales
            this.mnuInicio.Name = "mnuInicio";
            this.mnuInicio.Text = "Inicio";
            this.mnuInicio.Click += new System.EventHandler(this.mnuInicio_Click);

            this.mnuConvenios.Name = "mnuConvenios";
            this.mnuConvenios.Text = "Convenios";
            this.mnuConvenios.Click += new System.EventHandler(this.ModuloOtroIntegrante_Click);

            this.mnuEstudiantes.Name = "mnuEstudiantes";
            this.mnuEstudiantes.Text = "Postulación y Estudiantes";
            this.mnuEstudiantes.Click += new System.EventHandler(this.ModuloOtroIntegrante_Click);

            this.mnuSeguimiento.Name = "mnuSeguimiento";
            this.mnuSeguimiento.Text = "Seguimiento";
            this.mnuSeguimiento.Click += new System.EventHandler(this.ModuloOtroIntegrante_Click);

            this.mnuEvaluacion.Name = "mnuEvaluacion";
            this.mnuEvaluacion.Text = "Evaluación";
            this.mnuEvaluacion.Click += new System.EventHandler(this.ModuloOtroIntegrante_Click);

            // mnuReportes
            this.mnuReportes.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuReporteCertificacion});
            this.mnuReportes.Name = "mnuReportes";
            this.mnuReportes.Text = "Reportes y Certificación";

            this.mnuReporteCertificacion.Name = "mnuReporteCertificacion";
            this.mnuReporteCertificacion.Text = "Certificados y Reportes Finales";
            this.mnuReporteCertificacion.Click += new System.EventHandler(this.mnuReporteCertificacion_Click);

            // mnuValidacion
            this.mnuValidacion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDocumentoValidacion,
            this.mnuAdministradores});
            this.mnuValidacion.Name = "mnuValidacion";
            this.mnuValidacion.Text = "Validación Institucional";

            this.mnuDocumentoValidacion.Name = "mnuDocumentoValidacion";
            this.mnuDocumentoValidacion.Text = "Validación de Documentos";
            this.mnuDocumentoValidacion.Click += new System.EventHandler(this.mnuDocumentoValidacion_Click);

            this.mnuAdministradores.Name = "mnuAdministradores";
            this.mnuAdministradores.Text = "Gestión de Administradores";
            this.mnuAdministradores.Click += new System.EventHandler(this.mnuAdministradores_Click);

            this.mnuCerrarSesion.Name = "mnuCerrarSesion";
            this.mnuCerrarSesion.Text = "Cerrar Sesión";
            this.mnuCerrarSesion.Click += new System.EventHandler(this.mnuCerrarSesion_Click);

            // FrmPrincipal
            this.ClientSize = new System.Drawing.Size(1024, 650);
            this.Controls.Add(this.mnsPrincipal);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.mnsPrincipal;
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema de Gestión de Prácticas Preprofesionales - UG";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.mnsPrincipal.ResumeLayout(false);
            this.mnsPrincipal.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip mnsPrincipal;
        private System.Windows.Forms.ToolStripMenuItem mnuInicio;
        private System.Windows.Forms.ToolStripMenuItem mnuConvenios;
        private System.Windows.Forms.ToolStripMenuItem mnuEstudiantes;
        private System.Windows.Forms.ToolStripMenuItem mnuSeguimiento;
        private System.Windows.Forms.ToolStripMenuItem mnuEvaluacion;
        private System.Windows.Forms.ToolStripMenuItem mnuReportes;
        private System.Windows.Forms.ToolStripMenuItem mnuReporteCertificacion;
        private System.Windows.Forms.ToolStripMenuItem mnuValidacion;
        private System.Windows.Forms.ToolStripMenuItem mnuDocumentoValidacion;
        private System.Windows.Forms.ToolStripMenuItem mnuAdministradores;
        private System.Windows.Forms.ToolStripMenuItem mnuCerrarSesion;
    }
}