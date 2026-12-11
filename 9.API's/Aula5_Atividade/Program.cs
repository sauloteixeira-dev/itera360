using Dominio;
using Newtonsoft.Json;
using System.IO;


class Program
{
    static void Main()
    {
        var itensEsportivos = new ItensEsportivos();
        var emprestimos = new Emprestimo();
        InicializarSistema inicializar = new InicializarSistema();
        bool doWhile = true;
        int opcao;
        Console.WriteLine("Carregando... Favor Aguardar");
        inicializar.CriarArquivos(); //cria Pasta Files e Jsons necessários...

        do
        {
            var qtdEmps = emprestimos.QuantosEmp();
            var count = itensEsportivos.QuantosItens();
            Console.WriteLine("Selecione uma Opção:\n");
            Console.WriteLine("1 - Cadastrar novo item");
            Console.WriteLine("2 - Excluir Item");
            Console.WriteLine("3 - Editar Item");
            Console.WriteLine("4 - Mostrar todos Itens");
            Console.WriteLine("5 - Empréstimo de Item");
            Console.WriteLine("6 - Consulta Empréstimo de Item");
            Console.WriteLine("7 - Atualizar Empréstimo de Item");

            Console.WriteLine("\n8 - Sair");
            int.TryParse(Console.ReadLine(), out opcao);
            switch (opcao)
            {
                case 1: //CADASTRO NOVO ITEM
                    Console.WriteLine("Infome o Nome do item:");
                    string nome = Console.ReadLine();

                    itensEsportivos.AdicionarItens(nome);//adiciona novo item

                    break;
                case 2: //EXCLUIR ITEM
                    int id;
                    itensEsportivos.MostrarTodosItens();



                    if (count <= 0)
                    {
                        Console.WriteLine("\nVoltando ao menu inicial...");
                    }
                    else
                    {
                        Console.WriteLine("Informe qual o ID quer excluir:");
                        int.TryParse(Console.ReadLine(), out id);

                        itensEsportivos.ExcluirItem(id);

                    }
                    break;
                case 3: //EDITAR ITEM
                    int idEdit;
                    itensEsportivos.MostrarTodosItens();
                    if (count <= 0 || qtdEmps <= 0)
                    {
                        Console.WriteLine("Não há dados..");
                    }
                    else
                    {

                        Console.WriteLine("Infome o Id que deseja editar: ");
                        int.TryParse(Console.ReadLine(), out idEdit);

                        //Novo Nome:
                        Console.WriteLine("Infome o novo nome do Item (ENTER para não alterar)");
                        string novoNome = Console.ReadLine() ?? "";

                        //Nova Disponibilidade:
                        Console.WriteLine("Infome a nova Disponibilidade do Item: S/N (ENTER para não alterar)");
                        string novaDisp = Console.ReadLine().ToLower();

                        Console.WriteLine("Deseja Salvar? S/N");
                        string Salvar = Console.ReadLine().ToLower();
                        if (Salvar == "s")
                        {
                            itensEsportivos.EditarItem(idEdit, novoNome, novaDisp);
                        }
                        else
                        {
                            Console.WriteLine("Nada Aconteceu");
                        }
                    }
                    break;
                case 4: //MOSTRAR TODOS ITENS

                    Console.WriteLine("Todos os Itens Esportivos:");
                    itensEsportivos.MostrarTodosItens();
                    break;
                case 5: //EMPRESTIMO
                    itensEsportivos.MostrarTodosItens();

                    if (count <= 0 || qtdEmps <= 0)
                    {
                        Console.WriteLine("Não há dados..");
                    }
                    else
                    {
                        Console.WriteLine("Informe o ID do item:");
                        int idItem = int.Parse(Console.ReadLine());

                        Console.WriteLine("Informe o ID do cliente:");//Id Fictício
                        int idCliente = int.Parse(Console.ReadLine());

                        Console.WriteLine("Informe o Nome do cliente:");//Id Fictício
                        string nomeCliente = Console.ReadLine();

                        Console.WriteLine("Data do empréstimo (dd/mm/aa):");//Data Fictícia
                        string dataEmprestimo = Console.ReadLine();

                        Console.WriteLine("Data prevista para devolução (dd/mm/aa):");//Data Fictícia
                        string dataDevolucao = Console.ReadLine();

                        emprestimos.AdicionarEmprestimo(idItem, idCliente, nomeCliente, dataEmprestimo, dataDevolucao);
                    }
                    break;
                case 6: //CONSULTAR EMPRESTIMO
                    int idEmprestimo;


                    if (qtdEmps <= 0)
                    {
                        Console.WriteLine("Nao há dados...");
                    }
                    else
                    {
                        Console.WriteLine("Digite o Id do Empréstimo:");
                        int.TryParse(Console.ReadLine(), out idEmprestimo);

                        emprestimos.BuscarEmprestimoPorId(idEmprestimo);
                    }
                    break;
                case 7: //ATUALIZAR STATUS DO EMPRESTIMO
                    int IdEditar;

                    if (qtdEmps <= 0)
                    {
                        Console.WriteLine("Não há Dados...");
                    }
                    else
                    {

                        Console.WriteLine("Informe o ID que deseja Editar:");
                        int.TryParse(Console.ReadLine(), out IdEditar);

                        emprestimos.BuscarEmprestimoPorId(IdEditar);

                        Console.WriteLine("Informe o novo Status do aluguel: A = Alugado / D = Disponível");
                        string Alugado = Console.ReadLine().ToLower();

                        emprestimos.BuscarEmprestimoPorId(IdEditar);


                        emprestimos.EditarEmp(IdEditar, Alugado);
                    }
                    break;
                case 8: //SAIR
                    doWhile = false;
                    Console.WriteLine("Saindo");
                    break;
                default:
                    Console.WriteLine("Opção Inválida! Tente novamente!");
                    break;
            }


        } while (doWhile);



    }
}