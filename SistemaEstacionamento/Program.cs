using SistemaEstacionamento.Models;
using System.Data;
Estacionamento estacionamento = new Estacionamento(5, 10);

string opcao = string.Empty;
bool exibirMenu = true;

while (exibirMenu)
{
    Console.Clear();
    Console.WriteLine("--------------------------------------");
    Console.WriteLine("MENU ESTACIONAMENTO");
    Console.WriteLine("--------------------------------------");
    Console.WriteLine();
    Console.WriteLine("1 - CADASTRAR VEÍCULO");
    Console.WriteLine("2 - REMOVER VEÍCULO");
    Console.WriteLine("3 - LISTAR VEÍCULOS");
    Console.WriteLine("4 - ENCERRAR");

    switch (Console.ReadLine())
    {
        case "1":
            estacionamento.AdicionarVeiculo();
            break;
        case "2":
            estacionamento.RemoverVeiculo();
            break;
        case "3":
            estacionamento.ListarVeiculos();
            break;
        case "4":
            exibirMenu = false;
            Console.WriteLine("Encerrando o programa...");
            break;
        default:
            Console.WriteLine("Opção inválida. Por favor, escolha uma opção válida.");
            break;
    }

    if (exibirMenu)
    {
        Console.WriteLine("Pressione qualquer tecla para continuar...");
        Console.ReadKey();
    }

}


