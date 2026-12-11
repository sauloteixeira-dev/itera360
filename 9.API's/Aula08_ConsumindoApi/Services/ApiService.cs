
using ConsumindoApi.Dominio;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace ConsumindoApi.Services
{
    // Serviço para interagir com a API externa
    public class ApiService
    {
        private readonly HttpClient _client;

        public ApiService(HttpClient client)
        {
            _client = client;
        }

        // Obtém clientes da API e desserializa o resultado
        public async Task<List<Cliente>> ObterClienteAsync()
        {
            HttpResponseMessage response = await _client.GetAsync("http://localhost:5111/api/cliente");

            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<List<Cliente>>(json);
        }
    }
}
