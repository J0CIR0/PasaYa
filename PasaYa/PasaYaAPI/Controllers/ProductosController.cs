    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using PasaYaAPI.Models;
    namespace PasaYaAPI.Controllers
    {
        [ApiController]
        [Route("api/productos")]
        public class ProductosController : ControllerBase
        {
            private readonly PasaYaDbContext _context;
            public ProductosController(PasaYaDbContext context)
            {
                _context = context;
            }
            [HttpGet]
            public IActionResult GetProductos()
            {
                var productos = _context.Articulos.Select(a => new
                {
                    articuloID = a.ArticuloID,
                    nombre = a.Nombre,
                    descripcion = a.Descripcion,
                    precio = a.Precio,
                    stock = a.Stock,
                    imagenBase64 = a.Imagen != null ? Convert.ToBase64String(a.Imagen) : null
                }).ToList();
                return Ok(productos);
            }
        }
    }
