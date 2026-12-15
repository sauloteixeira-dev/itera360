
using ConsumindoApi.Services;
using ConsumindoApi.Dominio;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace ConsumindoApi
{
    class Program
    {
        static async Task Main(string[] args)
        {
            HttpClient client = new HttpClient();
            ApiService servicoApi = new ApiService(client);

            try
            {


                List<Cliente> clientes = await servicoApi.ObterClienteAsync();
                foreach (var cliente in clientes)
                {
                    Console.WriteLine($"ID: {cliente.Id}, Nome: {cliente.Nome}, Email: {cliente.Email}");
                }
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine("Erro ao fazer a chamada da API: " + e.Message);
            }
        }
    }
}
