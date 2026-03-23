# 🚗 Sistema de Gestão de Estacionamento - Desafio DIO

Este projeto foi desenvolvido como parte de um desafio prático da **DIO (Digital Innovation One)** para o bootcamp de **C# e .NET**. O objetivo é aplicar conceitos fundamentais de lógica de programação e Programação Orientada a Objetos (POO).

## 📝 Descrição do Projeto
A aplicação é um sistema de consola que simula a operação de um estacionamento. O utilizador pode definir os preços iniciais e por hora, e gerir os veículos que entram e saem do pátio.

## 🚀 Funcionalidades
- **Cadastrar veículo**: Adiciona a placa de um novo veículo à lista de estacionados.
- **Remover veículo**: Remove um veículo da lista após o utilizador introduzir a quantidade de horas que o carro permaneceu no local. O sistema calcula automaticamente o valor total a pagar.
- **Listar veículos**: Exibe no ecrã todos os veículos que se encontram atualmente no estacionamento.
- **Cálculo de Taxas**: Implementação da fórmula:  
  `Valor Total = Preço Inicial + (Preço por Hora * Horas Estacionado)`

## 🛠️ Tecnologias Utilizadas
- **Linguagem**: C# (C-Sharp)
- **Plataforma**: .NET
- **Conceitos**: 
  - Manipulação de Listas (`List<string>`)
  - Estruturas de Repetição (`while`, `foreach`)
  - Estruturas de Decisão (`switch case`, `if/else`)
  - Tipagem de dados e conversões (`decimal.Parse`, `int.TryParse`)

## 📖 Como utilizar
1. Ao iniciar o programa, são definidos os valores de **Preço Inicial** e **Preço por Hora**.
2. Um menu interativo será exibido com as opções:
   - `1`: Introduzir a placa do carro (ex: ABC-1234).
   - `2`: Introduzir a placa para saída e o tempo de permanência.
   - `3`: Visualizar todos os carros presentes.
   - `4`: Encerrar o programa.

---
*Projeto desenvolvido para fins educativos no ecossistema da [DIO]([https://www.dio.me/](https://web.dio.me/track/formacao-dotnet-developer)).*
