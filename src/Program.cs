using SistemaEstoque.Config;
using SistemaEstoque.Consumers;
using SistemaEstoque.Events;
using SistemaEstoque.Repositories;
using SistemaEstoque.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure RabbitMQ
builder.Services.Configure<RabbitMQConfig>(
    builder.Configuration.GetSection("RabbitMQ"));

// Register Repositories
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddScoped<IFornecedorRepository, FornecedorRepository>();
builder.Services.AddScoped<IMovimentacaoRepository, MovimentacaoRepository>();

// Register Services
builder.Services.AddScoped<ProdutoService>();
builder.Services.AddScoped<FornecedorService>();
builder.Services.AddScoped<EstoqueService>();
builder.Services.AddScoped<RelatorioService>();

// Register EventPublisher (singleton: mantém uma única conexão/canal com o RabbitMQ)
// BUG CORRIGIDO: esta classe era usada por EstoqueService e por
// EstoqueMinimoMonitorService, mas nunca havia sido registrada no
// container de DI. Isso fazia a aplicação falhar imediatamente ao
// iniciar (InvalidOperationException: Unable to resolve service).
builder.Services.AddSingleton<EventPublisher>();
builder.Services.AddSingleton<IEventPublisher>(sp => sp.GetRequiredService<EventPublisher>());

// Register Hosted Services
builder.Services.AddHostedService<RabbitMQConsumerService>();
builder.Services.AddHostedService<EstoqueMinimoMonitorService>();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        corsBuilder =>
        {
            corsBuilder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// BUG CORRIGIDO: o redirecionamento HTTPS forçado quebrava a execução via
// Docker, pois o container só expõe a porta 80 (sem certificado TLS
// configurado). Agora o redirecionamento só é aplicado em Development,
// onde o certificado de desenvolvimento do .NET já está disponível.
if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Aplica migrations pendentes no banco de dados, com retentativas.
// BUG CORRIGIDO: o código original usava Database.EnsureCreated(), que é
// incompatível com o uso de Migrations (o próprio README/setup.ps1 manda
// rodar "dotnet ef database update"). EnsureCreated() ignora o histórico
// de migrations e pode deixar o schema fora de sincronia. Trocado para
// Database.Migrate(), que aplica as migrations (e os dados de seed
// declarados via HasData) de forma consistente.
// A retentativa evita falha na subida quando o container do SQL Server
// ainda não terminou de inicializar (comum em "docker-compose up").
const int maxTentativas = 10;
for (var tentativa = 1; tentativa <= maxTentativas; tentativa++)
{
    try
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        dbContext.Database.Migrate();
        break;
    }
    catch (Exception ex) when (tentativa < maxTentativas)
    {
        app.Logger.LogWarning(
            "Falha ao conectar/migrar o banco de dados (tentativa {Tentativa}/{Max}): {Erro}. Tentando novamente em 5s...",
            tentativa, maxTentativas, ex.Message);
        Thread.Sleep(TimeSpan.FromSeconds(5));
    }
}

app.Run();
