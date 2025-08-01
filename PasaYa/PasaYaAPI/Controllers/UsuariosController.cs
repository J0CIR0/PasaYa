using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PasaYaAPI.Models;

namespace PasaYaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly PasaYaDbContext _context;

        public UsuariosController(PasaYaDbContext context)
        {
            _context = context;
        }

        [HttpPost("recargar/{usuarioId}")]
        public async Task<IActionResult> RecargarSaldo(int usuarioId, [FromBody] decimal monto)
        {
            if (monto <= 0)
                return BadRequest(new { mensaje = "El monto debe ser mayor a 0." });

            var usuario = await _context.Usuarios.FindAsync(usuarioId);
            if (usuario == null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            usuario.Saldo += monto;
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Saldo recargado correctamente.", nuevoSaldo = usuario.Saldo });
        }
    }
}