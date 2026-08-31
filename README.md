# 📦 Sistema de Gestão de Estoque Inteligente

API REST desenvolvida em **.NET** para controle de estoque, histórico de movimentações, relatórios e alertas automáticos de estoque mínimo utilizando **RabbitMQ**.

---

## ✨ Funcionalidades

* 📦 Cadastro de Produtos e Fornecedores
* 🗑️ Exclusão lógica de registros
* ➕ Entrada e saída de estoque
* 📜 Histórico completo de movimentações
* 🔔 Alertas automáticos de estoque mínimo
* 🔄 Monitoramento periódico de produtos abaixo do mínimo
* 📊 Relatórios de estoque e movimentações
* 📖 Documentação interativa com Swagger
* 🧪 Testes unitários com xUnit e Moq

---

## 🏗️ Arquitetura

```text
Movimentação de estoque registrada
        │
        ▼
Estoque ≤ mínimo?
        │
   ┌────┴────┐
   │         │
  Sim       Não
   │         │
   ▼         ▼
Evento     Segue
RabbitMQ   normal
   │
   ▼
Consumer
   │
   ▼
Notificação
(simulada em log)
```

Além dos eventos gerados durante movimentações, o serviço `EstoqueMinimoMonitorService` verifica periodicamente os produtos no banco de dados.

Caso um produto continue abaixo do estoque mínimo, um novo alerta pode ser publicado mesmo sem movimentações recentes, funcionando como um lembrete recorrente.

---

## 🛠️ Tecnologias

<div align="center">

