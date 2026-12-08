using System;
using System.Windows.Forms;

namespace GestionPracticasPreprofesionales
{
    public partial class FrmReporteCertificacion : Form
    {
        public FrmReporteCertificacion()
        {
            InitializeComponent();
        }

        private void FrmReporteCertificacion_Load(object sender, EventArgs e)
        {
            dgvDatos.Rows.Add("CERT-2026-01", "Certificado de Culminación", "Joel Caizaguano", "2026-CII", "240", "08/12/2026", "Sí");
            dgvDatos.Rows.Add("CERT-2026-02", "Reporte Estadístico de Horas", "María López", "2026-CII", "240", "08/12/2026", "Sí");
        }

        private void btnCargarSello_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Imágenes|*.jpg;*.png;*.jpeg" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                    picSelloInstitucional.ImageLocation = ofd.FileName;
            }
        }

        private void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Vista previa de certificado institucional lista para el 2do Parcial.", "Reporte Institucional", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtCodigoCertificado.Clear();
            txtHorasValidadas.Clear();
            cmbTipoReporte.SelectedIndex = -1;
            cmbEstudiante.SelectedIndex = -1;
            cmbPeriodo.SelectedIndex = -1;
            picSelloInstitucional.Image = null;
            txtCodigoCertificado.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Registro de certificación preparado para el 2do Parcial.", "CRUD - Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.CurrentRow != null)
            {
                txtCodigoCertificado.Text = dgvDatos.CurrentRow.Cells[0].Value?.ToString();
                txtHorasValidadas.Text = dgvDatos.CurrentRow.Cells[4].Value?.ToString();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.CurrentRow != null)
                MessageBox.Show("Anulación de certificado preparada para el 2do Parcial.", "CRUD - Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnCancelar_Click(object sender, EventArgs e) => btnNuevo_Click(sender, e);
    }
}