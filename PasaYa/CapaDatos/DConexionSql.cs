using System;
using System.Data;
using System.Data.SqlClient;
namespace CapaDatos
{
    public class DConexionSql
    {
        public static string CadenaConexion = "Server=localhost;Database=PasaYa;Integrated Security=true;";
        public bool ProbarConexion()
        {
            using (SqlConnection conexion = new SqlConnection(CadenaConexion))
            {
                try
                {
                    conexion.Open();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
        public string ConsultaLogin(string correo, string contrasena)
        {
            using (SqlConnection conexion = new SqlConnection(CadenaConexion))
            {
                try
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand("sp_login_usuario", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Correo", correo);
                    cmd.Parameters.AddWithValue("@PasswordHash", contrasena);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        reader.Read();
                        return reader["TipoUsuario"].ToString();
                    }
                    return null;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error en login: " + ex.Message);
                    return null;
                }
            }
        }
        public static int EjecutarConsulta(string consultaSql, SqlParameter[] parametros = null)
        {
            using (SqlConnection conexion = new SqlConnection(CadenaConexion))
            {
                try
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand(consultaSql, conexion);

                    if (parametros != null)
                    {
                        cmd.Parameters.AddRange(parametros);
                    }
                    return cmd.ExecuteNonQuery();
                }
                catch
                {
                    return -1;
                }
            }
        }
        public static DataTable ObtenerDatos(string consultaSql, SqlParameter[] parametros = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conexion = new SqlConnection(CadenaConexion))
            {
                try
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand(consultaSql, conexion);
                    if (parametros != null)
                    {
                        cmd.Parameters.AddRange(parametros);
                    }
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al obtener datos: " + ex.Message);
                    dt = null;
                }
            }
            return dt;
        }
    }
}