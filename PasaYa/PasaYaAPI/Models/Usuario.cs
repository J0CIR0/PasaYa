using System.ComponentModel.DataAnnotations;
namespace PasaYaAPI.Models
{
    public class Usuario
    {
        public int UsuarioID { get; set; }
        public string Nombre { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string CedulaIdentidad { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Telefono { get; set; }
        [Required]
        public string Correo { get; set; }
        [Required]
        public string PasswordHash { get; set; }
        public string TipoUsuario { get; set; } = "Cliente";
        public decimal Saldo { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
