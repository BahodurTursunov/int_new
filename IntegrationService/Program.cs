using IntegrationService.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddXmlSerializerFormatters(); // На всякий случай для XML

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Регистрируем сервис обработки входящих XML (как было)
builder.Services.AddScoped<IIntegrationService, IntegrationService.Services.IntegrationService>();

// Регистрируем сервис отправки (новый). Используем HttpClient.
builder.Services.AddHttpClient<IBusSenderService, BusSenderService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();