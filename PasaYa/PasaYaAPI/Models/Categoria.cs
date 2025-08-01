namespace PasaYaAPI.Models
{
    public class Categoria
    {
        public int CategoriaID { get; set; }
        public string NombreCategoria { get; set; }
        public string DescripcionCategoria { get; set; }
        public bool Estado { get; set; } = true;
        public ICollection<Articulo> Articulos { get; set; }
    }
}
