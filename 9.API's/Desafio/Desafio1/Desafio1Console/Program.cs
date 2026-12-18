using Desafio1Console.Models;
using Desafio1Console.Services;

HttpClient http = new HttpClient();
http.BaseAddress = new Uri("\nhttp://localhost:5021/api/");

JogoService jogoService = new JogoService(http);

int opcao = -1;

while (opcao != 0)
{
    Console.WriteLine("\n\n========== MENU PRINCIPAL ==========");
    Console.WriteLine("1 - Listar Jogos");
    Console.WriteLine("2 - Adicionar Jogos");
    Console.WriteLine("3 - Alugar Jogos");
    Console.WriteLine("4 - Devolver Jogo");
    Console.WriteLine("5 - Buscar Jogo por ID");
    Console.WriteLine("6 - Atualizar Jogo");
    Console.WriteLine("7 - Deletar Jogo");
    Console.WriteLine("");
    Console.WriteLine("0 - Sair");

    Console.WriteLine("\nEscolha uma Opção:\n");
    int.TryParse(Console.ReadLine(), out opcao);

    switch (opcao)
    {
        case 1:
            Console.WriteLine("\n--- LISTA DE JOGOS ---\n");
            List<Jogo> jogos = jogoService.ListarJogos();


            if (jogos.Count == 0)
            {
                Console.WriteLine("\nNenhum jogo cadastrado.\n");
            }
            else
            {

                foreach (var jogo in jogos)
                {
                    string status;
                    if (jogo.Alugado)
                    {
                        status = "Alugado";
                    }
                    else
                    {
                        status = "Disponível";
                    }

                    Console.WriteLine($"\nID: {jogo.Id}\nNome: {jogo.Nome}\nStatus: {status}\n");
                }
            }
            break;

        case 2:
            Console.WriteLine("\n--- ADICIONAR NOVO JOGO ---\n");
            Console.Write("\nDigite o nome do jogo: \n");
            string? nomeNovoJogo = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nomeNovoJogo))
            {
                Console.WriteLine("\nO nome do jogo não pode ser vazio.\n");
            }
            else
            {
                Jogo novoJogo = new Jogo
                {
                    Nome = nomeNovoJogo,
                    Alugado = false
                };

                bool adicionado = jogoService.AdicionarNovoJogo(novoJogo);

                if (adicionado)
                {
                    Console.WriteLine("\nJogo adicionado com sucesso!\n");
                }
                else
                {
                    Console.WriteLine("\nErro ao adicionar o jogo.\n");
                }
            }
            break;

        case 3:
            Console.WriteLine("\n--- ALUGAR JOGO ---\n");
            Console.Write("\nDigite o ID do jogo que deseja alugar: \n");

            if (int.TryParse(Console.ReadLine(), out int idAlugar))
            {
                bool alugado = jogoService.AlugarJogo(idAlugar);

                if (alugado)
                {
                    Console.WriteLine("\nJogo alugado com sucesso!\n");
                }
                else
                {
                    Console.WriteLine("\nNão foi possível alugar. Verifique se o ID existe.\n");
                }
            }
            else
            {
                Console.WriteLine("\nID inválido! Digite apenas números.\n");
            }
            break;

        case 4:
            Console.WriteLine("\n--- DEVOLVER JOGO ---\n");
            Console.Write("\nDigite o ID do jogo que deseja devolver: \n");

            if (int.TryParse(Console.ReadLine(), out int idDevolver))
            {
                bool devolvido = jogoService.DevolverJogo(idDevolver);

                if (devolvido)
                {
                    Console.WriteLine("\nJogo devolvido com sucesso!\n");
                }
                else
                {
                    Console.WriteLine("\nNão foi possível devolver. Verifique se o ID existe.\n");
                }
            }
            else
            {
                Console.WriteLine("\nID inválido! Digite apenas números.\n");
            }
            break;

        case 5:
            Console.WriteLine("\n--- BUSCAR JOGO POR ID ---\n");
            Console.Write("\nDigite o ID do jogo: \n");

            if (int.TryParse(Console.ReadLine(), out int idBusca))
            {
                List<Jogo> resultado = jogoService.JogoPeloId(idBusca);

                if (resultado.Count == 0)
                {
                    Console.WriteLine("\nJogo não encontrado.\n");
                }
                else
                {
                    foreach (var jogo in resultado)
                    {
                        string status = jogo.Alugado ? "Alugado" : "Disponível";
                        Console.WriteLine($"\nID: {jogo.Id}\nNome: {jogo.Nome}\nStatus: {status}\n");
                    }
                }
            }
            else
            {
                Console.WriteLine("\nID inválido!\n");
            }
            break;

        case 6:
            Console.WriteLine("\n--- ATUALIZAR JOGO ---\n");
            Console.Write("\nDigite o ID do jogo que deseja atualizar: \n");

            if (int.TryParse(Console.ReadLine(), out int idAtualizar))
            {
                Console.Write("\nDigite o novo nome do jogo: \n");
                string? novoNome = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(novoNome))
                {
                    Console.WriteLine("\nO nome do jogo não pode ser vazio.\n");
                }
                else
                {
                    Jogo jogoAtualizado = new Jogo { Nome = novoNome };
                    bool atualizado = jogoService.AtualizarJogo(idAtualizar, jogoAtualizado);

                    if (atualizado)
                    {
                        Console.WriteLine("\nJogo atualizado com sucesso!\n");
                    }
                    else
                    {
                        Console.WriteLine("\nErro ao atualizar. Verifique se o ID existe.\n");
                    }
                }
            }
            else
            {
                Console.WriteLine("\nID inválido!\n");
            }
            break;

        case 7:
            Console.WriteLine("\n--- DELETAR JOGO ---\n");
            Console.Write("\nDigite o ID do jogo que deseja deletar: \n");

            if (int.TryParse(Console.ReadLine(), out int idDeletar))
            {
                bool deletado = jogoService.DeletarJogo(idDeletar);

                if (deletado)
                {
                    Console.WriteLine("\nJogo deletado com sucesso!\n");
                }
                else
                {
                    Console.WriteLine("\n\nErro ao deletar. Verifique se o ID existe.\n");
                }
            }
            else
            {
                Console.WriteLine("\n\nID inválido!\n");
            }
            break;

        case 0:
            opcao = 0;
            Console.WriteLine("\n\nEncerrando o sistema...\n");
            break;

        default:
            Console.WriteLine("\n\nOpção inválida! Tente novamente.\n");
            break;
    }
}

