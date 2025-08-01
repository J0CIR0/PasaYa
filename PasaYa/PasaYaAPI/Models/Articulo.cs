using System.ComponentModel.DataAnnotations.Schema;
namespace PasaYaAPI.Models
{
    public class Articulo
    {
        public int ArticuloID { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int CategoriaID { get; set; }
        public int PresentacionID { get; set; }
        public byte[] Imagen { get; set; }
        public bool Estado { get; set; }
        [ForeignKey("CategoriaID")]
        public Categoria Categoria { get; set; }
        [ForeignKey("PresentacionID")]
        public Presentacion Presentacion { get; set; }
    }
}
