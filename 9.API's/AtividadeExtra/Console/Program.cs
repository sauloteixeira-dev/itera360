// ============================================================================
//  Program.cs do CONSOLE = o "cliente" da API.
//  Ele mostra um menu, lê o que o usuário digita e chama a API pelo ApiService.
//
//  IMPORTANTE: a API precisa estar RODANDO antes de abrir o Console.
//  (No Visual Studio: botão direito na Solution > Configurar projetos de
//   inicialização > Vários projetos > Api e ConsumirApi como "Iniciar".)
// ============================================================================

using ConsumirApi.Dominio;   // Usuario, Tarefa
using ConsumirApi.Services;  // ApiService

// BaseAddress = começo fixo de todas as URLs.
// A porta 5043 é a do perfil "http" da API (Api/Properties/launchSettings.json).
// Se mudar a porta lá, mude aqui também.
// Obs.: a barra "/" no final é importante para juntar com "usuarios", "tarefas"...
var client = new HttpClient { BaseAddress = new Uri("http://localhost:5043/") };
var api = new ApiService(client);

// Controla o laço do menu: quando virar false, o programa termina.
bool rodando = true;

// Laço do menu: repete até o usuário escolher 0.

while (rodando)
{
    Console.WriteLine();
    Console.WriteLine("===== GERENCIADOR DE TAREFAS =====");
    Console.WriteLine("1 - Listar usuários");
    Console.WriteLine("2 - Cadastrar usuário");
    Console.WriteLine("3 - Listar todas as tarefas");
    Console.WriteLine("4 - Criar tarefa");
    Console.WriteLine("5 - Concluir tarefa");
    Console.WriteLine("6 - Tarefas de um usuário (GET /tarefas/usuario/{id})");
    Console.WriteLine("7 - Tarefas de um usuário (GET /usuarios/{id}/tarefas)");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha: ");

    string opcao = Console.ReadLine(); // lê o que foi digitado (sempre vem como string)
    Console.WriteLine();

    // try/catch: se a API estiver desligada ou devolver erro,
    // o programa mostra a mensagem em vez de fechar (quebrar).
    try
    {
        // switch: escolhe o bloco de código conforme a opção digitada.
        // Cada "case" chama um método do ApiService (= um endpoint da API).
        switch (opcao)
        {
            case "1": // GET /usuarios
                // "await" espera a resposta da API antes de seguir.
                ExibirUsuarios(await api.ListarUsuariosAsync());
                break;

            case "2": // POST /usuarios
                string nome = LerTexto("Nome: ");
                string email = LerTexto("Email: ");
                var novoUsuario = await api.CriarUsuarioAsync(nome, email);
                Console.WriteLine($"Usuário criado com Id {novoUsuario.Id}.");
                break;

            case "3": // GET /tarefas
                ExibirTarefas(await api.ListarTarefasAsync());
                break;

            case "4": // POST /tarefas
                // Mostra os usuários antes, para a pessoa saber qual Id digitar.
                ExibirUsuarios(await api.ListarUsuariosAsync());
                int usuarioId = LerInteiro("Id do usuário dono da tarefa: ");
                string titulo = LerTexto("Título: ");
                Console.Write("Descrição: ");
                string descricao = Console.ReadLine();
                var novaTarefa = await api.CriarTarefaAsync(titulo, descricao, usuarioId);
                Console.WriteLine($"Tarefa criada com Id {novaTarefa.Id}.");
                break;

            case "5": // PUT /tarefas/{id}/concluir
                // Mostra só as pendentes. ".Where(t => !t.Concluida)" é LINQ:
                // filtra a lista em memória, pegando as que NÃO estão concluídas.
                ExibirTarefas((await api.ListarTarefasAsync()).Where(t => !t.Concluida).ToList());
                int tarefaId = LerInteiro("Id da tarefa a concluir: ");
                var concluida = await api.ConcluirTarefaAsync(tarefaId);
                Console.WriteLine($"Tarefa '{concluida.Titulo}' marcada como concluída.");
                break;

            case "6": // GET /tarefas/usuario/{usuarioId}
                ExibirTarefas(await api.ListarTarefasPorUsuarioAsync(LerInteiro("Id do usuário: ")));
                break;

            case "7": // GET /usuarios/{id}/tarefas
                ExibirTarefas(await api.ListarTarefasDoUsuarioAsync(LerInteiro("Id do usuário: ")));
                break;

            case "0":
                rodando = false;
                break;

            default: // qualquer outra coisa digitada
                Console.WriteLine("Opção inválida.");
                break;
        }
    }
    catch (HttpRequestException ex)
    {
        // Cai aqui se a API estiver desligada ou devolver erro (404, 409...)
        Console.WriteLine($"Erro ao chamar a API: {ex.Message}");
    }
}

// ---------------- Funções auxiliares ----------------
// "static" em funções locais do Program.cs = funções que não dependem de
// variáveis de fora (como "api" ou "rodando"). Servem para não repetir código.

// Imprime a lista de usuários formatada.
static void ExibirUsuarios(List<Usuario> usuarios)
{
    if (usuarios.Count == 0)
    {
        Console.WriteLine("Nenhum usuário cadastrado.");
        return;
    }

    Console.WriteLine("--- Usuários ---");
    foreach (var u in usuarios)
    {
        Console.WriteLine($"[{u.Id}] {u.Nome} - {u.Email}");
    }
}

// Imprime a lista de tarefas. [X] = concluída, [ ] = pendente.
static void ExibirTarefas(List<Tarefa> tarefas)
{
    if (tarefas.Count == 0)
    {
        Console.WriteLine("Nenhuma tarefa encontrada.");
        return;
    }

    Console.WriteLine("--- Tarefas ---");
    foreach (var t in tarefas)
    {
        // Operador ternário: condição ? valorSeVerdadeiro : valorSeFalso
        string status = t.Concluida ? "[X]" : "[ ]";
        // {t.CriadaEm:dd/MM/yyyy HH:mm} formata a data no padrão brasileiro
        Console.WriteLine($"{status} #{t.Id} {t.Titulo} (usuário {t.UsuarioId}) - criada em {t.CriadaEm:dd/MM/yyyy HH:mm}");
        if (!string.IsNullOrWhiteSpace(t.Descricao))
        {
            Console.WriteLine($"      {t.Descricao}");
        }
    }
}

// Pergunta até a pessoa digitar algo que não seja vazio.
static string LerTexto(string mensagem)
{
    while (true)
    {
        Console.Write(mensagem);
        string valor = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(valor)) return valor.Trim();
        Console.WriteLine("Campo obrigatório.");
    }
}

// Pergunta até a pessoa digitar um número válido.
// int.TryParse tenta converter: devolve true/false e, se der certo,
// coloca o número convertido na variável "valor" (parâmetro out).
static int LerInteiro(string mensagem)
{
    while (true)
    {
        Console.Write(mensagem);
        if (int.TryParse(Console.ReadLine(), out int valor)) return valor;
        Console.WriteLine("Digite um número válido.");
    }
}
