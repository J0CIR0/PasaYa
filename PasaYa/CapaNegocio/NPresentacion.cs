using CapaDatos;
using System;
using System.Data;
namespace CapaNegocio
{
    public class NPresentacion
    {
        public static string Insertar(string nombre, string descripcion)
        {
            DPresentacion obj = new DPresentacion
            {
                NombrePresentacion = nombre,
                DescripcionPresentacion = descripcion
            };
            return obj.Insertar(obj);
        }
        public static string Editar(int id, string nombre, string descripcion)
        {
            DPresentacion obj = new DPresentacion
            {
                PresentacionID = id,
                NombrePresentacion = nombre,
                DescripcionPresentacion = descripcion
            };
            return obj.Editar(obj);
        }
        public static string Eliminar(int id)
        {
            DPresentacion obj = new DPresentacion { PresentacionID = id };
            return obj.Eliminar(obj);
        }
        public static DataTable Mostrar()
        {
            return new DPresentacion().Mostrar();
        }
        public static DataTable Buscar(string texto)
        {
            DPresentacion obj = new DPresentacion { TextoBuscar = texto };
            return obj.BuscarNombre(obj);
        }
        public static string ValidarDatos(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return "El nombre no puede estar vacío";
            if (nombre.Length > 30)
                return "El nombre no puede tener más de 30 caracteres";
            return "OK";
        }
    }
}