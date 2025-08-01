using System;
using System.Data;
using System.Data.SqlClient;
namespace CapaDatos
{
    public class DCategoria
    {
        private int _CategoriaID;
        private string _NombreCategoria;
        private string _DescripcionCategoria;
        public int CategoriaID { get => _CategoriaID; set => _CategoriaID = value; }
        public string NombreCategoria { get => _NombreCategoria; set => _NombreCategoria = value; }
        public string DescripcionCategoria { get => _DescripcionCategoria; set => _DescripcionCategoria = value; }
        public DCategoria() { }
        public string Insertar(DCategoria Categoria)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                SqlCon.ConnectionString = "server=localhost;database=PasaYa;integrated security=true;";
                SqlCon.Open();
                SqlCommand SqlCmd = new SqlCommand("sp_insertar_categoria", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;
                SqlParameter ParNombre = new SqlParameter();
                ParNombre.ParameterName = "@NombreCategoria";
                ParNombre.SqlDbType = SqlDbType.VarChar;
                ParNombre.Size = 50;
                ParNombre.Value = Categoria.NombreCategoria;
                SqlCmd.Parameters.Add(ParNombre);
                SqlParameter ParDescripcion = new SqlParameter();
                ParDescripcion.ParameterName = "@DescripcionCategoria";
                ParDescripcion.SqlDbType = SqlDbType.VarChar;
                ParDescripcion.Size = 256;
                ParDescripcion.Value = Categoria.DescripcionCategoria;
                SqlCmd.Parameters.Add(ParDescripcion);
                rpta = SqlCmd.ExecuteNonQuery() == 1 ? "OK" : "No se insertó el registro";
                SqlCon.Close();
            }
            catch (Exception ex)
            {
                rpta = ex.Message;
            }
            return rpta;
        }
        public string Editar(DCategoria Categoria)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                SqlCon.ConnectionString = "server=localhost;database=PasaYa;integrated security=true;";
                SqlCon.Open();
                SqlCommand SqlCmd = new SqlCommand("sp_editar_categoria", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;
                SqlParameter ParId = new SqlParameter();
                ParId.ParameterName = "@CategoriaID";
                ParId.SqlDbType = SqlDbType.Int;
                ParId.Value = Categoria.CategoriaID;
                SqlCmd.Parameters.Add(ParId);
                SqlParameter ParNombre = new SqlParameter();
                ParNombre.ParameterName = "@NombreCategoria";
                ParNombre.SqlDbType = SqlDbType.VarChar;
                ParNombre.Size = 50;
                ParNombre.Value = Categoria.NombreCategoria;
                SqlCmd.Parameters.Add(ParNombre);
                SqlParameter ParDescripcion = new SqlParameter();
                ParDescripcion.ParameterName = "@DescripcionCategoria";
                ParDescripcion.SqlDbType = SqlDbType.VarChar;
                ParDescripcion.Size = 256;
                ParDescripcion.Value = Categoria.DescripcionCategoria;
                SqlCmd.Parameters.Add(ParDescripcion);
                rpta = SqlCmd.ExecuteNonQuery() == 1 ? "OK" : "No se actualizó el registro";
                SqlCon.Close();
            }
            catch (Exception ex)
            {
                rpta = ex.Message;
            }
            return rpta;
        }
        public string Eliminar(int CategoriaID)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                SqlCon.ConnectionString = "server=localhost;database=PasaYa;integrated security=true;";
                SqlCon.Open();
                SqlCommand SqlCmd = new SqlCommand("sp_eliminar_categoria", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;
                SqlParameter ParId = new SqlParameter();
                ParId.ParameterName = "@CategoriaID";
                ParId.SqlDbType = SqlDbType.Int;
                ParId.Value = CategoriaID;
                SqlCmd.Parameters.Add(ParId);
                rpta = SqlCmd.ExecuteNonQuery() == 1 ? "OK" : "No se eliminó el registro";
                SqlCon.Close();
            }
            catch (Exception ex)
            {
                rpta = ex.Message;
            }
            return rpta;
        }
        public DataTable Mostrar()
        {
            DataTable DtResultado = new DataTable("Categoria");
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                SqlCon.ConnectionString = "server=localhost;database=PasaYa;integrated security=true;";
                SqlCommand SqlCmd = new SqlCommand("sp_mostrar_categoria", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter SqlDat = new SqlDataAdapter(SqlCmd);
                SqlDat.Fill(DtResultado);
            }
            catch (Exception ex)
            {
                DtResultado = null;
            }
            return DtResultado;
        }
    }
}
