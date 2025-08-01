using System.Data.SqlClient;
using CapaNegocio.Modelos;

namespace CapaNegocio
{
    public class NConexionSql
    {
        private readonly string CadenaConexion = "Server=localhost;Database=PasaYa;Trusted_Connection=True;TrustServerCertificate=True;";

        public LoginResult ConectarSql(string correo, string contrasena)
        {
            using (SqlConnection cn = new SqlConnection(CadenaConexion))
            {
                string query = "SELECT UsuarioID, TipoUsuario FROM Usuarios WHERE Correo = @correo AND PasswordHash = @contrasena";
                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@correo", correo);
                cmd.Parameters.AddWithValue("@contrasena", contrasena);
                cn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new LoginResult
                    {
                        UsuarioID = reader.GetInt32(0),
                        TipoUsuario = reader.GetString(1)
                    };
                }
            }

            return new LoginResult
            {
                UsuarioID = 0,
                TipoUsuario = ""
            };
        }
    }
}
