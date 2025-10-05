using LoginMySQLApp;
using MySql.Data.MySqlClient;

namespace login
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lblRegistrar_Click(object sender, EventArgs e)
        {
            FrmRegistro frmRegistro = new FrmRegistro();
            frmRegistro.Show();
            this.Hide();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            MySqlConnection? conexion = ConexionBD.Conectar();

            if (conexion == null)
            {
                MessageBox.Show("Error de conexión a la base de datos");
                return;
            }

            using (conexion)
            {
                string usuario = txtusuario.Text.Trim();
                string contra = txtcontra.Text.Trim();

                if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contra))
                {
                    MessageBox.Show("Por favor ingrese usuario y contraseña");
                    return;
                }

                string query = "select * from usuarios where usuario=@usuario AND contra=SHA2(@contra, 256)";
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@contra", contra);

                MySqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    MessageBox.Show("Inicio de sesión correcto");
                    FrmInicio frmInicio = new FrmInicio();
                    frmInicio.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
