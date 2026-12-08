using System;
using System.Windows.Forms;

namespace GestionPracticasPreprofesionales
{
    public partial class FrmDocumentoValidacion : Form
    {
        public FrmDocumentoValidacion()
        {
            InitializeComponent();
        }

        private void FrmDocumentoValidacion_Load(object sender, EventArgs e)
        {
            dgvDatos.Rows.Add("DOC-001", "Joel Caizaguano", "Informe Final de Prácticas", "08/12/2026", "Aprobado", "Ing. Roberto Sánchez");
            dgvDatos.Rows.Add("DOC-002", "María López", "Certificado Empresarial", "08/12/2026", "Pendiente", "Mgs. Elena Morales");
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtCodigoDoc.Clear();
            txtObservaciones.Clear();
            cmbEstudiante.SelectedIndex = -1;
            cmbTipoDocumento.SelectedIndex = -1;
            cmbValidador.SelectedIndex = -1;
            rdbPendiente.Checked = true;
            txtCodigoDoc.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Validación documental preparada para el 2do Parcial.", "CRUD - Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.CurrentRow != null)
            {
                txtCodigoDoc.Text = dgvDatos.CurrentRow.Cells[0].Value?.ToString();
                cmbTipoDocumento.Text = dgvDatos.CurrentRow.Cells[2].Value?.ToString();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.CurrentRow != null)
                MessageBox.Show("Eliminación de validación preparada para el 2do Parcial.", "CRUD - Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnCancelar_Click(object sender, EventArgs e) => btnNuevo_Click(sender, e);
    }
}