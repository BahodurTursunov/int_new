using IntegrationService.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddXmlSerializerFormatters(); // Add XML support

// Register IntegrationService
builder.Services.AddScoped<IIntegrationService, IntegrationService.Services.IntegrationService>();

// Configure Kestrel to listen on specific IP
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(7878); // Listen on all IPs on port 5150
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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
