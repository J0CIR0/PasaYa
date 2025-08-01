using System.Collections.Generic;

namespace CapaPresentacion.Modelos
{
    public class CarritoDTO
    {
        public int CarritoID { get; set; }
        public int UsuarioID { get; set; }   // Agrega esta propiedad si la necesitas
        public string Estado { get; set; }   // Agrega esta propiedad si la necesitas
        public List<CarritoDetalleDTO> Detalles { get; set; }
    }

    public class CarritoDetalleDTO
    {
        public int ArticuloID { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }
}
