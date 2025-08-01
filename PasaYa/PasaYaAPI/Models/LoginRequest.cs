using System.Text.Json.Serialization;
namespace PasaYaAPI.Models
{
    public class LoginRequest
    {
        [JsonPropertyName("correo")]
        public string Correo { get; set; }
        [JsonPropertyName("password")]
        public string Password { get; set; }
    }
}
