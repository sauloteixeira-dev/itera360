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
                Console.WriteLine("1. Gerenciamento de Jogos");//OK
                Console.WriteLine("2. Cadastro de Clientes");//OK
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
                                    //depois ver se precisa nome obrigatorio != string.Empty(.isRequyre)
                                    // if (nome == string.Empty)
                                    // {
                                    //     Console.WriteLine("Tente novamente;");
                                    //     return;
                                    // }
                                    Console.WriteLine("Informe o Gênero do Jogo");
                                    string genero = Console.ReadLine();
                                    Console.WriteLine("Informe a Plataforma do Jogo");
                                    string plataforma = Console.ReadLine();
                                    Console.WriteLine("Informe a Disponibilidade do jogo");
                                    string disp = Console.ReadLine();

                                    Console.WriteLine("Deseja salvar as alterações? S/N");
                                    string salvarNovoCliente = Console.ReadLine().ToUpper();
                                    if (salvarNovoCliente == "S")
                                    {
                                        jogosRepo.CadastrarNovoJogo(nome, genero, plataforma);
                                    }
                                    else
                                    {
                                        Console.WriteLine("Nada Alterado");
                                    }
                                    break;
                                case 2: //EDITAR JOGO EXISTENTE
                                    Console.WriteLine("--- Editar Jogo Existente ---");
                                    jogosRepo.MostrarTodosJogosCadastrados();//Jogos cadastrados
                                    Console.WriteLine("Digite o Id do jogo que deseja editar:");
                                    int id;
                                    int.TryParse(Console.ReadLine(), out id);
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
                                            jogosRepo.EditarJogoExistente(id, novoNomeEditado, novoGeneroEdit, novaPlataformaEdit);
                                            Console.WriteLine("Atualizado!");
                                        }
                                        else
                                        {
                                            Console.WriteLine("Nada Alterado!");
                                        }
                                    }
                                    break;
                                case 3://REMOVER JOGO PELO ID

                                    jogosRepo.MostrarTodosJogosCadastrados();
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
                                    Console.WriteLine("Informe o Email do Cliente");
                                    string email = Console.ReadLine();
                                    Console.WriteLine("Informe a Telefone do Cliente");
                                    string tel = Console.ReadLine();

                                    ClienteRepo.CadastrarNovoCliente(nome, email, tel);

                                    break;
                                case 2://EDITAR CLIENTE

                                    Console.WriteLine("--- Editar Cliente Existente ---");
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

                                        //Novo Email:
                                        Console.WriteLine("Novo Email: (de enter para deixar como está)");
                                        string novoEmail = Console.ReadLine();

                                        //Novo Tel:
                                        Console.WriteLine("Nova Telefone: (de enter para deixar como está)");
                                        string novoTelefone = Console.ReadLine();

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
                            Console.WriteLine("2. Voltar ao Menu Principal");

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
                                    Console.WriteLine("\nInforme o Id do Cliente: ");
                                    int.TryParse(Console.ReadLine(), out idCliente);
                                    Console.WriteLine("Informe o Id do Jogo: ");
                                    int.TryParse(Console.ReadLine(), out idJogo);
                                    DateTime dataAluguel;
                                    Console.WriteLine($"Data do Aluguel: {dataAluguel = DateTime.Now} ");
                                    Console.WriteLine($"Informe a data de devolução: (dd/mm/aaaa) ");
                                    DateTime DataDevolucao = DateTime.Parse(Console.ReadLine());
                                    Console.WriteLine("\nDeseja Registrar esse Alguel? S/N");
                                    string SalvarS = Console.ReadLine().ToUpper();
                                    if (SalvarS == "S")
                                    {
                                        AlugueisRepo.RegistrarNovoAluguel(idCliente, idJogo, dataAluguel, DataDevolucao);
                                    }
                                    else
                                    {
                                        Console.WriteLine("Nada Alterado!");
                                    }
                                    break;
                                case 2:
                                    Console.WriteLine("Voltando...");
                                    break;
                                default:
                                    Console.WriteLine("Opção Inválida! Tente novamente!");
                                    break;
                            }
                        } while (opcaoTres != 2);
                        break;
                    case 4://DEVOLUÇÕES
                        int idDevolucao;
                        Console.WriteLine("--- Devolução ---");
                        AlugueisRepo.MostrarJogosAlugados();
                        Console.WriteLine("Informe o Id do Aluguel: ");
                        int.TryParse(Console.ReadLine(), out idDevolucao);
                        
                        AlugueisRepo.RegistrarDevolucao(idDevolucao);
                        break;
                    case 5:
                        //Relatórios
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