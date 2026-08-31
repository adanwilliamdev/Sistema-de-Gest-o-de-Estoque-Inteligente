# 📦 Sistema de Gestão de Estoque Inteligente

API REST em .NET para controle de estoque, com histórico de movimentações,
relatórios e alertas automáticos de estoque mínimo publicados via RabbitMQ.

> **Nota desta revisão:** este projeto foi revisado e corrigido — a versão
> original não subia (faltava um registro de dependência essencial). Veja
> [O que foi corrigido](#-o-que-foi-corrigido-nesta-revisão) para o detalhe
> de cada problema encontrado e a correção aplicada.

## ✨ Funcionalidades

- Cadastro de Produtos e Fornecedores (CRUD com exclusão lógica)
- Entrada e Saída de estoque com histórico de movimentações
- Alerta automático quando um produto atinge o estoque mínimo
- Monitor periódico que reforça o alerta enquanto o produto seguir abaixo do mínimo
- Relatórios de estoque e de movimentações por período
- Documentação interativa via Swagger

## 🏗️ Arquitetura

```
Movimentação de estoque registrada
        │
        ▼
Estoque ≤ mínimo? ──sim──► Evento publicado no RabbitMQ ──► Consumer ──► Notificação (simulada em log)
        │
        não
        │
        ▼
   Segue normal
```

Em paralelo, um serviço em segundo plano (`EstoqueMinimoMonitorService`)
varre o banco a cada 5 minutos e republica o alerta para qualquer produto
que continue abaixo do mínimo — mesmo que nenhuma movimentação nova tenha
ocorrido nesse intervalo. Isso é intencional (funciona como um lembrete
recorrente), não um bug.

## 🛠️ Tecnologias

- .NET 7.0 · ASP.NET Core Web API
- Entity Framework Core 7 (SQL Server)
- RabbitMQ (RabbitMQ.Client)
- Swagger / OpenAPI
- Docker & Docker Compose
- xUnit + Moq (testes unitários)

## 📁 Estrutura do Projeto

```
SistemaEstoque/
├── src/
│   ├── Controllers/     # Endpoints da API
│   ├── Models/          # Entidades (EF Core)
│   ├── Services/        # Regras de negócio
│   ├── Repositories/    # Acesso a dados
│   ├── DTOs/             # Contratos de entrada/saída da API
│   ├── Config/           # DbContext e configuração do RabbitMQ
│   ├── Events/           # Evento de estoque mínimo + publisher
│   ├── Consumers/        # Consumer do RabbitMQ + monitor periódico
│   └── Migrations/       # Migrations do EF Core (geradas via CLI)
├── tests/
│   └── SistemaEstoque.Tests/   # Testes unitários (xUnit + Moq)
└── docs/
```

## 📋 Pré-requisitos

- [.NET 7.0 SDK](https://dotnet.microsoft.com/download/dotnet/7.0)
- SQL Server e RabbitMQ — via Docker (recomendado) ou instalados localmente

> ⚠️ .NET 7 saiu de suporte oficial em maio de 2024. O projeto funciona
> normalmente, mas para uso em produção vale considerar uma migração para
> .NET 8 (LTS) — troca de `net7.0` para `net8.0` nos `.csproj` e reteste.

## 🚀 Como executar

### Opção A — Docker (recomendado)

Sobe a API, o SQL Server e o RabbitMQ juntos, já aguardando cada
dependência ficar saudável antes de iniciar a API:

```bash
docker-compose up -d
```

- API/Swagger: http://localhost:5000/swagger
- RabbitMQ Management: http://localhost:15672 (usuário/senha: `guest`/`guest`)

As migrations são aplicadas automaticamente na subida da API
(`Database.Migrate()` em `Program.cs`, com retentativa caso o banco ainda
esteja inicializando).

### Opção B — Localmente

1. Suba apenas as dependências de infraestrutura:
   ```bash
   docker-compose up -d db rabbitmq
   ```
2. Restaure os pacotes e crie a migration inicial (só é necessário na
   primeira vez, ou depois de alterar uma entidade):
   ```bash
   dotnet restore
   dotnet ef migrations add InitialCreate --project src/SistemaEstoque.csproj
   ```
3. Rode a aplicação (as migrations pendentes são aplicadas automaticamente
   ao iniciar):
   ```bash
   dotnet run --project src/SistemaEstoque.csproj
   ```
4. Acesse o Swagger em `https://localhost:5001/swagger` (ou a porta HTTP
   indicada no console).

### Rodando os testes

```bash
dotnet test
```

## 📡 Endpoints da API

### Produtos
| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/produto` | Lista todos os produtos ativos |
| GET | `/api/produto/{id}` | Busca por ID |
| GET | `/api/produto/estoque-baixo` | Produtos no ou abaixo do estoque mínimo |
| GET | `/api/produto/em-falta` | Produtos com estoque zerado |
| POST | `/api/produto` | Cria um produto |
| PUT | `/api/produto/{id}` | Atualiza um produto |
| DELETE | `/api/produto/{id}` | Exclusão lógica (`Ativo = false`) |

### Fornecedores
| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/fornecedor` | Lista todos os fornecedores ativos |
| GET | `/api/fornecedor/{id}` | Busca por ID |
| POST | `/api/fornecedor` | Cria um fornecedor |
| PUT | `/api/fornecedor/{id}` | Atualiza um fornecedor |
| DELETE | `/api/fornecedor/{id}` | Exclusão lógica |

### Estoque
| Método | Rota | Descrição |
|---|---|---|
| POST | `/api/estoque/movimentacao` | Registra entrada/saída de estoque |
| GET | `/api/estoque/movimentacoes/produto/{produtoId}` | Histórico por produto |
| GET | `/api/estoque/movimentacoes/periodo?inicio=&fim=` | Histórico por período |
| GET | `/api/estoque/resumo` | Resumo geral do estoque |

### Relatórios
| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/relatorio/estoque` | Situação atual de cada produto |
| GET | `/api/relatorio/movimentacao?inicio=&fim=` | Totais de entrada/saída no período |

## 🔔 Sistema de notificações

Quando uma movimentação faz um produto atingir o estoque mínimo:

1. O evento é publicado no RabbitMQ (`EventPublisher`).
2. O `RabbitMQConsumerService` consome a mensagem.
3. A notificação é simulada via log estruturado (não há envio real de
   e-mail configurado — é um ponto natural de extensão).

Se o RabbitMQ estiver indisponível no momento em que a API sobe, a
aplicação **não trava mais**: ela tenta se reconectar algumas vezes e, se
não conseguir, segue operando normalmente sem publicar/consumir eventos
(um aviso é registrado no log).

## 🐛 O que foi corrigido nesta revisão

O código-fonte original não compilava/rodava a ponta a ponta. Os pontos
abaixo foram revisados e corrigidos:

1. **Crítico — API não iniciava.** `EventPublisher` era usado por
   `EstoqueService` e por `EstoqueMinimoMonitorService`, mas nunca havia
   sido registrado no container de injeção de dependência em
   `Program.cs`. Resultado: `InvalidOperationException` na primeira
   requisição (ou já na subida, por causa do hosted service). Corrigido
   registrando `EventPublisher` (e a nova interface `IEventPublisher`,
   ver item 5) como singleton.
2. **Conexão ao RabbitMQ derrubava a aplicação inteira.** `EventPublisher`
   e `RabbitMQConsumerService` abriam a conexão de forma síncrona e sem
   tratamento de erro dentro do construtor — em um `docker-compose up`
   real, se o broker ainda não estivesse pronto, a API não subia.
   Adicionadas retentativas com backoff e degradação graciosa (a API
   funciona mesmo sem o RabbitMQ disponível).
3. **`Database.EnsureCreated()` incompatível com Migrations.** O restante
   do projeto (setup, README) sempre indicou o uso de
   `dotnet ef database update`, mas `Program.cs` chamava
   `EnsureCreated()`, que ignora o histórico de migrations e não é
   recomendado em conjunto com elas. Trocado por `Database.Migrate()`,
   com retentativa para lidar com o SQL Server ainda inicializando no
   Docker.
4. **`UseHttpsRedirection()` quebrava a execução via Docker.** O
   container só expõe a porta 80 (sem certificado TLS configurado);
   forçar redirecionamento para HTTPS nesse cenário resulta em erro.
   Agora o redirecionamento só é aplicado em ambiente de Desenvolvimento.
   O `docker-compose.yml` também não expõe mais a porta 443, que nunca
   funcionou de fato.
5. **DTOs de criação sem validação real.** `CreateProdutoDTO`,
   `CreateFornecedorDTO` e `CreateMovimentacaoDTO` não tinham nenhum
   atributo de validação (`[Required]`, `[Range]` etc.), então o
   `if (!ModelState.IsValid)` dos controllers nunca rejeitava nada — era
   possível, por exemplo, registrar uma movimentação com quantidade
   negativa ou zero. Adicionadas as validações correspondentes às regras
   já existentes nas entidades.
6. **Testabilidade.** `EventPublisher` era uma classe concreta sem
   membros virtuais, impossível de mockar. Extraída a interface
   `IEventPublisher`, usada agora por `EstoqueService` e
   `EstoqueMinimoMonitorService`. Isso permitiu escrever testes
   unitários reais para as regras de negócio de estoque
   (`tests/SistemaEstoque.Tests`).
7. **`docker-compose.yml`:** variável `SA_PASSWORD` trocada pela atual
   `MSSQL_SA_PASSWORD`; adicionados *healthchecks* para o SQL Server e o
   RabbitMQ, com `depends_on: condition: service_healthy` — evita a
   condição de corrida em que a API tentava conectar antes de as
   dependências estarem realmente prontas.
8. **`tests/` estava vazio.** Adicionado um projeto de testes unitários
   (xUnit + Moq) cobrindo as regras de `EstoqueService`: entrada/saída de
   estoque, bloqueio de saída com quantidade insuficiente, produto
   inexistente, disparo do evento de estoque mínimo e classificação do
   resumo de estoque.
9. Adicionados `.gitignore` e `.dockerignore` (não existiam no projeto
   extraído).

> **Sobre a validação nesta revisão:** este ambiente não tinha acesso ao
> SDK do .NET nem à NuGet para compilar e rodar `dotnet test` de fato — a
> revisão foi feita por leitura cuidadosa de todo o código-fonte. Rode
> `dotnet build` e `dotnet test` localmente para confirmar antes de usar
> em produção.

## 🔒 Pontos de atenção para produção

- CORS está liberado para qualquer origem (`AllowAnyOrigin`) — restrinja
  antes de publicar.
- Não há autenticação/autorização nos endpoints.
- Segredos (senha do SQL Server, credenciais do RabbitMQ) estão em texto
  puro no `docker-compose.yml` — use variáveis de ambiente/secrets em um
  ambiente real.
- .NET 7 está fora do ciclo de suporte da Microsoft; considere migrar
  para .NET 8.

## 📄 Licença

MIT
