using System.Net.Http;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class NCarrito
    {
        public async Task<bool> ConfirmarCompra(int carritoID)
        {
            using (HttpClient client = new HttpClient())
            {
                var response = await client.PostAsync($"http://localhost:5289/api/carrito/confirmar/{carritoID}", null);
                return response.IsSuccessStatusCode;
            }
        }
    }
}
