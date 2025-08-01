namespace PasaYaAPI.Models
{
    public class Presentacion
    {
        public int PresentacionID { get; set; }
        public string NombrePresentacion { get; set; }
        public string DescripcionPresentacion { get; set; }
        public bool Estado { get; set; } = true;
        public ICollection<Articulo> Articulos { get; set; }
    }
}
