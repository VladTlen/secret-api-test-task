using SecretsApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Только консольное логирование: на Windows дефолтный провайдер EventLog
// падает без прав на запись в системный журнал событий.
builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole();

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<SecretService>();

var app = builder.Build();

// Swagger UI: http://localhost:5277/swagger
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

app.Run();

// Точка входа для интеграционных тестов (WebApplicationFactory<Program>).
public partial class Program { }
