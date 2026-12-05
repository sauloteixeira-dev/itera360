using DataAcess;
using Dominio;
public partial class Program
{


    public static void Main(string[] args)
    {
        using (var contexto = new Contexto())
        {

            var jogosRepo = new JogosRepositorios(contexto);
            var ClienteRepo = new ClienteRepositorios(contexto);
            var AlugueisRepo = new AlugueisRepositorios(contexto);

            int opcao;
            do
            {
                Console.WriteLine("\n=== MENU PRINCIPAL ===\n");
                Console.WriteLine("1. Gerenciamento de Jogos");
                Console.WriteLine("2. Cadastro de Clientes");
                Console.WriteLine("3. Registro de Aluguéis");
                Console.WriteLine("4. Devoluções");
                Console.WriteLine("5. Relatórios");
                Console.WriteLine();
                Console.WriteLine("6. Sair");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine("Digite um número válido!");
                    continue;
                }
                switch (opcao)
                {
                    case 1://JOGOS
                        int opcaoUm;
                        do
                        {
                            Console.WriteLine("\n=== GERENCIAMENTO DE JOGOS ===");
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
                                    Console.WriteLine("");
                                    Console.WriteLine("Informe o Gênero do Jogo");
                                    string genero = Console.ReadLine();
                                    Console.WriteLine("");
                                    Console.WriteLine("Informe a Plataforma do Jogo");
                                    string plataforma = Console.ReadLine();
                                    Console.WriteLine("");
                                    Console.WriteLine("Deseja salvar as alterações? S/N");
                                    string salvarNovoCliente = Console.ReadLine().ToUpper();
                                    if (salvarNovoCliente == "S")
                                    {
                                        jogosRepo.CadastrarNovoJogo(nome, genero, plataforma);
                                    }
                                    else
                                    {
                                        Console.WriteLine("Nada Alterado");
                                        Console.WriteLine("");
                                    }
                                    break;
                                case 2: //EDITAR JOGO EXISTENTE
                                    Console.WriteLine("--- Editar Jogo Existente ---");
                                    Console.WriteLine("");
                                    jogosRepo.TodosJogos();
                                    Console.WriteLine("Digite o Id do jogo que deseja editar:");
                                    Console.WriteLine("");
                                    int id;
                                    int.TryParse(Console.ReadLine(), out id);
                                    int retorno = jogosRepo.BuscaPeloId(id);
                                    if (retorno == 2)
                                    {
                                        //Nome
                                        Console.WriteLine("Novo Nome: (de enter para deixar como está)");
                                        string novoNomeEditado = Console.ReadLine();
                                        Console.WriteLine("");
                                        //GeneroEditado:
                                        Console.WriteLine("Novo Genero: (de enter para deixar como está)");
                                        string novoGeneroEdit = Console.ReadLine();
                                        Console.WriteLine("");
                                        //PlataformaEditada:
                                        Console.WriteLine("Nova Plataforma: (de enter para deixar como está)");
                                        string novaPlataformaEdit = Console.ReadLine();
                                        Console.WriteLine("");
                                        //Salvar
                                        Console.WriteLine("Deseja salvar as alterações? S/N");
                                        string salvar = Console.ReadLine().ToUpper();
                                        if (salvar == "S")
                                        {
                                            jogosRepo.EditarJogoExistente(id, novoNomeEditado, novoGeneroEdit, novaPlataformaEdit);
                                            Console.WriteLine("Atualizado!");
                                            Console.WriteLine("");
                                        }
                                        else
                                        {
                                            Console.WriteLine("Nada Alterado!");
                                        }
                                    }
                                    break;
                                case 3://REMOVER JOGO PELO ID

                                    jogosRepo.TodosJogos();
                                    Console.WriteLine("Informe o ID do jogo: ");
                                    Console.WriteLine("");
                                    int idGame;
                                    int.TryParse(Console.ReadLine(), out idGame);
                                    Console.WriteLine($"Tem certeza? S/N");
                                    Console.WriteLine("");
                                    string salvarOutro = Console.ReadLine().ToUpper();
                                    if (salvarOutro == "S")
                                    {
                                        jogosRepo.ExcluirJogo(idGame);
                                    }
                                    else
                                    {
                                        Console.WriteLine("Nada Alterado!");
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
                    case 2://CLIENTES
                        int opcaoDois;
                        do
                        {
                            Console.WriteLine("\n=== GERENCIAMENTO DE CLIENTES ===");
                            Console.WriteLine("1. Cadastrar Novo Cliente");
                            Console.WriteLine("2. Editar Cliente Existente");
                            Console.WriteLine("3. Exluir Cliente");
                            Console.WriteLine("4. Voltar ao menu principal");

                            if (!int.TryParse(Console.ReadLine(), out opcaoDois))
                            {
                                Console.WriteLine("Digite um número válido!");
                                continue;
                            }
                            switch (opcaoDois)
                            {
                                case 1://CADASTRAR CLIENTE NOVO
                                    Console.WriteLine("--- Cadastrar Novo Cliente ---");
                                    Console.WriteLine("Informe o Nome do Cliente: ");
                                    string nome = Console.ReadLine();
                                    Console.WriteLine("");
                                    Console.WriteLine("Informe o Email do Cliente");
                                    string email = Console.ReadLine();
                                    Console.WriteLine("");
                                    Console.WriteLine("Informe a Telefone do Cliente");
                                    string tel = Console.ReadLine();
                                    Console.WriteLine("");

                                    ClienteRepo.CadastrarNovoCliente(nome, email, tel);

                                    break;
                                case 2://EDITAR CLIENTE

                                    Console.WriteLine("--- Editar Cliente Existente ---");
                                    Console.WriteLine("");
                                    
                                    //Mostrar Clientes Cadastrados
                                    ClienteRepo.MostrarTodosClientesCadastrados();
                                    Console.WriteLine("Digite o Id do Cliente que deseja editar:");
                                    int idCliente;
                                    int.TryParse(Console.ReadLine(), out idCliente);

                                    int retorno = ClienteRepo.BuscaPeloIdCliente(idCliente);
                                    if (retorno == 2)
                                    {
                                        //Novo Nome
                                        Console.WriteLine("Novo Nome: (de enter para deixar como está)");
                                        string novoNome = Console.ReadLine();
                                        Console.WriteLine("");

                                        //Novo Email:
                                        Console.WriteLine("Novo Email: (de enter para deixar como está)");
                                        string novoEmail = Console.ReadLine();
                                        Console.WriteLine("");

                                        //Novo Tel:
                                        Console.WriteLine("Nova Telefone: (de enter para deixar como está)");
                                        string novoTelefone = Console.ReadLine();
                                        Console.WriteLine("");

                                        Console.WriteLine("Deseja salvar as alterações? S/N");
                                        string salvar = Console.ReadLine().ToUpper();
                                        if (salvar == "S")
                                        {
                                            ClienteRepo.AtualizarCliente(idCliente, novoNome, novoEmail, novoTelefone);
                                        }
                                    }
                                    break;
                                case 3: //EXCLUIR CLIENTE
                                    Console.WriteLine("Clientes Cadastrados: \n");

                                    ClienteRepo.MostrarTodosClientesCadastrados();
                                    Console.WriteLine("Informe o ID do Cliente: ");

                                    int idExcluirCliente;
                                    int.TryParse(Console.ReadLine(), out idExcluirCliente);
                                    Console.WriteLine($"Tem certeza? S/N");

                                    string salvarOutro = Console.ReadLine().ToUpper();
                                    if (salvarOutro == "S")
                                    {
                                        ClienteRepo.ExcluirCliente(idExcluirCliente);
                                    }
                                    break;
                                case 4://VOLTAR PARA O MENU ANTERIOR
                                    Console.WriteLine("Voltando para o menu Anterior...");
                                    break;
                                default://OPCAO INVÁLIDA
                                    Console.WriteLine("Opção Inválida! Tente novamente!");
                                    break;
                            }
                        } while (opcaoDois != 4);


                        break;
                    case 3://ALUGUEIS
                        int opcaoTres;
                        do
                        {

                            Console.WriteLine("\n=== Registro de Aluguéis ===");
                            Console.WriteLine("1. Registrar Novo Aluguel");
                            Console.WriteLine("2. Mostrar lista de jogos Alugados");
                            Console.WriteLine("3. Voltar ao Menu Principal");



                            if (!int.TryParse(Console.ReadLine(), out opcaoTres))
                            {
                                Console.WriteLine("Digite um número válido!");
                                continue;
                            }
                            switch (opcaoTres)
                            {
                                case 1:
                                    int idCliente;
                                    int idJogo;
                                    ClienteRepo.MostrarTodosClientesCadastrados();

                                    Console.WriteLine("\nInforme o Id do Cliente: ");
                                    int.TryParse(Console.ReadLine(), out idCliente);
                                    Console.WriteLine("");

                                    jogosRepo.MostrarJogosDisponiveisParaAluguel();

                                    Console.WriteLine("Informe o Id do Jogo: ");
                                    int.TryParse(Console.ReadLine(), out idJogo);
                                    Console.WriteLine("");

                                    DateTime dataAluguel;
                                    Console.WriteLine($"Data do Aluguel: {dataAluguel = DateTime.Now} ");

                                    Console.WriteLine($"Informe a data de devolução: (dd/mm/aaaa) ");
                                    DateTime DataDevolucao;
                                    DateTime.TryParse(Console.ReadLine(), out DataDevolucao);
                                    Console.WriteLine("");

                                    Console.WriteLine("\nDeseja Registrar esse Alguel? S/N");
                                    string SalvarS = Console.ReadLine().ToUpper();
                                    if (SalvarS == "S")
                                    {
                                        AlugueisRepo.RegistrarNovoAluguel(idCliente, idJogo, DataDevolucao);
                                    }
                                    else
                                    {
                                        Console.WriteLine("Nada Alterado!");
                                    }
                                    break;
                                case 2:
                                    AlugueisRepo.MostrarJogosAlugados();
                                    break;
                                case 3:
                                    Console.WriteLine("Voltando...");
                                    break;
                                default:
                                    Console.WriteLine("Opção Inválida! Tente novamente!");
                                    break;
                            }
                        } while (opcaoTres != 3);
                        break;
                    case 4://DEVOLUÇÕES

                        Console.WriteLine("--- Devolução ---");
                        AlugueisRepo.MostrarJogosAlugados();

                        int idDevolucao;
                        Console.WriteLine("Informe o Id do Aluguel: ");
                        int.TryParse(Console.ReadLine(), out idDevolucao);

                        AlugueisRepo.RegistrarDevolucao(idDevolucao);
                        break;
                    case 5://RELATORIOS
                        int opcaoCinco;
                        do
                        {
                            Console.WriteLine("=== Relatórios ===");
                            Console.WriteLine("1. Listar os 10 Jogos Mais Alugados");
                            Console.WriteLine("2. Listar os 10 Clientes que mais Alugam");
                            Console.WriteLine("3. Todos os jogos Alugados");
                            Console.WriteLine("4. Todos jogos Disponíveis para aluguel");
                            Console.WriteLine("5. Jogos com a Devolução Atrasada");
                            Console.WriteLine("6. Todos Jogos Cadastrados");
                            Console.WriteLine("7. Voltar ao Menu Principal");
                            Console.WriteLine("");

                            if (!int.TryParse(Console.ReadLine(), out opcaoCinco))
                            {
                                Console.WriteLine("Digite um número válido!");
                                continue;
                            }

                            switch (opcaoCinco)
                            {
                                case 1:
                                    jogosRepo.OsDezMaisAlugados();
                                    break;
                                case 2:
                                    ClienteRepo.ClientesQueMaisAlugam();
                                    break;
                                case 3:
                                    AlugueisRepo.MostrarJogosAlugados();
                                    break;
                                case 4:
                                    jogosRepo.MostrarJogosDisponiveisParaAluguel();
                                    break;
                                case 5:
                                    AlugueisRepo.MostrarJogosAlugadosAtrasados();
                                    break;
                                case 6:
                                    jogosRepo.TodosJogos();
                                    break;
                                case 7:
                                    Console.WriteLine("Voltando...");
                                    Console.WriteLine("");
                                    break;
                                default:
                                    Console.WriteLine("Opção inválida...Tente novamente!");
                                    Console.WriteLine("");
                                    break;
                            }
                        } while (opcaoCinco != 7);
                        break;
                    case 6:
                        Console.WriteLine("Saindo...");
                        break;
                    default:
                        Console.WriteLine("Opção Inválida! Tente novamente!");
                        break;
                }
            } while (opcao != 6);
        }
    }
}