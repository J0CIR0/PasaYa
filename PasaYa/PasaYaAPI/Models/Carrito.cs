using System.Collections.Generic;

public class Carrito
{
    public int CarritoID { get; set; }
    public int UsuarioID { get; set; }
    public DateTime FechaCreacion { get; set; }
    public string Estado { get; set; }
    public bool Confirmado { get; set; }
    public List<CarritoDetalle> CarritoDetalles { get; set; } = new List<CarritoDetalle>();
}
