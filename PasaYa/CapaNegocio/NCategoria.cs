using System.Data;
using CapaDatos;
namespace CapaNegocio
{
    public class NCategoria
    {
        public static DataTable Mostrar()
        {
            DCategoria Datos = new DCategoria();
            return Datos.Mostrar();
        }
        public static string Insertar(string nombre, string descripcion)
        {
            DCategoria Obj = new DCategoria
            {
                NombreCategoria = nombre,
                DescripcionCategoria = descripcion
            };
            return Obj.Insertar(Obj);
        }
        public static string Editar(int id, string nombre, string descripcion)
        {
            DCategoria Obj = new DCategoria
            {
                CategoriaID = id,
                NombreCategoria = nombre,
                DescripcionCategoria = descripcion
            };
            return Obj.Editar(Obj);
        }
        public static string Eliminar(int id)
        {
            DCategoria Obj = new DCategoria();
            return Obj.Eliminar(id);
        }
    }
}
