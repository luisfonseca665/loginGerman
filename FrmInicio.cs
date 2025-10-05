using LoginMySQLApp;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace login
{
    public partial class FrmInicio : Form
    {
        public FrmInicio()
        {
            InitializeComponent();
        }

        private void FrmInicio_Load(object sender, EventArgs e)
        {
            CargarUsuarios();
        }

        private void CargarUsuarios()
        {
            MySqlConnection? conexion = ConexionBD.Conectar();

            if (conexion == null)
            {
                MessageBox.Show("Error de conexión a la base de datos");
                return;
            }

            using (conexion)
            {
                try
                {
                    string query = @"select id as 'ID', nombre as 'Nombre',usuario as 'Usuario', email AS 'Correo electrónico',telefono as 'Teléfono',
                                   fechaNacimiento as 'Fecha de nacimiento'
                                   from usuarios";

                    MySqlDataAdapter adaptador = new MySqlDataAdapter(query, conexion);
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);

                    dvgusuarios.DataSource = tabla;
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error al cargar los usuarios: " + ex.Message);
                }
            }
        }

        private void btnAct_Click(object sender, EventArgs e)
        {
            CargarUsuarios();
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
            this.Hide();
        }
    }
}
