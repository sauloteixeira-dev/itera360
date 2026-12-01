using DataAcess;
using Dominio;
public partial class Program
{
    public static void Main(string[] args)
    {
        using (var contexto = new Contexto())
        {
            //var repositorios
            var jogosRepo = new JogosRepositorios(contexto);
            var ClienteRepo = new ClienteRepositorios(contexto);
            var AlugueisRepo = new AlugueisRepositorios(contexto);

            int opcao;
            do
            {
                Console.WriteLine("\n=== MENU PRINCIPAL ===");
                Console.WriteLine("1. Gerenciamento de Jogos");
                Console.WriteLine("2. Cadastro de Clientes");
                Console.WriteLine("3. Registro de Aluguéis");
                Console.WriteLine("4. Devoluções");
                Console.WriteLine("5. Relatórios");
                Console.WriteLine("6. Sair");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine("Digite um número válido!");
                    continue;
                }
                switch (opcao)
                {
                    case 1:
                        int opcaoUm;
                        do
                        {
                            Console.WriteLine("\n=== MENU PRINCIPAL ===");
                            Console.WriteLine("1. Cadastrar Novo Jogo");
                            Console.WriteLine("2. Editar Jogo Existente");
                            Console.WriteLine("3. Exluir Jogo");
                            Console.WriteLine("4. Voltar ao menu principal");

                            if (!int.TryParse(Console.ReadLine(), out opcaoUm))
                            {
                                Console.WriteLine("Digite um número válido!");
                                continue;
                            }
                            switch (opcaoUm)
                            {
                                case 1: //ADICIONAR NOVO JOGO
                                    Console.WriteLine("Informe o nome do Jogo: ");
                                    string nome = Console.ReadLine();
                                    Console.WriteLine("Informe o Gênero do Jogo");
                                    string genero = Console.ReadLine();
                                    Console.WriteLine("Informe a Plataforma do Jogo");
                                    string plataforma = Console.ReadLine();
                                    Console.WriteLine("Informe a Disponivilidade do jogo");
                                    string disp = Console.ReadLine();

                                    jogosRepo.CadastrarNovoJogo(nome, genero, plataforma, disp);

                                    break;
                                case 2: //EDITAR JOGO EXISTENTE
                                    Console.WriteLine("--- Editar Jogo Existente ---");
                                    Console.WriteLine("Digite o Id do jogo que deseja editar:");
                                    int id;
                                    int.TryParse(Console.ReadLine(), out id);
                                    //criar uma função para mostrar a busca do id
                                    int retorno = jogosRepo.BuscaPeloId(id);
                                    if (retorno == 2)
                                    {
                                        //nome
                                        Console.WriteLine("Novo Nome: (de enter para deixar como está)");
                                        string novoNomeEditado = Console.ReadLine();

                                        //GeneroEditado:
                                        Console.WriteLine("Novo Genero: (de enter para deixar como está)");
                                        string novoGeneroEdit = Console.ReadLine();

                                        //PlataformaEditada:
                                        Console.WriteLine("Nova Plataforma: (de enter para deixar como está)");
                                        string novaPlataformaEdit = Console.ReadLine();

                                        //DisponibilidadeEditada:
                                        Console.WriteLine("Nova Disponibilidade: (de enter para deixar como está)");
                                        string novaDispEditada = Console.ReadLine();
                                        Console.WriteLine("Deseja salvar as alterações? S/N");
                                        string salvar = Console.ReadLine().ToUpper();
                                        if (salvar == "S")
                                        {
                                            jogosRepo.EditarJogoExistente(id, novoNomeEditado, novoGeneroEdit, novaPlataformaEdit, novaDispEditada);
                                        }
                                    }
                                    break;
                                case 3://REMOVER JOGO PELO ID
                                    Console.WriteLine("Informe o ID do jogo: ");
                                    int idGame;
                                    int.TryParse(Console.ReadLine(), out idGame);
                                    Console.WriteLine($"Tem certeza? S/N");
                                    string salvarOutro = Console.ReadLine().ToUpper();
                                    if (salvarOutro == "S")
                                    {
                                        jogosRepo.ExcluirJogo(idGame);
                                    }
                                    else
                                    {
                                        return;
                                    }

                                    break;
                                case 4:
                                    Console.WriteLine("Voltando para o menu Anterior...");
                                    break;
                                default:
                                    Console.WriteLine("Opção Inválida! Tente novamente!");
                                    break;
                            }
                        } while (opcaoUm != 4);
                        break;
                    case 2:
                        break;
                    case 3:
                        break;
                    case 4:
                        break;
                    case 5:
                        break;
                    case 6:
                        break;
                    default:
                        break;
                }
            } while (opcao != 6); ;
        }
    }
}