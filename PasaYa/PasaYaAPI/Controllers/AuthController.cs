using Microsoft.AspNetCore.Mvc;
using PasaYaAPI.Models;
using System.Linq;

namespace PasaYaAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly PasaYaDbContext _context;

        public AuthController(PasaYaDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Correo) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest("Correo y contraseña son obligatorios");

            var user = _context.Usuarios
                .FirstOrDefault(u => u.Correo == request.Correo && u.PasswordHash == request.Password);

            if (user == null)
                return Unauthorized("Correo o contraseña incorrectos");

            return Ok(new
            {
                usuarioID = user.UsuarioID,
                nombre = user.Nombre,
                correo = user.Correo,
                tipo = user.TipoUsuario,
                saldo = user.Saldo
            });
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] Usuario nuevo)
        {
            if (_context.Usuarios.Any(u => u.Correo == nuevo.Correo))
                return BadRequest("El correo ya está registrado");

            nuevo.TipoUsuario = "Cliente";
            nuevo.Saldo = 0;
            nuevo.FechaRegistro = DateTime.Now;
            _context.Usuarios.Add(nuevo);
            _context.SaveChanges();

            return Ok("Usuario registrado exitosamente");
        }
    }
}