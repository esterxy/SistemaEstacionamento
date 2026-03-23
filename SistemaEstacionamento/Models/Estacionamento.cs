using System;
using System.Collections.Generic;
using System.Text;
using SistemaEstacionamento.Models;
using System.Linq;

namespace SistemaEstacionamento.Models
{
    internal class Estacionamento
    {
        private decimal precoInicial { get; set; }
        private decimal precoPorHora { get; set; }
        private List<string> veiculos { get; set; }


        public Estacionamento(decimal precoInicial, decimal precoPorHora)
        {
            this.precoInicial = precoInicial;
            this.precoPorHora = precoPorHora;
            this.veiculos = new List<string>();
        }

        public void AdicionarVeiculo()
        {
            Console.WriteLine("Digite a placa do veículo para estacionar:");
            string placa = Console.ReadLine();
            
            if (!string.IsNullOrEmpty(placa))
            {
                veiculos.Add(placa.ToUpper());
                Console.WriteLine("Veículo estacionado com sucesso!");
            }
        }

       public void RemoverVeiculo()
        {
            Console.WriteLine("Digite a placa do veículo para remover:");
            string placa = Console.ReadLine();

            if (veiculos.Any(x => x == placa))
            {
                Console.WriteLine("Quantas horas o veículo permaneceu no estacionamento?");
               if (int.TryParse(Console.ReadLine(), out int horas))
                {
                    decimal valorTotal = precoInicial + (precoPorHora*horas);
                    veiculos.Remove(placa);
                    Console.WriteLine($"O veículo {placa} foi removido e o preço total foi de R$ {valorTotal}");
                }
               else
                {
                    Console.WriteLine("Entrada inválida para horas. Operação cancelada.");
                }


            }
            else
            {
                Console.WriteLine($"Não foi encontrado um veículo com a placa {placa}.");
            }
        }

        public void ListarVeiculos()
        {
            if (veiculos.Any())
            {
                Console.WriteLine("Os veículos estacionados são:");
                foreach (var veiculo in veiculos)
                {
                    Console.WriteLine(veiculo);
                }
            }
            else
            {
                Console.WriteLine("Não há veículos estacionados.");
               
            }
        }


    }
}
