using System;
using System.Linq;
using System.Windows.Forms;

namespace GestionPracticasPreprofesionales
{
    public partial class FrmPrincipal : Form
    {
        private string _rol;

        public FrmPrincipal() : this("Administrador") { }

        public FrmPrincipal(string rol)
        {
            InitializeComponent();
            _rol = rol;
            ConfigurarPermisos();
        }

        private void ConfigurarPermisos()
        {
            this.Text = $"Sistema de Gestión de Prácticas Preprofesionales - Perfil: {_rol}";
            if (_rol != "Administrador")
            {
                mnuReportes.Enabled = false;
                mnuValidacion.Enabled = false;
            }
        }

        private void AbrirFormularioHijo<T>() where T : Form, new()
        {
            Form abierto = this.MdiChildren.FirstOrDefault(f => f is T);
            if (abierto != null)
            {
                abierto.BringToFront();
                return;
            }
            T frm = new T();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuInicio_Click(object sender, EventArgs e)
        {
            foreach (Form hijo in this.MdiChildren)
                hijo.Close();
        }

        private void mnuAdministradores_Click(object sender, EventArgs e) => AbrirFormularioHijo<FrmAdministrador>();
        private void mnuDocumentoValidacion_Click(object sender, EventArgs e) => AbrirFormularioHijo<FrmDocumentoValidacion>();
        private void mnuReporteCertificacion_Click(object sender, EventArgs e) => AbrirFormularioHijo<FrmReporteCertificacion>();

        private void ModuloOtroIntegrante_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Este módulo corresponde a otro integrante del Grupo G05.", "Módulo Externo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuCerrarSesion_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}