using PasaYaAPI.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class CarritoDetalle
{
    [Key]
    public int CarritoDetalleID { get; set; }
    public int CarritoID { get; set; }
    public int ArticuloID { get; set; }
    public int Cantidad { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal PrecioUnitario { get; set; }
    public Carrito Carrito { get; set; }
    public Articulo Articulo { get; set; } = null!;
}
