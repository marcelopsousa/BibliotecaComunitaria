# Biblioteca Comunitária API

Projeto desenvolvido como solução para desafio técnico de back-end utilizando .NET, com foco em boas práticas de arquitetura, Domain-Driven Design (DDD) e CQRS.

## Tecnologias Utilizadas

- .NET 8
- C#
- Entity Framework Core (Database First)
- SQL Server (Write Model)
- MongoDB (Read Model)
- Swagger (OpenAPI)
- xUnit + FluentAssertions + Moq (Testes)

## Arquitetura

O projeto segue princípios de:

- Domain-Driven Design (DDD)
- Clean Architecture
- CQRS (Command Query Responsibility Segregation)

### Camadas

| Camada         | Responsabilidade                  |
|----------------|-----------------------------------|
| Domain         | Regras de negócio e entidades     |
| Application    | Casos de uso (Commands e Queries) |
| Infrastructure | Persistência (SQL e Mongo)        |
| API            | Interface HTTP                    |

## CQRS

O sistema separa leitura e escrita em bancos diferentes:

### Write Model (SQL Server)

- Responsável pelas operações de escrita
- Utiliza Entity Framework Core
- Fonte de verdade do sistema

### Read Model (MongoDB)

- Responsável pelas consultas
- Estrutura desnormalizada
- Melhor performance para leitura

## Sincronização de Dados

Após cada operação de escrita:

1. Dados são persistidos no SQL Server
2. Um "ReadModelWriter" projeta os dados no MongoDB
3. As consultas passam a utilizar o MongoDB

Observação: A sincronização é feita de forma síncrona, com possibilidade de evolução para modelo assíncrono (event-driven).

## Funcionalidades

### Livros

- Criar livro
- Buscar livro por ID
- Listar livros

### Empréstimos

- Solicitar empréstimo
- Devolver empréstimo
- Listar empréstimos

## Endpoints

### Livros

http
POST   /api/livros
GET    /api/livros
GET    /api/livros/{id}

### Empréstimos

http
POST   /api/emprestimos
PATCH  /api/emprestimos/{id}/devolucao
GET    /api/emprestimos


## Como Executar

### Configurar SQL Server

Criar banco:

Script de criação sql está anexo ao projeto.

Atualizar connection string no arquivo:

"ConnectionStrings": {
  "SqlServer": "Server=.\\SQLEXPRESS;Database=BibliotecaComunitariaDb;Trusted_Connection=True;TrustServerCertificate=True;"
}

### Configurar MongoDB

"MongoDb": {
  "ConnectionString": "mongodb://localhost:27017",
  "Database": "BibliotecaComunitariaReadDb"
}

### Executar API

Acessar Swagger:

https://localhost:xxxx/swagger

---

### Executar Testes

## Testes

Foram implementados testes para:

### Domain

* Validação de regras de negócio
* Controle de estoque
* Transições de estado

### Application

* Execução dos handlers
* Fluxo de empréstimo e devolução
* Validação de exceções

### Tecnologias

* xUnit
* FluentAssertions
* Moq

---

## Tratamento de Exceções

A API possui middleware global para tratamento de erros:

| Tipo de erro           | Status HTTP |
| ---------------------- | ----------- |
| Regra de negócio       | 400         |
| Recurso não encontrado | 404         |
| Erro inesperado        | 500         |

Formato de resposta:

json
{
  "statusCode": 400,
  "message": "Mensagem de erro",
  "traceId": "..."
}

## Decisões Técnicas

* Uso de **DDD** para encapsular regras no domínio
* Uso de **CQRS** para separar leitura e escrita
* Uso de **MongoDB** para otimizar consultas
* Uso de **PATCH** para representar transição de estado
* Uso de **middleware** para tratamento centralizado de erros
* Uso de **testes automatizados** para garantir qualidade

## Regras de Negócio

### Livro

* Não pode ser criado sem título ou autor
* Não pode ter quantidade negativa
* Quantidade reduz ao emprestar
* Quantidade aumenta ao devolver

### Empréstimo

* Só pode ocorrer se houver estoque
* Não pode ser devolvido duas vezes

## Autor

Projeto desenvolvido como parte de avaliação técnica, com foco em boas práticas de engenharia de software e arquitetura.