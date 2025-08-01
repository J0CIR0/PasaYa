using System.Data;
using CapaDatos;
namespace CapaNegocio
{
    public class NArticulos
    {
        public static DataTable Mostrar() => new DArticulos().Mostrar();
        public static DataTable BuscarNombre(string texto) => new DArticulos().BuscarNombre(texto);
        public static string Insertar(int categoriaID, int presentacionID, string codigo, string nombre, string descripcion, byte[] imagen, decimal precio, int stock)
        {
            var art = new DArticulos
            {
                CategoriaID = categoriaID,
                PresentacionID = presentacionID,
                Codigo = codigo,
                Nombre = nombre,
                Descripcion = descripcion,
                Imagen = imagen,
                Precio = precio,
                Stock = stock
            };
            return art.Insertar(art);
        }
        public static string Editar(int articuloID, int categoriaID, int presentacionID, string codigo, string nombre, string descripcion, byte[] imagen, decimal precio, int stock)
        {
            var art = new DArticulos
            {
                ArticuloID = articuloID,
                CategoriaID = categoriaID,
                PresentacionID = presentacionID,
                Codigo = codigo,
                Nombre = nombre,
                Descripcion = descripcion,
                Imagen = imagen,
                Precio = precio,
                Stock = stock
            };
            return art.Editar(art);
        }
        public static string Eliminar(int id) => new DArticulos().Eliminar(id);
    }
}
