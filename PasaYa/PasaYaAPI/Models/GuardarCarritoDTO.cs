public class GuardarCarritoDTO
{
    public int UsuarioID { get; set; }
    public List<DetalleDTO> Items { get; set; }
}

public class DetalleDTO
{
    public int ArticuloID { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
}
