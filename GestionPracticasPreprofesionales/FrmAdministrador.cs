using System;
using System.Windows.Forms;

namespace GestionPracticasPreprofesionales
{
    public partial class FrmAdministrador : Form
    {
        public FrmAdministrador()
        {
            InitializeComponent();
        }

        private void FrmAdministrador_Load(object sender, EventArgs e)
        {
            dgvDatos.Rows.Add("01", "0924587123", "Joel Wladimir", "Caizaguano Pilamunga", "Coordinador Prácticas", "Administrador General", "Activo");
            dgvDatos.Rows.Add("02", "0912345678", "Carlos Alberto", "Mendoza Ruiz", "Decano Facultad", "Validador Institucional", "Activo");
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            foreach (Control c in grpDatos.Controls)
            {
                if (c is TextBox) c.Text = "";
                if (c is ComboBox cb) cb.SelectedIndex = -1;
            }
            chkActivo.Checked = true;
            txtCedula.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Formulario validado. Operación Guardar lista para integración con base de datos en el 2do Parcial.", "CRUD - Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.CurrentRow != null)
            {
                txtCedula.Text = dgvDatos.CurrentRow.Cells[1].Value?.ToString();
                txtNombres.Text = dgvDatos.CurrentRow.Cells[2].Value?.ToString();
                txtApellidos.Text = dgvDatos.CurrentRow.Cells[3].Value?.ToString();
                txtCargo.Text = dgvDatos.CurrentRow.Cells[4].Value?.ToString();
                cmbRol.Text = dgvDatos.CurrentRow.Cells[5].Value?.ToString();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.CurrentRow != null)
                MessageBox.Show("Confirmación de eliminación preparada para el 2do Parcial.", "CRUD - Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            btnNuevo_Click(sender, e);
        }
    }
}