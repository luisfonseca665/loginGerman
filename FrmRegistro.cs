using LoginMySQLApp;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace login
{
    public partial class FrmRegistro : Form
    {
        public FrmRegistro()
        {
            InitializeComponent();
        }

        private void FrmRegistro_Load(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            MySqlConnection? conexion = ConexionBD.Conectar();

            if (conexion == null)
            {
                MessageBox.Show("Error de conexión a la base de datos");
                return;
            }

            using (conexion)
            {
                string nombre = txtnombre.Text.Trim();
                string usuario = txtusuario.Text.Trim();
                string contra = txtcontra.Text.Trim();
                string email = txtemail.Text.Trim();
                string telefono = txttelefono.Text.Trim();
                DateTime fechaNacimiento = dtpfecha.Value;

                if (string.IsNullOrEmpty(nombre) ||
                    string.IsNullOrEmpty(usuario) ||
                    string.IsNullOrEmpty(contra) ||
                    string.IsNullOrEmpty(email) ||
                    string.IsNullOrEmpty(telefono))
                {
                    MessageBox.Show("Por favor completa todos los campos");
                    return;
                }

                if (contra.Length < 8)
                {
                    MessageBox.Show("La contraseña debe tener al menos 8 caracteres.",
                                    "Contraseña demasiado corta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string patronCorreo = @"^[a-zA-Z0-9._%+-]+@(gmail|outlook|hotmail|yahoo)\.com$";
                if (!Regex.IsMatch(email, patronCorreo))
                {
                    MessageBox.Show("El correo debe ser de Gmail, Outlook, Hotmail o Yahoo.",
                                    "Correo no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int edad = DateTime.Today.Year - fechaNacimiento.Year;
                if (fechaNacimiento.Date > DateTime.Today.AddYears(-edad)) edad--;
                if (edad < 18)
                {
                    MessageBox.Show("Debes ser mayor de edad para registrarte.",
                                    "Menor de edad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                string verificar = "select count(*) from usuarios where usuario=@usuario";
                MySqlCommand cmdVerificar = new MySqlCommand(verificar, conexion);
                cmdVerificar.Parameters.AddWithValue("@usuario", usuario);
                int existe = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                if (existe > 0)
                {
                    MessageBox.Show("El usuario ya existe");
                    return;
                }

                string query = @"insert into usuarios (nombre, usuario, contra, email, telefono, fechaNacimiento) 
                                values (@nombre, @usuario, SHA2(@contra, 256), @correo, @telefono, @fechaNacimiento)";

                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@contra", contra);
                cmd.Parameters.AddWithValue("@correo", email);
                cmd.Parameters.AddWithValue("@telefono", telefono);
                cmd.Parameters.AddWithValue("@fechaNacimiento", fechaNacimiento);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Registro exitoso");
                    Form1 f = new Form1();
                    f.Show();
                    this.Hide();
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error al registrar: " + ex.Message);
                }
            }
        }

        private void btnatras_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
            this.Hide();
        }
    }
}
