using ConsoleApp.Models;
using ConsoleApp.Services;

HttpClient http = new HttpClient();

http.BaseAddress = new Uri("http://localhost:5042/");

ApiService apiService = new ApiService(http);

int opcao = -1;

while (opcao != 0)
{
    Console.Clear();

    Console.WriteLine("========== SISTEMA DE TAREFAS ==========");
    Console.WriteLine("1 - Listar usuários");
    Console.WriteLine("2 - Listar tarefas");
    Console.WriteLine("3 - Criar tarefa");
    Console.WriteLine("4 - Concluir tarefa");
    Console.WriteLine("5 - Listar tarefas por usuário");
    Console.WriteLine("0 - Sair");
    Console.WriteLine("========================================");

    Console.Write("Escolha uma opção: ");
    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        // LISTAR USUÁRIOS
        case 1:

            Console.Clear();

            List<Usuario> usuarios = apiService.ListarUsuarios();

            Console.WriteLine("========== USUÁRIOS ==========");

            foreach (Usuario usuario in usuarios)
            {
                Console.WriteLine($"ID: {usuario.Id}");
                Console.WriteLine($"Nome: {usuario.Nome}");
                Console.WriteLine("------------------------------");
            }

            break;

        // LISTAR TAREFAS
        case 2:
            List<Tarefa> tarefas = apiService.ListarTarefas();

            Console.WriteLine("========== TAREFAS ==========");

            foreach (Tarefa tarefa in tarefas)
            {
                Console.WriteLine($"ID: {tarefa.Id}");
                Console.WriteLine($"Título: {tarefa.Titulo}");
                Console.WriteLine($"Descrição: {tarefa.Descricao}");
                Console.WriteLine($"Concluída: {tarefa.Concluida}");
                Console.WriteLine($"Usuário ID: {tarefa.UsuarioId}");
                Console.WriteLine("------------------------------");
            }

            break;

        // CRIAR TAREFA
        case 3:

            Tarefa novaTarefa = new Tarefa();

            Console.Write("Título: ");
            novaTarefa.Titulo = Console.ReadLine();

            Console.Write("Descrição: ");
            novaTarefa.Descricao = Console.ReadLine();

            Console.Write("ID do usuário: ");
            novaTarefa.UsuarioId = int.Parse(Console.ReadLine());

            novaTarefa.Concluida = false;

            bool criada = apiService.CriarTarefa(novaTarefa);

            if (criada)
            {
                Console.WriteLine("Tarefa criada com sucesso!");
            }
            else
            {
                Console.WriteLine("Erro ao criar tarefa.");
            }

            break;

        // CONCLUIR TAREFA
        case 4:

            Console.Clear();

            Console.Write("Digite o ID da tarefa: ");
            int idTarefa = int.Parse(Console.ReadLine());

            bool concluida = apiService.ConcluirTarefa(idTarefa);

            if (concluida)
            {
                Console.WriteLine("Tarefa concluída com sucesso!");
            }
            else
            {
                Console.WriteLine("Erro ao concluir tarefa.");
            }

            break;

        // LISTAR TAREFAS POR USUÁRIO
        case 5:

            Console.Clear();

            Console.Write("Digite o ID do usuário: ");
            int idUsuario = int.Parse(Console.ReadLine());

            List<Tarefa> tarefasUsuario = apiService.ListarTarefasUsuario(idUsuario);

            Console.WriteLine("========== TAREFAS DO USUÁRIO ==========");

            foreach (Tarefa tarefa in tarefasUsuario)
            {
                string status = tarefa.Concluida ? "Sim": "Não";
                Console.WriteLine($"ID: {tarefa.Id}");
                Console.WriteLine($"Título: {tarefa.Titulo}");
                Console.WriteLine($"Descrição: {tarefa.Descricao}");
                Console.WriteLine($"Concluída: {status}");
                
            }

            break;

        // SAIR
        case 0:

            Console.WriteLine("Encerrando o sistema...");
            break;

        default:

            Console.WriteLine("Opção inválida!");
            break;
    }

    if (opcao != 0)
    {
        Console.WriteLine();
        Console.WriteLine("Pressione ENTER para continuar...");
        Console.ReadLine();
    }
}
