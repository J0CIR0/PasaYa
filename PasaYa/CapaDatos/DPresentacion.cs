using System;
using System.Data;
using System.Data.SqlClient;
namespace CapaDatos
{
    public class DPresentacion
    {
        private int _PresentacionID;
        private string _NombrePresentacion;
        private string _DescripcionPresentacion;
        private string _TextoBuscar;
        public int PresentacionID { get => _PresentacionID; set => _PresentacionID = value; }
        public string NombrePresentacion { get => _NombrePresentacion; set => _NombrePresentacion = value; }
        public string DescripcionPresentacion { get => _DescripcionPresentacion; set => _DescripcionPresentacion = value; }
        public string TextoBuscar { get => _TextoBuscar; set => _TextoBuscar = value; }
        public DPresentacion() { }
        public string Insertar(DPresentacion Presentacion)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection(DConexionSql.CadenaConexion);
            try
            {
                SqlCon.Open();
                SqlCommand SqlCmd = new SqlCommand("sp_insertar_presentacion", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;
                SqlCmd.Parameters.AddWithValue("@NombrePresentacion", Presentacion.NombrePresentacion);
                SqlCmd.Parameters.AddWithValue("@DescripcionPresentacion", Presentacion.DescripcionPresentacion);
                SqlCmd.Parameters.Add("@PresentacionID", SqlDbType.Int).Direction = ParameterDirection.Output;
                rpta = SqlCmd.ExecuteNonQuery() == 1 ? "OK" : "No se insertó el registro";
                Presentacion.PresentacionID = Convert.ToInt32(SqlCmd.Parameters["@PresentacionID"].Value);
            }
            catch (Exception ex)
            {
                rpta = ex.Message;
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
            return rpta;
        }
        public string Editar(DPresentacion Presentacion)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection(DConexionSql.CadenaConexion);
            try
            {
                SqlCon.Open();
                SqlCommand SqlCmd = new SqlCommand("sp_editar_presentacion", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;
                SqlCmd.Parameters.AddWithValue("@PresentacionID", Presentacion.PresentacionID);
                SqlCmd.Parameters.AddWithValue("@NombrePresentacion", Presentacion.NombrePresentacion);
                SqlCmd.Parameters.AddWithValue("@DescripcionPresentacion", Presentacion.DescripcionPresentacion);
                rpta = SqlCmd.ExecuteNonQuery() == 1 ? "OK" : "No se actualizó el registro";
            }
            catch (Exception ex)
            {
                rpta = ex.Message;
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
            return rpta;
        }
        public string Eliminar(DPresentacion Presentacion)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection(DConexionSql.CadenaConexion);
            try
            {
                SqlCon.Open();
                SqlCommand SqlCmd = new SqlCommand("sp_eliminar_presentacion", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;
                SqlCmd.Parameters.AddWithValue("@PresentacionID", Presentacion.PresentacionID);
                rpta = SqlCmd.ExecuteNonQuery() == 1 ? "OK" : "No se eliminó el registro";
            }
            catch (Exception ex)
            {
                rpta = ex.Message;
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
            return rpta;
        }
        public DataTable Mostrar()
        {
            DataTable DtResultado = new DataTable("Presentacion");
            SqlConnection SqlCon = new SqlConnection(DConexionSql.CadenaConexion);
            try
            {
                SqlCon.Open();
                SqlCommand SqlCmd = new SqlCommand("sp_mostrar_presentacion", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter SqlDat = new SqlDataAdapter(SqlCmd);
                SqlDat.Fill(DtResultado);
            }
            catch
            {
                DtResultado = null;
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
            return DtResultado;
        }
        public DataTable BuscarNombre(DPresentacion Presentacion)
        {
            DataTable DtResultado = new DataTable("Presentacion");
            SqlConnection SqlCon = new SqlConnection(DConexionSql.CadenaConexion);
            try
            {
                SqlCon.Open();
                SqlCommand SqlCmd = new SqlCommand("sp_buscar_presentacion", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;
                SqlCmd.Parameters.AddWithValue("@TextoBuscar", Presentacion.TextoBuscar);
                SqlDataAdapter SqlDat = new SqlDataAdapter(SqlCmd);
                SqlDat.Fill(DtResultado);
            }
            catch
            {
                DtResultado = null;
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
            return DtResultado;
        }
    }
}