using System;
using System.Data;
using System.Data.SqlClient;
namespace CapaDatos
{
    public class DArticulos
    {
        public int ArticuloID { get; set; }
        public int CategoriaID { get; set; }
        public int PresentacionID { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public byte[] Imagen { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string TextoBuscar { get; set; }
        public DArticulos() { }
        public string Insertar(DArticulos articulo)
        {
            using (SqlConnection SqlCon = new SqlConnection(DConexionSql.CadenaConexion))
            {
                SqlCommand SqlCmd = new SqlCommand("sp_insertar_articulo", SqlCon)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlCmd.Parameters.AddWithValue("@CategoriaID", articulo.CategoriaID);
                SqlCmd.Parameters.AddWithValue("@PresentacionID", articulo.PresentacionID);
                SqlCmd.Parameters.AddWithValue("@Codigo", articulo.Codigo);
                SqlCmd.Parameters.AddWithValue("@Nombre", articulo.Nombre);
                SqlCmd.Parameters.AddWithValue("@Descripcion", articulo.Descripcion);
                SqlCmd.Parameters.AddWithValue("@Imagen", articulo.Imagen ?? (object)DBNull.Value);
                SqlCmd.Parameters.AddWithValue("@Precio", articulo.Precio);
                SqlCmd.Parameters.AddWithValue("@Stock", articulo.Stock);
                SqlCon.Open();
                return SqlCmd.ExecuteNonQuery() == 1 ? "OK" : "No se insertó el registro";
            }
        }
        public string Editar(DArticulos articulo)
        {
            using (SqlConnection SqlCon = new SqlConnection(DConexionSql.CadenaConexion))
            {
                using (SqlCommand SqlCmd = new SqlCommand("sp_editar_articulo", SqlCon))
                {
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlCmd.Parameters.AddWithValue("@ArticuloID", articulo.ArticuloID);
                    SqlCmd.Parameters.AddWithValue("@CategoriaID", articulo.CategoriaID);
                    SqlCmd.Parameters.AddWithValue("@PresentacionID", articulo.PresentacionID);
                    SqlCmd.Parameters.AddWithValue("@Codigo", articulo.Codigo);
                    SqlCmd.Parameters.AddWithValue("@Nombre", articulo.Nombre);
                    SqlCmd.Parameters.AddWithValue("@Descripcion", articulo.Descripcion);
                    SqlCmd.Parameters.AddWithValue("@Imagen", articulo.Imagen ?? (object)DBNull.Value);
                    SqlCmd.Parameters.AddWithValue("@Precio", articulo.Precio);
                    SqlCmd.Parameters.AddWithValue("@Stock", articulo.Stock);
                    SqlCon.Open();
                    return SqlCmd.ExecuteNonQuery() == 1 ? "OK" : "No se actualizó el registro";
                }
            }
        }
        public DataTable Mostrar()
        {
            using (SqlConnection SqlCon = new SqlConnection(DConexionSql.CadenaConexion))
            {
                SqlDataAdapter SqlDat = new SqlDataAdapter("sp_mostrar_articulo", SqlCon);
                DataTable dtResultado = new DataTable("Articulos");
                SqlDat.Fill(dtResultado);
                return dtResultado;
            }
        }
        public DataTable BuscarNombre(string textoBuscar)
        {
            using (SqlConnection SqlCon = new SqlConnection(DConexionSql.CadenaConexion))
            {
                SqlCommand SqlCmd = new SqlCommand("sp_buscar_articulo", SqlCon)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlCmd.Parameters.AddWithValue("@textobuscar", textoBuscar);
                SqlDataAdapter SqlDat = new SqlDataAdapter(SqlCmd);
                DataTable dtResultado = new DataTable("ArticuloID");
                SqlDat.Fill(dtResultado);
                return dtResultado;
            }
        }
        public string Eliminar(int articuloID)
        {
            using (SqlConnection SqlCon = new SqlConnection(DConexionSql.CadenaConexion))
            {
                SqlCommand SqlCmd = new SqlCommand("sp_eliminar_articulo", SqlCon)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlCmd.Parameters.AddWithValue("@ArticuloID", articuloID);
                SqlCon.Open();
                return SqlCmd.ExecuteNonQuery() == 1 ? "OK" : "No se eliminó el registro";
            }
        }
    }
}
