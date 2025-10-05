using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace LoginMySQLApp
{
    public class ConexionBD
    {
        private static string servidor = "localhost";
        private static string bd = "usuarios"; // nombre de tu BD
        private static string usuario = "root"; // usuario de MySQL
        private static string password = "1111"; // tu contraseña
        private static string cadena = $"server={servidor};database={bd};uid={usuario};pwd={password};";

        public static MySqlConnection? Conectar()
        {
            try
            {
                MySqlConnection conexion = new MySqlConnection(cadena);
                conexion.Open();
                return conexion;
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error al conectar a la base de datos:\n" + ex.Message,
                    "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
    }
}