![.NET](https://img.shields.io/badge/.NET-7.0-512BD4?style=for-the-badge\&logo=dotnet\&logoColor=white)
![ASP.NET](https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4?style=for-the-badge\&logo=dotnet\&logoColor=white)
![Entity Framework](https://img.shields.io/badge/Entity_Framework_Core-7-512BD4?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge\&logo=microsoftsqlserver\&logoColor=white)
![RabbitMQ](https://img.shields.io/badge/RabbitMQ-FF6600?style=for-the-badge\&logo=rabbitmq\&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge\&logo=docker\&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?style=for-the-badge\&logo=swagger\&logoColor=black)
![xUnit](https://img.shields.io/badge/xUnit-Testing-5C2D91?style=for-the-badge)

</div>

* .NET 7 / ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* RabbitMQ
* Swagger / OpenAPI
* Docker & Docker Compose
* xUnit + Moq

---

## 📁 Estrutura do Projeto

```text
SistemaEstoque/
│
├── src/
│   ├── Controllers/       # Endpoints da API
│   ├── Models/            # Entidades
│   ├── Services/          # Regras de negócio
│   ├── Repositories/      # Acesso a dados
│   ├── DTOs/              # Contratos da API
│   ├── Config/            # DbContext e RabbitMQ
│   ├── Events/            # Eventos e publisher
│   ├── Consumers/         # Consumer e monitor de estoque
│   └── Migrations/        # Migrations do EF Core
│
├── tests/
│   └── SistemaEstoque.Tests/
│
└── docs/
```

---

## 📋 Pré-requisitos

* [.NET SDK 7.0](https://dotnet.microsoft.com/download/dotnet/7.0)
* Docker e Docker Compose

> ⚠️ O .NET 7 não está mais no ciclo oficial de suporte. Para projetos de produção, recomenda-se migrar para uma versão LTS mais recente.

---

# 🚀 Como executar

## 🐳 Opção 1: Docker

Suba toda a infraestrutura com um único comando:

```bash
docker-compose up -d
```

Serviços disponíveis:

| Serviço             | Endereço                      |
| ------------------- | ----------------------------- |
| API / Swagger       | http://localhost:5000/swagger |
| RabbitMQ Management | http://localhost:15672        |

### Credenciais RabbitMQ

```text
Usuário: guest
Senha: guest
```

As migrations do banco são aplicadas automaticamente durante a inicialização da API.

---

## 💻 Opção 2: Execução local

### 1. Subir infraestrutura

```bash
docker-compose up -d db rabbitmq
```

### 2. Restaurar dependências

```bash
dotnet restore
```

### 3. Criar migration

```bash
dotnet ef migrations add InitialCreate --project src/SistemaEstoque.csproj
```

### 4. Executar aplicação

```bash
dotnet run --project src/SistemaEstoque.csproj
```

Acesse:

```text
https://localhost:5001/swagger
```

A porta HTTP/HTTPS pode variar conforme a configuração exibida no console.

---

## 🧪 Executando os testes

```bash
dotnet test
```

Os testes cobrem regras importantes do serviço de estoque, incluindo:

* Entrada de produtos
* Saída de produtos
* Bloqueio de saída com estoque insuficiente
* Produto inexistente
* Disparo de alerta de estoque mínimo
* Classificação do resumo do estoque

---

# 📡 Endpoints da API

## 📦 Produtos

| Método | Endpoint                     | Descrição                        |
| ------ | ---------------------------- | -------------------------------- |
| GET    | `/api/produto`               | Lista produtos ativos            |
| GET    | `/api/produto/{id}`          | Busca produto por ID             |
| GET    | `/api/produto/estoque-baixo` | Lista produtos com estoque baixo |
| GET    | `/api/produto/em-falta`      | Lista produtos sem estoque       |
| POST   | `/api/produto`               | Cria um produto                  |
| PUT    | `/api/produto/{id}`          | Atualiza um produto              |
| DELETE | `/api/produto/{id}`          | Exclusão lógica                  |

---

## 🚚 Fornecedores

| Método | Endpoint               | Descrição                 |
| ------ | ---------------------- | ------------------------- |
| GET    | `/api/fornecedor`      | Lista fornecedores ativos |
| GET    | `/api/fornecedor/{id}` | Busca fornecedor por ID   |
| POST   | `/api/fornecedor`      | Cria um fornecedor        |
| PUT    | `/api/fornecedor/{id}` | Atualiza um fornecedor    |
| DELETE | `/api/fornecedor/{id}` | Exclusão lógica           |

---

## 📊 Estoque

| Método | Endpoint                                          | Descrição                 |
| ------ | ------------------------------------------------- | ------------------------- |
| POST   | `/api/estoque/movimentacao`                       | Registra entrada ou saída |
| GET    | `/api/estoque/movimentacoes/produto/{produtoId}`  | Histórico por produto     |
| GET    | `/api/estoque/movimentacoes/periodo?inicio=&fim=` | Histórico por período     |
| GET    | `/api/estoque/resumo`                             | Resumo geral do estoque   |

---

## 📈 Relatórios

| Método | Endpoint                                   | Descrição                           |
| ------ | ------------------------------------------ | ----------------------------------- |
| GET    | `/api/relatorio/estoque`                   | Situação atual dos produtos         |
| GET    | `/api/relatorio/movimentacao?inicio=&fim=` | Totais de movimentações por período |

---

# 🔔 Sistema de Notificações

Quando uma movimentação faz um produto atingir ou ficar abaixo do estoque mínimo:

```text
Movimentação
     │
     ▼
Estoque abaixo do mínimo
     │
     ▼
EventPublisher
     │
     ▼
RabbitMQ
     │
     ▼
RabbitMQConsumerService
     │
     ▼
Notificação simulada em log
```

O RabbitMQ é utilizado para desacoplar a geração do alerta do processamento da notificação.

Caso o serviço esteja temporariamente indisponível, a aplicação utiliza mecanismos de reconexão e continua funcionando sem interromper as operações principais.

---

## 🔄 Monitoramento de Estoque

O `EstoqueMinimoMonitorService` executa verificações periódicas no banco de dados.

Produtos que permanecem abaixo do estoque mínimo podem gerar novos alertas, mesmo sem movimentações recentes.

Isso permite reforçar situações de estoque crítico e facilita a evolução futura para integrações como:

* 📧 E-mail
* 📱 SMS
* 🔔 Push Notification
* 💬 Microsoft Teams ou Slack
* 📊 Sistemas de monitoramento

---

# 🔒 Pontos de Atenção para Produção

Antes de utilizar a aplicação em produção, considere:

* Restringir o CORS para domínios específicos
* Implementar autenticação e autorização
* Utilizar variáveis de ambiente ou secret managers
* Não armazenar credenciais diretamente no `docker-compose.yml`
* Migrar para uma versão LTS atual do .NET
* Configurar observabilidade e monitoramento
* Implementar logs centralizados

Porque deixar `AllowAnyOrigin` e credenciais em texto puro em produção é basicamente colocar uma placa dizendo "por favor, não mexa". A internet, naturalmente, considera isso um desafio.

---

# 📄 Licença

Este projeto está distribuído sob a licença **MIT**.
