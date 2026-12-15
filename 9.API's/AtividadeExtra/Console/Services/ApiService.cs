// ============================================================================
//  SERVICE = classe que concentra TODAS as chamadas HTTP para a API.
//  Vantagem: o Program.cs não precisa saber de URL, JSON, status code...
//  ele só chama api.ListarUsuariosAsync() e recebe uma List<Usuario>.
//
//  Cada método aqui corresponde a UM endpoint da API.
// ============================================================================

// System.Net.Http.Json traz os atalhos que convertem C# <-> JSON sozinhos:
//   GetFromJsonAsync, PostAsJsonAsync, ReadFromJsonAsync
// (já vem no .NET, não precisa instalar pacote como o Newtonsoft)
using System.Net.Http.Json;
using ConsumirApi.Dominio;

namespace ConsumirApi.Services
{
    public class ApiService
    {
        // HttpClient = objeto que faz as requisições HTTP (GET, POST, PUT...).
        private readonly HttpClient _client;

        // Recebe o HttpClient já configurado com a BaseAddress (feito no Program.cs).
        // Assim aqui só escrevemos o final da URL: "usuarios", "tarefas"...
        public ApiService(HttpClient client)
        {
            _client = client;
        }

        // --------------------------------------------------------------------
        // GET /usuarios
        // GetFromJsonAsync faz 3 coisas de uma vez:
        //   1) envia o GET   2) confere se deu sucesso   3) converte o JSON em List<Usuario>
        // --------------------------------------------------------------------
        public async Task<List<Usuario>> ListarUsuariosAsync()
        {
            return await _client.GetFromJsonAsync<List<Usuario>>("usuarios");
        }

        // --------------------------------------------------------------------
        // POST /usuarios
        // PostAsJsonAsync converte o objeto em JSON e manda no CORPO da requisição.
        // "new { Nome = nome, Email = email }" é um OBJETO ANÔNIMO:
        // um objeto rápido, sem precisar criar uma classe só para isso.
        // Vira o JSON: { "Nome": "...", "Email": "..." }
        // --------------------------------------------------------------------
        public async Task<Usuario> CriarUsuarioAsync(string nome, string email)
        {
            var resposta = await _client.PostAsJsonAsync("usuarios", new { Nome = nome, Email = email });
            await GarantirSucessoAsync(resposta);                    // deu erro? lança exceção
            return await resposta.Content.ReadFromJsonAsync<Usuario>(); // lê o JSON de volta (usuário com Id)
        }

        // --------------------------------------------------------------------
        // GET /usuarios/{id}/tarefas
        // Aqui usamos GetAsync (e não GetFromJsonAsync) para poder ler a
        // mensagem de erro da API quando o usuário não existe (404).
        // $"...{usuarioId}..." = interpolação: coloca o valor da variável na string.
        // --------------------------------------------------------------------
        public async Task<List<Tarefa>> ListarTarefasDoUsuarioAsync(int usuarioId)
        {
            var resposta = await _client.GetAsync($"usuarios/{usuarioId}/tarefas");
            await GarantirSucessoAsync(resposta);
            return await resposta.Content.ReadFromJsonAsync<List<Tarefa>>();
        }

        // --------------------------------------------------------------------
        // GET /tarefas
        // --------------------------------------------------------------------
        public async Task<List<Tarefa>> ListarTarefasAsync()
        {
            return await _client.GetFromJsonAsync<List<Tarefa>>("tarefas");
        }

        // --------------------------------------------------------------------
        // POST /tarefas
        // Manda só o que o DTO da API aceita: Titulo, Descricao, UsuarioId.
        // --------------------------------------------------------------------
        public async Task<Tarefa> CriarTarefaAsync(string titulo, string descricao, int usuarioId)
        {
            var corpo = new { Titulo = titulo, Descricao = descricao, UsuarioId = usuarioId };
            var resposta = await _client.PostAsJsonAsync("tarefas", corpo);
            await GarantirSucessoAsync(resposta);
            return await resposta.Content.ReadFromJsonAsync<Tarefa>();
        }

        // --------------------------------------------------------------------
        // PUT /tarefas/{id}/concluir
        // O segundo parâmetro é o corpo; aqui é null porque esse endpoint
        // não precisa de corpo (o id já vai na URL).
        // --------------------------------------------------------------------
        public async Task<Tarefa> ConcluirTarefaAsync(int tarefaId)
        {
            var resposta = await _client.PutAsync($"tarefas/{tarefaId}/concluir", null);
            await GarantirSucessoAsync(resposta);
            return await resposta.Content.ReadFromJsonAsync<Tarefa>();
        }

        // --------------------------------------------------------------------
        // GET /tarefas/usuario/{usuarioId}
        // --------------------------------------------------------------------
        public async Task<List<Tarefa>> ListarTarefasPorUsuarioAsync(int usuarioId)
        {
            var resposta = await _client.GetAsync($"tarefas/usuario/{usuarioId}");
            await GarantirSucessoAsync(resposta);
            return await resposta.Content.ReadFromJsonAsync<List<Tarefa>>();
        }

        // --------------------------------------------------------------------
        // Método auxiliar (private = só usado dentro desta classe).
        // IsSuccessStatusCode = true quando o status é 200 a 299.
        // Se for erro (400, 404, 409, 500...), lemos a mensagem que a API mandou
        // e lançamos uma exceção, que o Program.cs captura no try/catch.
        // "static" = não usa nenhum campo da classe (não precisa do _client).
        // --------------------------------------------------------------------
        private static async Task GarantirSucessoAsync(HttpResponseMessage resposta)
        {
            if (!resposta.IsSuccessStatusCode)
            {
                string mensagem = await resposta.Content.ReadAsStringAsync();
                throw new HttpRequestException($"{(int)resposta.StatusCode} - {mensagem}");
            }
        }
    }
}
