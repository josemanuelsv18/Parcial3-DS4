using System.Data;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS: permitir llamadas desde el frontend (file:// o cualquier origen)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// Registramos la cadena de conexión para uso con ADO.NET (sin EF Core)
builder.Services.AddSingleton(sp =>
{
    var cfg = sp.GetRequiredService<IConfiguration>();
    return cfg.GetConnectionString("DefaultConnection") ?? string.Empty;
});

// Opcional: probar apertura de conexión ODBC en arranque (comentado)
// builder.Services.AddSingleton<OdbcConnection>(_ => new OdbcConnection(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Habilitar CORS antes de autorización y mapeo de controladores
app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
