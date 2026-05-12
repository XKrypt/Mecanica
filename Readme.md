# API Oficina Mecânica - Teste Técnico

Este projeto é uma API REST desenvolvida em .NET (C#) para o gerenciamento de orçamentos de serviços de uma oficina mecânica. Foi desenvolvido como parte de um teste técnico para avaliação de conhecimentos em engenharia de software e boas práticas.

## 🚀 Funcionalidades

- **Criação de Orçamentos:** Permite a geração de um novo orçamento associando um cliente (`clienteId`) e um veículo (`veiculoId`).
- **Cálculo Automático:** Calcula automaticamente o valor total do orçamento com base na quantidade e no valor unitário de cada item adicionado.
- **Validação de Dados:** Assegura que todo orçamento criado possua pelo menos um item e valida a presença de informações obrigatórias na requisição.

## 💻 Tecnologias Utilizadas

- C# / .NET 10
- ASP.NET Core (Web API)
- Swagger / OpenAPI (Documentação interativa da API)

## 📁 Estrutura do Projeto

- `Controllers/`: Contém os controladores com os endpoints expostos pela API (ex: `OrcamentoController`).
- `DTOs/`: Modelos de Transferência de Dados que definem os contratos e regras de validação da entrada de dados da API.

## 🛠️ Como Executar

1. Certifique-se de ter o .NET SDK instalado em sua máquina.
2. Clone o repositório ou navegue até o diretório raiz do projeto.
3. Execute o comando para compilar o projeto:
   ```bash
   dotnet build
   ```
4. Para iniciar a API, utilize o comando:
   ```bash
   dotnet run
   ```
5. Acesse o Swagger para testar os endpoints através do navegador, geralmente no endereço: `http://localhost:<porta>/swagger`.

## 📝 Regras de Negócio Implementadas

- Um orçamento não pode ser salvo vazio, deve conter no mínimo 1 item.
- O valor total é a soma do produto entre a quantidade e o valor unitário de cada item listado no orçamento.