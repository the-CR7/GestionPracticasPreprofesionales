using System;
using System.Windows.Forms;

namespace GestionPracticasPreprofesionales
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void chkMostrarClave_CheckedChanged(object sender, EventArgs e)
        {
            txtClave.UseSystemPasswordChar = !chkMostrarClave.Checked;
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim().ToLower();
            string clave = txtClave.Text.Trim();

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave))
            {
                MessageBox.Show("Por favor ingrese usuario y contraseña.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string rol = "";

            // Credenciales predefinidas para la demostración
            if (usuario == "admin" && clave == "1234")
            {
                rol = "Administrador";
            }
            else if (usuario == "joel" && clave == "1234")
            {
                rol = "Operador";
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.\nIntente nuevamente.", "Error de autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtClave.Clear();
                txtClave.Focus();
                return;
            }

            FrmPrincipal principal = new FrmPrincipal(rol);
            principal.FormClosed += (s, args) => { txtClave.Clear(); this.Show(); };
            this.Hide();
            principal.Show();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}