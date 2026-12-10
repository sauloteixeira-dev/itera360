using Dominio;
using Newtonsoft.Json;
using System.IO;


class Program
{
    static void Main()
    {
        var itensEsportivos = new ItensEsportivos();
        var emprestimos = new Emprestimo();
        var clientes = new Clientes();
        bool doWhile = true;
        int opcao;
        do
        {
            Console.WriteLine("Selecione uma Opção:\n");
            Console.WriteLine("1 - Cadastrar novo item");
            Console.WriteLine("2 - Excluir Item");
            Console.WriteLine("3 - Editar Item");
            Console.WriteLine("4 - Mostrar todos Itens");
            Console.WriteLine("5 - Adicionar Clientes");

            Console.WriteLine("6 - Empréstimo de Item");
            Console.WriteLine("7 - Consultar Empréstimos");
            Console.WriteLine("8 - Atualizar Status dos Empréstimos");

            Console.WriteLine("\n9 - Sair");
            int.TryParse(Console.ReadLine(), out opcao);
            switch (opcao)
            {
                case 1: //CADASTRO NOVO ITEM
                    string nome;
                    do
                    {
                        Console.WriteLine("Infome o Nome do item: (digite 0 para sair)");
                        nome = Console.ReadLine();
                        if (nome != "0")
                        {
                            itensEsportivos.AdicionarItens(nome);//adiciona novo item
                        }
                    } while (nome != "0");
                    break;
                case 2: //EXCLUIR ITEM
                    int id;
                    itensEsportivos.MostrarTodosItens();

                    var count = itensEsportivos.QuantosItens();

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
                    break;
                case 4: //MOSTRAR TODOS ITENS

                    Console.WriteLine("Todos os Itens Esportivos:");
                    itensEsportivos.MostrarTodosItens();
                    break;
                case 5: //ADICIONAR CLIENTES
                    string nomeCliente;
                    do
                    {
                        Console.WriteLine("Infome o Nome do item: (digite 0 para sair)");
                        nomeCliente = Console.ReadLine();
                        if (nomeCliente != "0")
                        {
                            itensEsportivos.AdicionarItens(nomeCliente);//adiciona novo item
                        }
                    } while (nomeCliente != "0");
                    clientes.AdicionarCliente(nomeCliente);
                    break;
                case 6: //EMPRESTIMO

                    var qtdItens = itensEsportivos.QuantosItens();
                    Console.WriteLine(qtdItens);
                    var qtdClientes = clientes.QuantosClientes();
                    Console.WriteLine(qtdClientes);

                    if (qtdItens < 0 && qtdClientes < 0)
                    {
                        Console.WriteLine($"Clientes: {qtdClientes} \n Itens: {qtdItens} ");
                    }
                    else
                    {
                        itensEsportivos.MostrarTodosItens();//Mostra todos itens cadastrados

                        Console.WriteLine("Informe o ID do item:");
                        int idItem = int.Parse(Console.ReadLine());

                        clientes.MostrarTodosClientes();// Mostra todos clientes cadastrados

                        Console.WriteLine("Informe o ID do cliente:");
                        int idCliente = int.Parse(Console.ReadLine());

                        Console.WriteLine("Data do empréstimo (dd/MM/yyyy):");
                        DateOnly dataEmprestimo = DateOnly.ParseExact(
                        Console.ReadLine(), "dd/MM/yyyy");

                        Console.WriteLine("Data prevista para devolução (dd/MM/yyyy):");
                        DateOnly dataDevolucao = DateOnly.ParseExact(
                        Console.ReadLine(), "dd/MM/yyyy");

                        emprestimos.AdicionarEmprestimo(idItem, idCliente, dataEmprestimo, dataDevolucao);
                    }
                    break;
                case 7: //CONSULTAR EMPRESTIMO
                
                    break;
                case 8: //ATUALIZAR STATUS DO EMPRESTIMO
                    break;
                case 9: //SAIR
                    doWhile = false;
                    Console.WriteLine("Saindo");
                    break;
                default:
                    break;
            }


        } while (doWhile);



    }
}