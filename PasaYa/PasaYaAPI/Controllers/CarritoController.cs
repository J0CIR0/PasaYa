using CapaPresentacion.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PasaYaAPI.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PasaYaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarritoController : ControllerBase
    {
        private readonly PasaYaDbContext _context;

        public CarritoController(PasaYaDbContext context)
        {
            _context = context;
        }

        [HttpPost("guardar")]
        public async Task<IActionResult> GuardarCarrito([FromBody] GuardarCarritoDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var carrito = new Carrito
                {
                    UsuarioID = dto.UsuarioID,
                    FechaCreacion = DateTime.Now,
                    Estado = "Pendiente",
                    Confirmado = false
                };

                _context.Carritos.Add(carrito);
                await _context.SaveChangesAsync();

                foreach (var item in dto.Items)
                {
                    var detalle = new CarritoDetalle
                    {
                        CarritoID = carrito.CarritoID,
                        ArticuloID = item.ArticuloID,
                        Cantidad = item.Cantidad,
                        PrecioUnitario = item.PrecioUnitario
                    };

                    _context.CarritoDetalles.Add(detalle);
                }

                await _context.SaveChangesAsync();
                transaction.Commit();

                return Ok(new { mensaje = "Carrito guardado correctamente" });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, new { mensaje = "Error al guardar el carrito", detalle = ex.Message });
            }
        }
        [HttpGet("pendiente/{usuarioID}")]
        public async Task<IActionResult> ObtenerCarritoPendiente(int usuarioID)
        {
            var carrito = await _context.Carritos
                .Include(c => c.CarritoDetalles)
                .FirstOrDefaultAsync(c => c.UsuarioID == usuarioID && c.Estado == "Pendiente");

            if (carrito == null)
                return NotFound();

            var dto = new CarritoDTO
            {
                CarritoID = carrito.CarritoID,
                UsuarioID = carrito.UsuarioID,
                Estado = carrito.Estado,
                Detalles = carrito.CarritoDetalles.Select(d => new CarritoDetalleDTO
                {
                    ArticuloID = d.ArticuloID,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario
                }).ToList()
            };

            return Ok(dto);
        }

        [HttpPost("confirmar/{carritoId}")]
        public async Task<IActionResult> ConfirmarCarrito(int carritoId)
        {
            var carrito = await _context.Carritos
                .Include(c => c.CarritoDetalles)
                .ThenInclude(d => d.Articulo)
                .FirstOrDefaultAsync(c => c.CarritoID == carritoId && c.Estado == "Pendiente");

            if (carrito == null)
                return NotFound(new { mensaje = "Carrito no encontrado o ya confirmado." });

            var usuario = await _context.Usuarios.FindAsync(carrito.UsuarioID);
            if (usuario == null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            decimal totalCompra = carrito.CarritoDetalles.Sum(d => d.Cantidad * d.PrecioUnitario);

            if (usuario.Saldo < totalCompra)
            {
                return BadRequest(new
                {
                    mensaje = "Saldo insuficiente para realizar la compra.",
                    saldoDisponible = usuario.Saldo,
                    totalRequerido = totalCompra
                });
            }
            foreach (var detalle in carrito.CarritoDetalles)
            {
                if (detalle.Articulo.Stock < detalle.Cantidad)
                {
                    return BadRequest(new
                    {
                        mensaje = $"Stock insuficiente para el artículo: {detalle.Articulo.Nombre}"
                    });
                }
            }
            usuario.Saldo -= totalCompra;
            foreach (var detalle in carrito.CarritoDetalles)
            {
                detalle.Articulo.Stock -= detalle.Cantidad;
            }

            carrito.Estado = "Confirmado";
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Compra confirmada exitosamente.", nuevoSaldo = usuario.Saldo });
        }

    }
}